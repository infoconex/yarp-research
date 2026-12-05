"""Candidate cold/warm preparation integration; no CLI or success marker.

All functions are inert until called by a future reviewed capped controller.
This module must not be invoked during the suspended reservation.
"""
import json
from pathlib import Path
import re
import shutil

from . import inputs as inp
from . import identity as loaded

def copy_reviewed_locks(prior_workspace, current_workspace, records):
    for record in records:
        rel=Path(record["path"])
        inp.require(not rel.is_absolute() and ".." not in rel.parts and rel.name=="packages.lock.json",
                    "invalid lock record path")
        source=prior_workspace/rel
        target=current_workspace/rel
        inp.require(source.is_file() and not source.is_symlink() and
                    inp.digest(source)==record["sha256"],"reviewed lock bytes changed")
        inp.require(target.parent.is_dir(),"warm project structure differs")
        if target.exists():
            inp.require(inp.digest(target)==record["sha256"],"tracked lock differs")
        else:
            shutil.copyfile(source,target)
        inp.require(inp.digest(target)==record["sha256"],"warm lock import mismatch")

def artifact(source, name, tfm):
    candidates=[p for p in source.rglob(name+".dll") if p.parent.name==tfm and
                "obj" not in p.parts and "ref" not in p.parts and "refint" not in p.parts]
    inp.require(len(candidates)==1,"ambiguous or missing compiled product")
    return candidates[0]

def verify_runtimeconfig(path):
    d=json.loads(path.read_text())
    opts=d["runtimeOptions"]
    frameworks=opts.get("frameworks")
    if frameworks is None:
        frameworks=[opts.get("framework")]
    inp.require(opts.get("tfm")=="net10.0" and opts.get("rollForward")=="Disable",
                "effective runtime target/roll-forward mismatch")
    inp.require({(x["name"],x["version"]) for x in frameworks if x}==
                {("Microsoft.NETCore.App","10.0.15"),("Microsoft.AspNetCore.App","10.0.15")},
                "effective runtime framework mismatch")
    inp.require("includedFrameworks" not in opts,"self-contained runtime prohibited")
    return inp.digest(path)

