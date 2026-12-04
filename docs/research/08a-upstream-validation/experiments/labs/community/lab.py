"""Shared infrastructure qualification only. No YARP checkout, build or assertions."""
import datetime, fcntl, hashlib, http.client, http.server, json, os, pathlib
import platform, shutil, subprocess, sys, tarfile, tempfile, threading, time, traceback, uuid

STATE, EVIDENCE = pathlib.Path("/state"), pathlib.Path("/evidence")
INPUT = pathlib.Path("/opt/lab/inputs.json")
LOCK = json.loads(INPUT.read_text())
READY = STATE / "ready.json"
CACHE = STATE / "archives"
WORK = STATE / "workspace"
CG = pathlib.Path("/sys/fs/cgroup")
PROBE = """using System;
using System.Reflection;
class Probe {
  static void Main() {
    Console.WriteLine(Environment.Version);
    Console.WriteLine(typeof(object).Assembly.Location);
    Console.WriteLine(Assembly.Load("Microsoft.AspNetCore.Hosting").Location);
  }
}
"""
def utc():
    return datetime.datetime.now(datetime.timezone.utc).isoformat()
def digest(p, alg="sha256"):
    with p.open("rb") as f:
        return hashlib.file_digest(f, alg).hexdigest()
def write_json(p, value):
    tmp = p.with_suffix(p.suffix + ".tmp")
    tmp.write_text(json.dumps(value, indent=2) + "\n")
    tmp.replace(p)
def require(ok, reason):
    if not ok:
        raise RuntimeError(reason)
def read(p):
    return p.read_text().strip()
def metrics():
    return {n: read(CG/n) if (CG/n).exists() else None
            for n in ("memory.max","memory.swap.max","memory.peak","memory.events","cpu.max","cpu.stat","pids.max")}
def preflight(offline):
    profile = LOCK["profile"]
    require(platform.system()=="Linux" and platform.machine()=="x86_64","native Linux AMD64 required (host native architecture also verified externally)")
    require('VERSION_ID="24.04"' in read(pathlib.Path("/etc/os-release")),"Ubuntu 24.04 required")
    require(os.getuid()==10001,"non-root UID mismatch")
    status = read(pathlib.Path("/proc/self/status"))
    require(int(next(x.split()[1] for x in status.splitlines() if x.startswith("CapEff:")),16)==0,"effective capabilities present")
    require("NoNewPrivs:\t1" in status,"no-new-privileges missing")
    require(time.tzname[0]=="UTC","UTC required")
    m=metrics()
    require(m["memory.max"]==str(profile["memoryBytes"]) and m["memory.swap.max"]=="0","memory/swap cap mismatch")
    quota,period=m["cpu.max"].split()
    require(quota!="max" and int(quota)==profile["cpu"]*int(period),"CPU cap mismatch")
    require(m["pids.max"]==str(profile["pids"]),"pids cap mismatch")
    free=shutil.disk_usage(STATE).free
    require(free>=profile["freeDiskBytes"],"less than 25 GiB free container storage")
    if offline:
        require(sorted(p.name for p in pathlib.Path("/sys/class/net").iterdir())==["lo"],"runtime has non-loopback interface")
        routes=read(pathlib.Path("/proc/net/route"))
        require(not any(x.split()[1]=="00000000" for x in routes.splitlines()[1:] if len(x.split())>1),"default route present")
    return {"architecture":platform.machine(),"kernel":platform.release(),"os_release":read(pathlib.Path("/etc/os-release")),
            "utc":utc(),"free_container_bytes":free,"cgroup":m,"offline":offline}
def command(args, log, env=None, cwd=None, timeout=300):
    with log.open("a") as f:
        f.write("\nCOMMAND "+json.dumps([str(x) for x in args])+"\n")
        f.flush()
        p=subprocess.run([str(x) for x in args], stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
                         text=True, errors="replace",env=env,cwd=cwd,timeout=timeout)
        f.write(p.stdout); f.write("\nEXIT "+str(p.returncode)+"\n")
    require(p.returncode==0,"command failed; see "+log.name)
    return p.stdout
def get_archive(a, log):
    p=CACHE/a["file"]
    require(not p.is_symlink(),"symlink cache entry rejected")
    if p.exists():
        require(digest(p,"sha512")==a["sha512"],"cached SHA-512 mismatch: "+p.name+"; remove corrupt file explicitly")
        with log.open("a") as f: f.write("CACHE VERIFIED "+p.name+"\n")
        return p
    tmp=p.with_suffix(".partial")
    tmp.unlink(missing_ok=True)
    try:
        command(["curl","--fail","--location","--proto","=https","--proto-redir","=https",
                 "--connect-timeout","20","--max-time","900","--silent","--show-error",
                 "--output",tmp,"--write-out","effective_url=%{url_effective}\n",a["url"]],log,timeout=920)
        require(digest(tmp,"sha512")==a["sha512"],"download SHA-512 mismatch: "+p.name)
        tmp.replace(p)
        return p
    finally:
        tmp.unlink(missing_ok=True)
