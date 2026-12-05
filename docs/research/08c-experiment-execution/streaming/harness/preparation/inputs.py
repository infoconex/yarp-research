"""Preparation primitives. No CLI, no automatic execution, no qualification marker.

Future orchestration must supply a reviewed active reservation, independent run
directory, and monotonic phase deadline. This module does not grant authority.
"""
import base64
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import selectors
import signal
import subprocess
import sys
import tarfile
import tempfile
import time
import xml.etree.ElementTree as ET
import zipfile

from .failure_diagnostics import failure_diagnostic

ROOT = Path("/opt/streaming")
LOCK = ROOT / "harness/inputs.json"
STATE = Path("/state")
SEED = Path("/seed/archives")
MIB = 1024**2
GIB = 1024**3

def require(ok, why):
    if not ok:
        raise RuntimeError(why)

def digest(path, alg="sha256"):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, alg).hexdigest()

def write_json(path, value):
    # A run's evidence is write-once. Never overwrite prior observations.
    with path.open("x", encoding="utf-8") as f:
        json.dump(value, f, indent=2, sort_keys=True)
        f.write("\n")

class PrepareBudget:
    def __init__(self, absolute_deadline):
        self.deadline = absolute_deadline
        require(0 < self.remaining() <= 2400, "invalid preparation deadline")
    def remaining(self):
        return self.deadline - time.monotonic()
    def check(self):
        require(self.remaining() > 0, "preparation deadline exhausted")
        cg = Path("/sys/fs/cgroup")
        cpu = (cg / "cpu.max").read_text().split()
        require(len(cpu) == 2 and cpu[0] != "max" and int(cpu[0]) == 2 * int(cpu[1]),
                "unexpected preparation CPU quota")
        require((cg / "memory.max").read_text().strip() == str(4*GIB), "memory cap mismatch")
        require((cg / "memory.swap.max").read_text().strip() == "0", "swap cap mismatch")
        require((cg / "pids.max").read_text().strip() == "256", "PID cap mismatch")
        require((cg / "memory.swap.current").read_text().strip() == "0", "preparation swap observed")
        events = dict(line.split() for line in (cg / "memory.events").read_text().splitlines())
        require(all(int(events.get(x, "0")) == 0 for x in ("oom", "oom_kill", "oom_group_kill")),
                "preparation OOM observed")
        # This is filesystem capacity, not Windows backing-drive free space.
        require(shutil.disk_usage(STATE).free >= 40*GIB, "state filesystem free space insufficient")
    def call(self, args, log, *, cwd=None, env=None):
        self.check()
        args = [str(x) for x in args]
        # Bound retained preparation logs, and check resource safety even while
        # an external compiler/restore process is silent. No output buffering.
        with log.open("ab") as out:
            def emit(data):
                require(out.tell()+len(data)<=16*MIB,"preparation per-log cap")
                out.write(data);out.flush()
            emit(("\nCOMMAND "+json.dumps(args)+"\n").encode())
            proc=subprocess.Popen(args,cwd=cwd,env=env,stdout=subprocess.PIPE,
                                  stderr=subprocess.STDOUT,start_new_session=True)
            try:
                with selectors.DefaultSelector() as selector:
                    selector.register(proc.stdout,selectors.EVENT_READ)
                    while True:
                        self.check()
                        for key,_ in selector.select(timeout=min(.25,self.remaining())):
                            block=os.read(key.fileobj.fileno(),65536)
                            if not block:
                                selector.unregister(key.fileobj)
                                break
                            emit(block)
                        if not selector.get_map():break
                    rc=proc.wait(timeout=self.remaining())
                emit(("\nEXIT "+str(rc)+"\n").encode())
                if rc != 0:
                    # The full log remains in owned state. Docker log export captures
                    # a bounded diagnostic before the failed container is removed.
                    try:
                        print(failure_diagnostic(log, STATE, rc), file=sys.stderr, flush=True)
                    except (OSError, ValueError):
                        # A diagnostic read/write failure must not hide the build failure.
                        pass
                require(rc==0,"preparation command failed: "+log.name)
            except BaseException:
                try:os.killpg(proc.pid,signal.SIGKILL)
                except ProcessLookupError:pass
                proc.wait()
                raise
            finally:
                proc.stdout.close()
        self.check()

def lock():
    data = json.loads(LOCK.read_text(encoding="utf-8"))
    require(data["schema"] == 1 and len(data["artifacts"]) == 3, "input lock schema")
    return data