def build_lane(root, lane, archives, budget, prior=None):
    """Prepare one lane in a fresh directory. Never reuse compiled old binaries."""
    pins=inp.lock()
    spec=pins["lanes"][lane]
    lane_root=root/lane
    lane_root.mkdir(exist_ok=False)
    logs=lane_root/"logs";logs.mkdir()
    work=lane_root/"workspace";work.mkdir()
    sdk=lane_root/"sdk"
    installed=inp.install_lane(lane,spec,archives,sdk,budget)
    env=inp.lane_env(sdk,lane_root)
    cache=Path(env["NUGET_PACKAGES"])
    host=work/"host";host.mkdir()
    for file in sorted((inp.ROOT/"harness").glob("*.cs")):
        shutil.copyfile(file,host/file.name)
    shutil.copyfile(inp.ROOT/"harness/StreamingLab.csproj",host/"StreamingLab.csproj")
    inp.write_json(host/"global.json",{"sdk":{"version":spec["sdk"],"rollForward":"disable","allowPrerelease":lane=="M"}})
    config=host/"NuGet.config"
    config.write_text('<?xml version="1.0"?><configuration><packageSources><clear/>'+
                      '<add key="nuget.org" value="https://api.nuget.org/v3/index.json"/>'+
                      '</packageSources></configuration>\n',encoding="utf-8")
    allowed=inp.source_urls(config)
    dotnet=sdk/"dotnet"
    version=logs/"sdk-version.log"
    budget.call([dotnet,"--version"],version,cwd=host,env=env)
    inp.require(spec["sdk"] in version.read_text().splitlines(),"wrong actual SDK")
    budget.call([dotnet,"--info"],logs/"sdk-info.log",cwd=host,env=env)
    budget.call([dotnet,"--list-runtimes"],logs/"runtimes.log",cwd=host,env=env)
    for f in ("Microsoft.NETCore.App","Microsoft.AspNetCore.App"):
        inp.require(any(x.startswith(f+" 10.0.15 ") for x in (logs/"runtimes.log").read_text().splitlines()),
                    "required runtime missing")
    # Cold/warm independent checkout and build. Locks imported only from an
    # explicitly reviewed preparation record, never from historical 8A state.
    source=None
    if lane=="M":
        source=work/"source"
        inp.fetch_main(source,env,budget,logs/"source.log")
        allowed |= inp.source_urls(source/"NuGet.config")
    if prior is not None:
        inp.require(prior["lane"]==lane,"warm lane mismatch")
        copy_reviewed_locks(Path(prior["workspace"]),work,prior["graph"]["locks"])
    lock_mode=["--locked-mode"] if prior is not None else ["--use-lock-file"]
    common=["-p:BuildInParallel=false","-p:RestorePackagesWithLockFile=true"]
    product=None
    if source is not None:
        up=source/"src/ReverseProxy/Yarp.ReverseProxy.csproj"
        props=common+["-p:ReleaseTFMs=net10.0","-p:RuntimeFrameworkVersion=10.0.15","-p:RollForward=Disable"]
        budget.call([dotnet,"restore",up,"--configfile",source/"NuGet.config","--disable-parallel",
                    *lock_mode,*props],logs/"upstream-restore.log",cwd=source,env=env)
        budget.call([dotnet,"build",up,"--no-restore","-c","Release","-f","net10.0","-m:1",
                    *props],logs/"upstream-build.log",cwd=source,env=env)
        inp.verify_source(source,env,budget,allow_generated_locks=True)
        product=artifact(source,"Yarp.ReverseProxy","net10.0")
    project=host/"StreamingLab.csproj"
    props=common+["-p:ProductLane="+lane]
    if product is not None: props.append("-p:ProductPath="+str(product))
    budget.call([dotnet,"restore",project,"--configfile",config,"--disable-parallel",*lock_mode,*props],
                logs/"host-restore.log",cwd=host,env=env)
    budget.call([dotnet,"build",project,"--no-restore","-c","Release","-f","net10.0","-m:1",*props],
                logs/"host-build.log",cwd=host,env=env)
    output=host/"bin/Release/net10.0"
    harness=output/"StreamingLab.dll"
    actual_product=output/"Yarp.ReverseProxy.dll"
    inp.require(harness.is_file() and actual_product.is_file(),"missing host or product DLL")
    if lane=="S":
        product=cache/"yarp.reverseproxy/2.3.0/lib/net8.0/Yarp.ReverseProxy.dll"
    inp.require(product is not None and product.is_file() and inp.digest(product)==inp.digest(actual_product),
                "output product differs from pinned asset/source build")
    packages=inp.package_records(cache,allowed,budget)
    graph=inp.graph_records(work,cache,packages,budget)
    graph["packages"]=packages
    if prior is not None: inp.assert_same_lock(prior["graph"],graph)
    # Same explicit harness-only runtimeconfig procedure as accepted 8A.2.
    # Preserve generated and effective configs. Never modify product source/DLL.
    configpath=output/"StreamingLab.runtimeconfig.json"
    generated=json.loads(configpath.read_text())
    inp.write_json(logs/"generated.runtimeconfig.json",generated)
    opts=generated["runtimeOptions"]
    inp.require(opts.get("tfm")=="net10.0" and "includedFrameworks" not in opts,
                "generated harness runtime target differs")
    opts.pop("framework",None)
    opts["frameworks"]=[{"name":n,"version":"10.0.15"} for n in
                        ("Microsoft.NETCore.App","Microsoft.AspNetCore.App")]
    opts["rollForward"]="Disable"
    inp.write_json(logs/"effective.runtimeconfig.json",generated)
    configpath.write_text(json.dumps(generated,indent=2,sort_keys=True)+"\n")
    runtimeconfig=verify_runtimeconfig(configpath)
    identity={"lane":lane,"workspace":str(work),"installed":installed,"graph":graph,
              "harness_sha256":inp.digest(harness),"product_sha256":inp.digest(actual_product),
              "runtimeconfig_sha256":runtimeconfig,
              "deps_sha256":inp.digest(output/"StreamingLab.deps.json"),
              "outputs":[{"path":x.relative_to(output).as_posix(),"sha256":inp.digest(x)}
                         for x in sorted(output.rglob("*")) if x.is_file()]}
    expected=loaded.expected_identity(identity,pins)
    control=logs/"expected-runtime.json"
    inp.write_json(control,expected)
    probe=logs/"loaded-identity.log"
    probe_env=dict(env,LAB_ROLE="prepare",DOTNET_EnableDiagnostics="0",
                   DOTNET_CLI_HOME="/tmp")
    budget.call([dotnet,harness,"preparation-identity",control],probe,cwd=host,env=probe_env)
    identity["loaded_identity"]=loaded.read_probe(probe,expected)
    inp.write_json(lane_root/"build-identity.json",identity)
    budget.check()
    return identity

def prepare_candidate(run_id, *, reviewed_prior=None, allow_download=False):
    """Source-only integration; no token check/marker or executable service yet."""
    inp.require(re.fullmatch(r"[A-Za-z0-9_-]{1,64}",run_id) is not None,"invalid run identifier")
    budget=inp.PrepareBudget()
    budget.check()
    runs=inp.STATE/"runs";runs.mkdir(exist_ok=True)
    root=runs/run_id;root.mkdir(exist_ok=False)
    archive_dir=inp.STATE/"archives";archive_dir.mkdir(exist_ok=True)
    inp.require(not archive_dir.is_symlink(),"owned archive directory symlink")
    pins=inp.lock()
    archives={}
    for spec in pins["artifacts"]:
        archives[(spec["kind"],spec["version"])]=inp.import_archive(
            spec,archive_dir,budget,root/"archives.log",allow_download=allow_download)
    records={}
    for lane in ("S","M"):
        print('PREPARATION_LANE_START',run_id,lane,flush=True)
        records[lane]=build_lane(root,lane,archives,budget,
                                 None if reviewed_prior is None else reviewed_prior[lane])
    print('PREPARATION_LANES_COMPLETE',run_id,flush=True)
    inp.write_json(root/"candidate-build.json",{"status":"BUILD_ONLY_NOT_QUALIFIED",
                    "run":run_id,"input_sha256":inp.digest(inp.LOCK),"lanes":records})
    return records