def unpack(p, dest):
    dest.mkdir(parents=True, exist_ok=True)
    with tarfile.open(p) as t:
        t.extractall(dest,filter="data")
def install_lane(lane, spec, artifacts, log):
    dest=WORK/lane
    sdk=artifacts[("sdk",spec["sdk"])]
    runtime=artifacts[("aspnetcore-runtime",spec["runtime"])]
    unpack(sdk,dest)
    with tempfile.TemporaryDirectory(dir=WORK) as temp:
        tmp=pathlib.Path(temp)
        unpack(runtime,tmp)
        for framework in ("Microsoft.NETCore.App","Microsoft.AspNetCore.App"):
            rel=pathlib.Path("shared")/framework/spec["runtime"]
            require((tmp/rel).is_dir(),"missing exact runtime "+str(rel))
            if (dest/rel).exists(): shutil.rmtree(dest/rel)
            shutil.copytree(tmp/rel,dest/rel,symlinks=True)
        # Keep SDK's muxer; install matching runtime hostfxr if present.
        rel=pathlib.Path("host/fxr")/spec["runtime"]
        if (tmp/rel).is_dir():
            if (dest/rel).exists(): shutil.rmtree(dest/rel)
            shutil.copytree(tmp/rel,dest/rel,symlinks=True)
    # Fingerprint the exact selected runtime and compiler inputs in addition to archive hashes.
    return {"sdk":spec["sdk"],"runtime":spec["runtime"],"dotnet_sha256":digest(dest/"dotnet"),
            "corelib_sha256":digest(dest/"shared/Microsoft.NETCore.App"/spec["runtime"]/"System.Private.CoreLib.dll"),
            "aspnet_hosting_sha256":digest(dest/"shared/Microsoft.AspNetCore.App"/spec["runtime"]/"Microsoft.AspNetCore.Hosting.dll")}
def probe_lane(lane,spec,log):
    root=WORK/lane
    env={**os.environ,"DOTNET_ROOT":str(root),"DOTNET_ROLL_FORWARD":"Disable",
         "DOTNET_MULTILEVEL_LOOKUP":"0","DOTNET_CLI_HOME":str(root/"cli-home"),"PATH":str(root)+":"+os.environ["PATH"]}
    d=root/"probe"; d.mkdir()
    write_json(d/"global.json",{"sdk":{"version":spec["sdk"],"rollForward":"disable","allowPrerelease":True}})
    dotnet=root/"dotnet"
    sdk=command([dotnet,"--version"],log,env,d).strip().splitlines()[-1]
    require(sdk==spec["sdk"],"SDK selection mismatch")
    sdks=command([dotnet,"--list-sdks"],log,env,d)
    require([x.split()[0] for x in sdks.splitlines() if x.strip()]==[spec["sdk"]],"SDK inventory mismatch")
    runtimes=command([dotnet,"--list-runtimes"],log,env,d)
    for framework in ("Microsoft.NETCore.App","Microsoft.AspNetCore.App"):
        require(any(x.split()[:2]==[framework,spec["runtime"]] for x in runtimes.splitlines()),"runtime absent "+framework)
    command([dotnet,"--info"],log,env,d)
    # No NuGet or YARP: compile tiny probe directly using the pinned SDK's compiler and runtime reference assemblies.
    core=root/"shared/Microsoft.NETCore.App"/spec["runtime"]
    asp=root/"shared/Microsoft.AspNetCore.App"/spec["runtime"]
    (d/"Probe.cs").write_text(PROBE)
    command([dotnet,"exec",root/"sdk"/spec["sdk"]/"Roslyn/bincore/csc.dll","-nologo","-noconfig","-nostdlib",
             "-target:exe","-out:Probe.dll",*["-r:"+str(core/x) for x in ("System.Private.CoreLib.dll","System.Runtime.dll","System.Console.dll")],"Probe.cs"],log,env,d,timeout=60)
    write_json(d/"Probe.runtimeconfig.json",{"runtimeOptions":{"tfm":spec["tfm"],"rollForward":"Disable","frameworks":[
        {"name":"Microsoft.NETCore.App","version":spec["runtime"]},{"name":"Microsoft.AspNetCore.App","version":spec["runtime"]}]}})
    observed=command([dotnet,"exec","Probe.dll"],log,env,d,timeout=60).strip().splitlines()
    require(observed==[spec["runtime"],str(core/"System.Private.CoreLib.dll"),str(asp/"Microsoft.AspNetCore.Hosting.dll")],"actual framework binding mismatch: "+str(observed))
    return {"lane":lane,"sdk":sdk,"framework_binding":observed}