def import_archive(spec, archive_dir, budget, log, *, allow_download):
    """Use only pinned bytes, never prior mutable workspace or graph."""
    budget.check()
    name = spec["file"]
    require(re.fullmatch(r"[A-Za-z0-9.-]+\.tar\.gz", name) is not None, "invalid archive name")
    dst = archive_dir / name
    require(not dst.is_symlink(), "symlink archive rejected")
    if dst.exists():
        require(dst.is_file() and digest(dst, "sha512") == spec["sha512"], "owned archive mismatch")
        return dst
    tmp = archive_dir / (name + ".partial")
    require(not tmp.exists() and not tmp.is_symlink(), "partial archive retained; no silent retry")
    seed = SEED / name
    if seed.exists() or seed.is_symlink():
        require(seed.is_file() and not seed.is_symlink(), "invalid seed archive")
        require(digest(seed, "sha512") == spec["sha512"], "historical seed mismatch")
        with seed.open("rb") as inp, tmp.open("xb") as out:
            while chunk := inp.read(MIB):
                budget.check()
                out.write(chunk)
    else:
        require(allow_download, "pinned archive not available; download not allowed")
        # No credentials or personal mounts; official HTTPS only. No automatic retry.
        budget.call(["curl", "--fail", "--location", "--proto", "=https",
                     "--proto-redir", "=https", "--connect-timeout", "20",
                     "--max-time", str(max(1, int(budget.remaining()))), "--silent",
                     "--show-error", "--output", tmp, spec["url"]], log)
    budget.check()
    require(digest(tmp, "sha512") == spec["sha512"], "imported archive mismatch")
    tmp.rename(dst)
    return dst

def install_lane(lane, spec, archives, dest, budget):
    budget.check()
    dest.mkdir(exist_ok=False)
    sdk = archives[("sdk", spec["sdk"])]
    runtime = archives[("aspnetcore-runtime", spec["runtime"])]
    with tarfile.open(sdk) as tar:
        tar.extractall(dest, filter="data")
    budget.check()
    with tempfile.TemporaryDirectory(dir=dest.parent, prefix="runtime-") as scratch:
        staging = Path(scratch)
        with tarfile.open(runtime) as tar:
            tar.extractall(staging, filter="data")
        for name in ("Microsoft.NETCore.App", "Microsoft.AspNetCore.App"):
            rel = Path("shared") / name / spec["runtime"]
            require((staging / rel).is_dir(), "missing exact framework")
            target = dest / rel
            if target.exists():
                shutil.rmtree(target)  # Only fresh owned SDK tree, not cache/volume.
            shutil.copytree(staging / rel, target, symlinks=True)
        rel = Path("host/fxr") / spec["runtime"]
        if (staging / rel).is_dir():
            if (dest / rel).exists():
                shutil.rmtree(dest / rel)
            shutil.copytree(staging / rel, dest / rel, symlinks=True)
    budget.check()
    return {"lane":lane,"sdk":spec["sdk"],"runtime":spec["runtime"],
            "dotnet_sha256":digest(dest / "dotnet"),
            "corelib_sha256":digest(dest / "shared/Microsoft.NETCore.App" / spec["runtime"] / "System.Private.CoreLib.dll"),
            "aspnet_sha256":digest(dest / "shared/Microsoft.AspNetCore.App" / spec["runtime"] / "Microsoft.AspNetCore.Hosting.dll")}

def lane_env(sdk, work):
    packages = work / "packages"
    packages.mkdir(exist_ok=False)
    temporary=work/"tmp";temporary.mkdir(exist_ok=False)
    # Do not inherit credential providers, arbitrary restore overrides or proxies.
    return {"PATH":str(sdk)+":/usr/bin:/bin", "HOME":str(work),
            "LANG":"C.UTF-8","LC_ALL":"C.UTF-8","TZ":"UTC",
            "DOTNET_ROOT":str(sdk),"DOTNET_ROLL_FORWARD":"Disable",
            "DOTNET_MULTILEVEL_LOOKUP":"0","DOTNET_CLI_HOME":str(work / "cli"),
            "NUGET_PACKAGES":str(packages),"NUGET_HTTP_CACHE_PATH":str(work / "http-cache"),
            "TMPDIR":str(temporary),"NUGET_XMLDOC_MODE":"skip","DOTNET_CLI_TELEMETRY_OPTOUT":"1",
            "DOTNET_NOLOGO":"1","DOTNET_SKIP_FIRST_TIME_EXPERIENCE":"1",
            "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE":"true","MSBUILDDISABLENODEREUSE":"1",
            "GIT_CONFIG_NOSYSTEM":"1","GIT_TERMINAL_PROMPT":"0","GIT_CONFIG_GLOBAL":"/dev/null"}

def fetch_main(source, env, budget, log):
    pinned = lock()
    revision = pinned["upstream"]["main"]
    source.mkdir(exist_ok=False)
    git = ["git", "-C", source]
    for args in (["init"],["remote","add","origin","https://github.com/dotnet/yarp.git"],
                 ["-c","protocol.file.allow=never","fetch","--depth=1","--no-tags","origin",revision],
                 ["checkout","--detach","FETCH_HEAD"]):
        budget.call(git + args, log, env=env)
    verify_source(source, env, budget, allow_generated_locks=False)
    g = json.loads((source / "global.json").read_text())
    require(g["sdk"]["version"] == pinned["lanes"]["M"]["sdk"], "upstream SDK drift")
    for name in ("Microsoft.DotNet.Arcade.Sdk","Microsoft.DotNet.Helix.Sdk"):
        require(g["msbuild-sdks"][name] == pinned["lanes"]["M"]["arcade"], "upstream SDK pin drift")

def verify_source(source, env, budget, *, allow_generated_locks):
    budget.check()
    def git(*args):
        return subprocess.check_output(["git","-C",str(source),*args], env=env, text=True,
                                       timeout=min(10,budget.remaining())).strip()
    require(git("rev-parse","HEAD") == lock()["upstream"]["main"], "wrong upstream ref")
    # No modifications of tracked source, including upstream build configuration.
    require(not git("diff","HEAD","--name-only"), "tracked upstream source changed")
    untracked = git("ls-files","--others","--exclude-standard").splitlines()
    require(all(allow_generated_locks and Path(x).name == "packages.lock.json" for x in untracked),
            "unexpected nonignored upstream file")

def source_urls(config):
    root = ET.parse(config).getroot()
    urls = [e.attrib["value"] for e in root.findall("./packageSources/add")]
    require(urls and all(u == "https://api.nuget.org/v3/index.json" or
                         re.fullmatch(r"https://pkgs\.dev\.azure\.com/dnceng/public/_packaging/[A-Za-z0-9.-]+/nuget/v3/index\.json",u)
                         for u in urls), "unexpected NuGet sources")
    require(root.find("./packageSources/clear") is not None, "inherited sources not cleared")
    return set(urls)

def package_records(cache, allowed, budget):
    records = {}
    for p in sorted(cache.rglob("*.nupkg")):
        budget.check()
        require(not p.is_symlink(), "package symlink rejected")
        raw = base64.b64encode(bytes.fromhex(digest(p,"sha512"))).decode()
        side = p.with_name(p.name+".sha512")
        require(side.is_file() and side.read_text().strip() == raw, "NuGet archive hash mismatch")
        meta = p.parent / ".nupkg.metadata"
        m = json.loads(meta.read_text())
        require(m.get("source") in allowed, "unapproved NuGet origin")
        content = m.get("contentHash")
        require(isinstance(content,str) and len(base64.b64decode(content,validate=True)) == 64,
                "invalid NuGet content hash")
        with zipfile.ZipFile(p) as z:
            signed = ".signature.p7s" in z.namelist()
        require(signed or raw == content, "unsigned archive/content hash mismatch")
        key = p.relative_to(cache).as_posix()
        records[key] = {"archive_sha512":raw,"content_sha512":content,"source":m["source"],
                        "signature_entry_present":signed,"metadata_sha256":digest(meta)}
    require(records, "no package archives")
    return records

def graph_records(workspace, cache, packages, budget):
    """Capture exact assets and package content bindings; no invented transitive lock."""
    result = []
    for p in sorted(workspace.rglob("project.assets.json")):
        budget.check()
        d = json.loads(p.read_text())
        require({Path(x) for x in d["packageFolders"]} == {cache}, "unexpected package folder")
        libraries = {}
        for key, v in d["libraries"].items():
            if v["type"] != "package":
                continue
            prefix = key.lower() + "/"
            hits = [x for k,x in packages.items() if k.startswith(prefix)]
            require(len(hits) == 1 and hits[0]["content_sha512"] == v["sha512"],
                    "assets/package binding mismatch: " + key)
            libraries[key] = v["sha512"]
        result.append({"path":p.relative_to(workspace).as_posix(),"sha256":digest(p),"libraries":libraries})
    require(result, "no restored graph")
    locks = [{"path":p.relative_to(workspace).as_posix(),"sha256":digest(p)}
             for p in sorted(workspace.rglob("packages.lock.json"))]
    require(locks, "no generated lockfile")
    return {"assets":result,"locks":locks}

def assert_same_lock(cold, warm):
    # Exact original locks and normalized package content/versions. Asset hashes
    # are retained but may differ when absolute paths differ across fresh roots.
    require(cold["locks"] == warm["locks"], "warm lock differs")
    require([(x["path"],x["libraries"]) for x in cold["assets"]] ==
            [(x["path"],x["libraries"]) for x in warm["assets"]], "warm graph differs")
    require(cold["packages"] == warm["packages"], "warm package bytes or origin differs")