def loopback():
    class Handler(http.server.BaseHTTPRequestHandler):
        def do_GET(self):
            self.send_response(200); self.send_header("Content-Length","2"); self.end_headers(); self.wfile.write(b"ok")
        def log_message(self,*args): pass
    with http.server.HTTPServer(("127.0.0.1",0),Handler) as server:
        t=threading.Thread(target=server.handle_request,daemon=True); t.start()
        conn=http.client.HTTPConnection("127.0.0.1",server.server_port,timeout=5)
        try:
            conn.request("GET","/"); response=conn.getresponse()
            require(response.status==200 and response.read()==b"ok","loopback failed")
        finally: conn.close()
        t.join(5); require(not t.is_alive(),"loopback did not complete")
def seal(run):
    files=sorted(p for p in run.rglob("*") if p.is_file() and p.name!="SHA256SUMS")
    (run/"SHA256SUMS").write_text("".join(digest(p)+"  "+p.relative_to(run).as_posix()+"\n" for p in files))
def main():
    phase=sys.argv[1] if len(sys.argv)==2 else ""
    require(phase in ("prepare","runner","fail"),"use prepare, runner or fail")
    require(os.environ.get("LAB_MODE")=="infrastructure-only","this foundation cannot run YARP experiments")
    STATE.mkdir(exist_ok=True); EVIDENCE.mkdir(exist_ok=True)
    with (STATE/"phase.lock").open("a") as lock:
        fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
        token=None
        if phase=="prepare":
            READY.unlink(missing_ok=True)
            token=datetime.datetime.now(datetime.timezone.utc).strftime("%Y%m%dT%H%M%S")+"-"+uuid.uuid4().hex[:12]
        else:
            if READY.exists():
                token=json.loads(READY.read_text())["run"]
                READY.unlink()  # one-use handoff; failed/interrupted runs cannot be replayed
            else:
                token="blocked-"+uuid.uuid4().hex[:12]
        run=EVIDENCE/token; run.mkdir(exist_ok=True)
        log=run/(phase+".log")
        manifest={"scope":"infrastructure-only","phase":phase,"started":utc(),"input_sha256":digest(INPUT),
                  "lab_script_sha256":digest(pathlib.Path(__file__)),"status":"FAIL"}
        rc=1
        try:
            manifest["environment"]=preflight(phase!="prepare")
            if phase=="prepare":
                shutil.copyfile(INPUT,run/"inputs.json")
                shutil.copyfile("/opt/lab/os-packages.tsv",run/"os-packages.tsv")
                CACHE.mkdir(exist_ok=True)
                if WORK.exists(): shutil.rmtree(WORK)
                WORK.mkdir()
                archives={(a["kind"],a["version"]):get_archive(a,log) for a in LOCK["artifacts"]}
                manifest["archives"]=[{"file":a["file"],"sha512":digest(archives[(a["kind"],a["version"])],"sha512")} for a in LOCK["artifacts"]]
                manifest["installed"]={lane:install_lane(lane,spec,archives,log) for lane,spec in LOCK["lanes"].items()}
            else:
                require(not token.startswith("blocked-"),"no successful unused preparation; rerun prepare")
                prior=json.loads((run/"prepare.json").read_text())
                require(prior["status"]=="PASS" and prior["input_sha256"]==digest(INPUT) and prior["lab_script_sha256"]==digest(pathlib.Path(__file__)),"preparation identity mismatch")
                for lane,spec in LOCK["lanes"].items():
                    root=WORK/lane; fingerprints=prior["installed"][lane]
                    require(digest(root/"dotnet")==fingerprints["dotnet_sha256"],"dotnet changed after preparation")
                    require(digest(root/"shared/Microsoft.NETCore.App"/spec["runtime"]/"System.Private.CoreLib.dll")==fingerprints["corelib_sha256"],"core runtime changed")
                    require(digest(root/"shared/Microsoft.AspNetCore.App"/spec["runtime"]/"Microsoft.AspNetCore.Hosting.dll")==fingerprints["aspnet_hosting_sha256"],"ASP.NET runtime changed")
                for a in LOCK["artifacts"]:
                    require(digest(CACHE/a["file"],"sha512")==a["sha512"],"archive changed after preparation")
                loopback()
                manifest["lanes"]=[probe_lane(lane,spec,log) for lane,spec in LOCK["lanes"].items()]
                require(phase!="fail","intentional infrastructure negative control")
            manifest["status"]="PASS"; rc=0
        except Exception:
            manifest["error"]=traceback.format_exc()
            with log.open("a") as f: f.write(manifest["error"])
        finally:
            manifest["finished"]=utc(); manifest["resource_observations"]=metrics()
            write_json(run/(phase+".json"),manifest); seal(run)
            if rc==0 and phase=="prepare": write_json(READY,{"run":token})
            print(json.dumps(manifest,indent=2)); print("Evidence: /evidence/"+token)
        return rc
if __name__=="__main__":
    sys.exit(main())

