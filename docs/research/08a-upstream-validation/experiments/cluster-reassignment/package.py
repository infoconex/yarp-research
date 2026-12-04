"""8A.2 qualification-only candidate, adapted from the accepted 8A.1 package. No CR case execution."""
import base64, csv, fcntl, json, os, pathlib, re, shutil, signal
import subprocess, sys, tarfile, time, traceback, zipfile, xml.etree.ElementTree as ET
sys.path.insert(0, "/opt/lab")
import lab
import source_inputs

P = pathlib.Path("/opt/cr")
S, E = lab.STATE, lab.EVIDENCE
PRODUCT = S / "cr-product"
READY = S / "cr-ready.json"
QUALIFIED = S / "cr-qualified-graph.json"
LOCK = lab.LOCK
UNIT = ["CR01","CR02","CR03","CR04","CR05","CR06","CR07","CR08","CR09","CR12","CR15"]
FUNCTIONAL = ["CR03","CR05","CR06","CR07","CR10","CR11","CR13","CR14","CR15","CR16","CR17"]
CLASS = "Yarp.ReverseProxy.Forwarder.Tests.CommunityClusterReassignmentQualification."
CASE_CLASS = "Yarp.ReverseProxy.Forwarder.Tests.CommunityClusterReassignmentCases."
CONTROL_REQUESTS = {"unit": {"CR01":3,"CR02":2,"CR03":2,"CR04":6,"CR05":16,"CR06":34,"CR07":80,"CR08":4,"CR09":8,"CR12":8,"CR15":12},
    "functional":{"CR03":3,"CR05":16,"CR06":34,"CR07":80,"CR10":48,"CR11":56,"CR13":12,"CR14":12,"CR15":12,"CR16":4,"CR17":8}}
CONTROLS = [
    ("Yarp.ReverseProxy.Forwarder.Tests.ForwarderMiddlewareTests.Invoke_Works",1),
    ("Yarp.ReverseProxy.Forwarder.Tests.ForwarderMiddlewareTests.NoDestinations_503",1),
    ("Yarp.ReverseProxy.Health.Tests.PassiveHealthCheckMiddlewareTests.Invoke_PassiveHealthCheckIsEnabled_CallPolicy",1),
    ("Yarp.ReverseProxy.Health.Tests.PassiveHealthCheckMiddlewareTests.Invoke_PassiveHealthCheckIsDisabled_DoNothing",1),
    ("Yarp.ReverseProxy.Health.Tests.PassiveHealthCheckMiddlewareTests.Invoke_PassiveHealthCheckIsEnabledButNoDestinationSelected_DoNothing",1),
]
MIB=1024*1024
LIMIT=250*MIB
require=lab.require
write=lab.write_json
digest=lab.digest
read_json=lambda p: json.loads(p.read_text())
START=0.0
DEADLINE=0.0

def elapsed(): return time.time()-START
def remaining(): return min(DEADLINE-time.monotonic(),7200-elapsed())
def arm(seconds):
    global DEADLINE
    require(seconds>0,"phase budget exhausted")
    DEADLINE=time.monotonic()+seconds

def check_resources(offline):
    require(remaining()>0,"phase or aggregate budget exhausted")
    env=lab.preflight(offline)
    counts=dict(x.split() for x in env["cgroup"]["memory.events"].splitlines())
    require(all(int(counts.get(k,0))==0 for k in ("oom","oom_kill","oom_group_kill")),"OOM event")
    return env

def call(args, log, env=None, cwd=None, limit=None, allow_failure=False):
    budget=min(remaining(),limit if limit is not None else 7200)
    require(budget>0,"command would exceed phase budget")
    args=[str(x) for x in args]
    log.parent.mkdir(parents=True,exist_ok=True)
    with log.open("a") as f:
        f.write("\nCOMMAND "+json.dumps(args)+"\nCWD "+str(cwd)+"\n"); f.flush()
        started=time.monotonic()
        proc=subprocess.Popen(args,stdout=f,stderr=subprocess.STDOUT,env=env,cwd=cwd,start_new_session=True)
        try:
            rc=proc.wait(timeout=budget)
        except BaseException:
            try: os.killpg(proc.pid,signal.SIGKILL)
            except ProcessLookupError: pass
            proc.wait()
            f.write("\nINTERRUPTED/TIMEOUT\n")
            raise
        f.write("\nEXIT "+str(rc)+" seconds="+str(time.monotonic()-started)+"\n")
    if not allow_failure: require(rc==0,"command failed: "+log.name)
    return rc

def env_for(lane, work):
    root=lab.WORK/lane
    cache=work/"packages"; cache.mkdir(exist_ok=True)
    return {**os.environ,"DOTNET_ROOT":str(root),"DOTNET_ROLL_FORWARD":"Disable","DOTNET_MULTILEVEL_LOOKUP":"0",
        "DOTNET_CLI_HOME":str(work/"cli"),"NUGET_PACKAGES":str(cache),"NUGET_HTTP_CACHE_PATH":str(work/"http-cache"),
        "NUGET_XMLDOC_MODE":"skip","DOTNET_CLI_TELEMETRY_OPTOUT":"1","DOTNET_NOLOGO":"1",
        "PATH":str(root)+":"+os.environ["PATH"],"MSBUILDDISABLENODEREUSE":"1","DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE":"true",
        "DOTNET_SKIP_FIRST_TIME_EXPERIENCE":"1","DOTNET_CLI_UI_LANGUAGE":"en-US"}

def dotnet(lane): return lab.WORK/lane/"dotnet"

def input_hashes():
    return {p.relative_to(P).as_posix():digest(p) for p in sorted(P.rglob("*")) if p.is_file()}

def stage_archive(a, log):
    dst=lab.CACHE/a["file"]; seed=pathlib.Path("/seed/archives")/a["file"]
    if not dst.exists() and seed.is_file():
        require(not seed.is_symlink(),"seed symlink rejected")
        require(digest(seed,"sha512")==a["sha512"],"historical cache mismatch")
        tmp=dst.with_suffix(".importing")
        try:
            shutil.copyfile(seed,tmp)
            require(digest(tmp,"sha512")==a["sha512"],"cache transfer mismatch")
            tmp.replace(dst)
        finally: tmp.unlink(missing_ok=True)
        with log.open("a") as f: f.write("IMPORTED VERIFIED "+a["file"]+"\n")
    return lab.get_archive(a,log)

def source_urls(config):
    doc=ET.parse(config)
    return sorted(x.attrib["value"] for x in doc.findall("./packageSources/add") if "value" in x.attrib)

def package_record(p, sources):
    # NuGet stores the complete archive hash separately from the unsigned content hash.
    # See NuGet.Client PackageExtractor and PackageArchiveReader.GetContentHash.
    raw=base64.b64encode(bytes.fromhex(digest(p,"sha512"))).decode()
    side=p.with_name(p.name+".sha512")
    require(side.is_file() and side.read_text().strip()==raw,"NuGet archive/sidecar mismatch: "+p.name)
    meta=p.parent/".nupkg.metadata"
    require(meta.is_file(),"missing NuGet provenance: "+p.name)
    metadata=read_json(meta)
    source=metadata.get("source")
    require(source in sources,"unapproved or missing NuGet source: "+str(source))
    content=metadata.get("contentHash")
    require(isinstance(content,str),"missing NuGet content hash: "+p.name)
    decoded=base64.b64decode(content,validate=True)
    require(len(decoded)==64 and base64.b64encode(decoded).decode()==content,"invalid NuGet content hash: "+p.name)
    with zipfile.ZipFile(p) as z:
        signed=".signature.p7s" in z.namelist()
    require(signed or raw==content,"unsigned NuGet archive/content hash mismatch: "+p.name)
    # Signature presence is not signature validation; contentHash is NuGet's restore record.
    return {"archive_sha512":raw,"content_sha512":content,"source":source,
            "signature_entry_present":signed,"metadata_sha256":digest(meta)}

def graph(work, root, run, lane, config):
    out=run/"qualification"/lane
    out.mkdir(parents=True,exist_ok=True)
    shutil.copyfile(config,out/"NuGet.config")
    source_inputs.dependency_evidence(root,out/"resolved-graph.json")
    sources=source_urls(config)
    require(all(u.startswith("https://pkgs.dev.azure.com/dnceng/public/_packaging/") or
                u=="https://api.nuget.org/v3/index.json" for u in sources),"unexpected configured source")
    packages={}
    cache=work/"packages"
    for p in sorted(cache.rglob("*.nupkg")):
        rel=p.relative_to(cache).as_posix()
        packages[rel]=package_record(p,sources)
    require(packages,"no NuGet artifacts")
    # Export before cross-checking assets, including on graph mismatch.
    write(out/"packages.json",packages)
    resolved=read_json(out/"resolved-graph.json")
    for item in resolved:
        for key,value in item.get("libraries",{}).items():
            if value["type"]!="package": continue
            name,version=key.lower().rsplit("/",1)
            matches=[v for k,v in packages.items() if k.startswith(name+"/"+version+"/")]
            require(len(matches)==1,"resolved package archive count mismatch "+key+": "+str(len(matches)))
            require(matches[0]["content_sha512"]==value["sha512"],
                    "resolved asset/NuGet content hash mismatch "+key+
                    ": metadata="+matches[0]["content_sha512"]+" assets="+str(value["sha512"]))
    for assets in root.rglob("project.assets.json"):
        doc=read_json(assets)
        require({pathlib.Path(p) for p in doc.get("packageFolders",{})}=={cache},"unexpected package folder")
    return packages

def artifact(root,name,tfm):
    candidates=[p for p in root.rglob(name+".dll") if p.parent.name==tfm and
        p.with_suffix(".runtimeconfig.json").is_file() and "obj" not in p.parts and "ref" not in p.parts]
    require(len(candidates)==1,"ambiguous or absent compiled artifact "+name+": "+str(candidates))
    return candidates[0]

def exact_runtimeconfig(dll, runtime, out):
    config=dll.with_suffix(".runtimeconfig.json")
    doc=read_json(config)
    write(out/"generated.runtimeconfig.json",doc)
    # Explicit test-only generated runtime configuration; never change product source or product DLL.
    opts=doc["runtimeOptions"]
    opts.pop("framework",None)
    require("includedFrameworks" not in opts,"self-contained test output is not allowed")
    opts["frameworks"]=[{"name":n,"version":runtime} for n in ("Microsoft.NETCore.App","Microsoft.AspNetCore.App")]
    opts["rollForward"]="Disable"
    write(config,doc); write(out/"effective.runtimeconfig.json",doc)
    return digest(config)

def verify_git(source, ref, allowed, log):
    p=subprocess.run(["git","-C",str(source),"status","--porcelain","--untracked-files=all"],
        capture_output=True,text=True,check=True,timeout=10)
    lines=p.stdout.splitlines()
    require(set(lines)=={"?? "+x for x in allowed},"unexpected source tree changes: "+str(lines))
    revision=subprocess.check_output(["git","-C",str(source),"rev-parse","HEAD"],text=True,timeout=10).strip()
    require(revision==ref,"source revision changed")
    with log.open("a") as f: f.write("VERIFIED GIT "+revision+"\n"+p.stdout)

def seed_original_objectmodel(lane, work, spec, env, out, upstream_config):
    """Acquire the previously qualified archive from its original source, without editing upstream."""
    rel="microsoft.testplatform.objectmodel/18.0.1/microsoft.testplatform.objectmodel.18.0.1.nupkg"
    expected={"archive_sha512":"qZKcsS5mN7GMwtpd+tRfAt4Dmg8yVbtWkm9iGfqY2GNOG2qW95NH6zf/FrTLXTiS7rB7zqihWGEcSspOaSK8TQ==","content_sha512":"qT/mwMcLF9BieRkzOBPL2qCopl8hQu6A1P7JWAoj/FMu5i9vds/7cjbJ/LLtaiwWevWLAeD5v5wjQJ/l6jvhWQ==","source":"https://pkgs.dev.azure.com/dnceng/public/_packaging/dotnet-public/nuget/v3/index.json","signature_entry_present":True,"metadata_sha256":"4b1268a794f5108e598cde3ea82f5294258926a008421e7260e9e53280ccb266"}
    source=expected["source"]
    require(source in source_urls(upstream_config),"qualified package source not in pinned upstream config")
    if QUALIFIED.exists():
        require(read_json(QUALIFIED)["M-unit"][rel]==expected,"retained qualified record differs from reviewed original")
    seed=work/"provenance-seed"; seed.mkdir()
    write(seed/"global.json",{"sdk":{"version":spec["sdk"],"rollForward":"disable","allowPrerelease":True}})
    config=seed/"NuGet.config"
    config.write_text('<?xml version="1.0"?><configuration><packageSources><clear/><add key="dotnet-public" value="'+source+'"/></packageSources></configuration>\n')
    project=seed/"seed.csproj"
    project.write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>'+spec["tfm"]+'</TargetFramework><NuGetAudit>false</NuGetAudit></PropertyGroup><ItemGroup><PackageDownload Include="Microsoft.TestPlatform.ObjectModel" Version="[18.0.1]" /></ItemGroup></Project>\n')
    # A separate exact PackageDownload avoids transitive restore changes to the real project.
    # Real NuGet creates its sidecar and metadata; do not fabricate either.
    call([dotnet(lane),"restore",project,"--configfile",config,"--disable-parallel","--verbosity","normal"],
         out/"provenance-seed.log",env,seed)
    actual=package_record(work/"packages"/rel,[source])
    write(out/"provenance-seed.json",{"package":rel,"expected":expected,"actual":actual})
    require(actual==expected,"original qualified package bytes or provenance unavailable; stop without rebaselining")

def prepare_lane(lane, run, prior):
    spec=LOCK["lanes"][lane]; work=PRODUCT/lane; work.mkdir()
    env=env_for(lane,work); tfm=spec["tfm"]; sdk=dotnet(lane)
    out=run/"qualification"/lane; out.mkdir(parents=True)
    log=out/"build.log"
    if lane.endswith("-unit"):
        source=work/"source"; variant="stable" if lane.startswith("S") else "main"
        call(["python3","/opt/lab/source_inputs.py","acquire",variant,source],log)
        ref=LOCK["upstream"][variant]
        globalj=read_json(source/"global.json")
        require(globalj["sdk"]["version"]==spec["sdk"],"upstream SDK pin mismatch")
        for name in ("Microsoft.DotNet.Arcade.Sdk","Microsoft.DotNet.Helix.Sdk"):
            require(globalj["msbuild-sdks"][name]==spec["arcade"],"upstream Arcade/Helix pin mismatch")
        require((globalj.get("test",{}).get("runner")=="Microsoft.Testing.Platform")==lane.startswith("M"),"upstream runner mismatch")
        config=source/"NuGet.config"; cwd=source
        paths=[]
        for name in ("ClusterReassignmentQualification.cs","CrTrace.cs","ClusterReassignmentCases.cs","RecordedClock.cs","ClusterReassignmentHealthCases.cs","ClusterReassignmentAffinityCases.cs"):
            rel="test/ReverseProxy.Tests/Forwarder/Community"+name
            shutil.copyfile(P/"harness"/name,source/rel); paths.append(rel)
        verify_git(source,ref,paths,log)
        project=source/"test/ReverseProxy.Tests/Yarp.ReverseProxy.Tests.csproj"
        props=[f"-p:TestTFMs={tfm}",f"-p:ReleaseTFMs={tfm}","-p:BuildInParallel=false",
               f"-p:RuntimeFrameworkVersion={spec['runtime']}","-p:RollForward=Disable"]
        output_name="Yarp.ReverseProxy.Tests"
    else:
        source=work/"host"; source.mkdir(); cwd=source
        for name in ("Program.cs","LoopbackHost.cs","FunctionalCases.cs","FunctionalAdditionalCases.cs","ClusterReassignment.Functional.csproj"):
            shutil.copyfile(P/"functional"/name,source/name)
        for name in ("CrTrace.cs","RecordedClock.cs"):
            shutil.copyfile(P/"harness"/name,source/name)
        write(source/"global.json",{"sdk":{"version":spec["sdk"],"rollForward":"disable","allowPrerelease":True}})
        config=source/"NuGet.config"
        config.write_text('<?xml version="1.0"?><configuration><packageSources><clear/><add key="nuget.org" value="https://api.nuget.org/v3/index.json"/></packageSources></configuration>\n')
        project=source/"ClusterReassignment.Functional.csproj"
        props=["-p:BuildInParallel=false"]
        if lane.startswith("M"):
            props.append("-p:ProductPath="+prior["M-unit"]["product"])
        output_name="ClusterReassignment.Functional"
    versionlog=out/"sdk-version.log"
    call([sdk,"--version"],versionlog,env,cwd)
    require(spec["sdk"] in versionlog.read_text().splitlines(),"wrong actual SDK")
    call([sdk,"--info"],out/"sdk-info.log",env,cwd)
    if lane=="M-unit": seed_original_objectmodel(lane,work,spec,env,out,config)
    call([sdk,"restore",project,"--configfile",config,"--disable-parallel","--verbosity","normal",*props],log,env,cwd)
    call([sdk,"build",project,"--no-restore","--configuration","Release","--framework",tfm,"-m:1",*props],log,env,cwd)
    packages=graph(work,source,run,lane,config)
    dll=artifact(source,output_name,tfm)
    product=dll.parent/"Yarp.ReverseProxy.dll"
    require(product.is_file(),"product DLL not copied to test output")
    if lane.endswith("-unit"):
        verify_git(source,ref,paths,log)
        source_products=[p for p in source.rglob("Yarp.ReverseProxy.dll") if p.parent.name==tfm and
            "Yarp.ReverseProxy" in p.parts and "obj" not in p.parts and "ref" not in p.parts]
        require(any(digest(p)==digest(product) for p in source_products),"cannot verify source-build product identity")
    elif lane.startswith("S"):
        asset=work/"packages/yarp.reverseproxy/2.3.0/lib/net8.0/Yarp.ReverseProxy.dll"
        require(asset.is_file() and digest(asset)==digest(product),"stable functional is not released net8 asset")
    else:
        require(digest(product)==prior["M-unit"]["product_sha256"],"main functional product differs from main unit product")
    runtime_hash=exact_runtimeconfig(dll,spec["runtime"],out)
    info={"lane":lane,"source":str(source),"dll":str(dll),"dll_sha256":digest(dll),"product":str(product),
          "product_sha256":digest(product),"runtimeconfig_sha256":runtime_hash,"graph":packages}
    write(out/"build.json",info)
    print("BUILT",lane,flush=True)
    return info

def verify_prepared(run, prior):
    require(prior["input_hashes"]==input_hashes(),"package code changed")
    require(prior["input_sha256"]==digest(lab.INPUT),"shared input manifest changed")
    for a in LOCK["artifacts"]:
        require(digest(lab.CACHE/a["file"],"sha512")==a["sha512"],"archive changed")
    for lane,spec in LOCK["lanes"].items():
        root=lab.WORK/lane; fp=prior["installed"][lane]
        require(digest(root/"dotnet")==fp["dotnet_sha256"],"dotnet changed")
        require(digest(root/"shared/Microsoft.NETCore.App"/spec["runtime"]/"System.Private.CoreLib.dll")==fp["corelib_sha256"],"core runtime changed")
        require(digest(root/"shared/Microsoft.AspNetCore.App"/spec["runtime"]/"Microsoft.AspNetCore.Hosting.dll")==fp["aspnet_hosting_sha256"],"ASP.NET runtime changed")
        info=prior["lanes"][lane]; dll=pathlib.Path(info["dll"])
        require(digest(dll)==info["dll_sha256"] and digest(pathlib.Path(info["product"]))==info["product_sha256"],"compiled DLL changed")
        require(digest(dll.with_suffix(".runtimeconfig.json"))==info["runtimeconfig_sha256"],"test runtime config changed")
        work=PRODUCT/lane
        q=run/"qualification"/lane
        sources=source_urls(q/"NuGet.config")
        cache=work/"packages"
        require({p.relative_to(cache).as_posix() for p in cache.rglob("*.nupkg")}==set(info["graph"]),
                "package archive inventory changed")
        for rel,pkg in info["graph"].items():
            require(package_record(cache/rel,sources)==pkg,"package cache or provenance changed: "+rel)
        graph_record=read_json(q/"resolved-graph.json")
        for record in graph_record:
            require(digest(pathlib.Path(info["source"])/record["path"])==record["sha256"],"restored graph changed")
    lab.loopback()

def events(path):
    if not path.is_file(): return []
    return [json.loads(x) for x in path.read_text().splitlines() if x.strip()]

def report_count(path, name, expected):
    require(path.is_file(),"native runner did not create report")
    doc=ET.parse(path)
    if path.suffix==".trx":
        rows=[e for e in doc.iter() if e.tag.rsplit("}",1)[-1]=="UnitTestResult"]
        require(len(rows)==expected and all(name in e.attrib.get("testName","") for e in rows),"VSTest selection/count mismatch")
        require(all(e.attrib.get("outcome") in ("Passed","Failed") for e in rows),"VSTest skipped or invalid result")
        return all(e.attrib.get("outcome")=="Passed" for e in rows)
    rows=[e for e in doc.iter() if e.tag.rsplit("}",1)[-1]=="test"]
    require(len(rows)==expected and all(name in (e.attrib.get("name","")+" "+e.attrib.get("method","")) for e in rows),"MTP selection/count mismatch")
    require(all(e.attrib.get("result") in ("Pass","Fail") for e in rows),"MTP skipped or invalid result")
    return all(e.attrib.get("result")=="Pass" for e in rows)

def invoke_unit(lane, info, method, folder, expected=1, trace=False, limit=30, request_limit=2000, scientific=False):
    folder.mkdir(parents=True,exist_ok=False)
    work=PRODUCT/lane; env=env_for(lane,work)
    if trace: env["CR_TRACE"]=str(folder/"trace.jsonl")
    env["CR_REQUEST_LIMIT"]=str(request_limit)
    env["CR_SCENARIO_MODE"]="scientific" if scientific else "control"
    dll=pathlib.Path(info["dll"]); short=method.rsplit(".",1)[-1]
    if lane.startswith("S"):
        args=[dotnet(lane),"vstest",dll,"/TestCaseFilter:FullyQualifiedName="+method,
              "/Logger:trx;LogFileName=result.trx","/ResultsDirectory:"+str(folder)]
        report=folder/"result.trx"
    else:
        args=[dotnet(lane),dll,"--filter-method",method,"--report-xunit-xml","--report-xunit-xml-filename","result.xml",
              "--results-directory",folder,"--seed","1750","--parallel","none"]
        report=folder/"result.xml"
    rc=call(args,folder/"stdout-stderr.log",env,dll.parent,limit,True)
    require(report.is_file(),f"native runner exit {rc}: missing {report.name}; inspect stdout-stderr.log")
    passed=report_count(report,short,expected)
    require((rc==0)==passed,"native runner exit/report mismatch")
    return rc,passed

def invoke_functional(lane,info,case,folder,request_limit=2000,scientific=False):
    folder.mkdir(parents=True,exist_ok=False)
    env=env_for(lane,PRODUCT/lane); env["CR_TRACE"]=str(folder/"trace.jsonl")
    require((scientific and case in FUNCTIONAL) or (not scientific and (case in ("identity","control") or case in ["control-"+c for c in FUNCTIONAL])),"functional dispatcher mode mismatch")
    env["CR_REQUEST_LIMIT"]=str(request_limit)
    env["CR_SCENARIO_MODE"]="scientific" if scientific else "control"
    dll=pathlib.Path(info["dll"])
    rc=call([dotnet(lane),dll,case],folder/"stdout-stderr.log",env,dll.parent,30,True)
    return rc,rc==0

def qualify_identity(lane,info,run):
    q=run/"qualification"/lane
    if lane.endswith("-unit"):
        dll=pathlib.Path(info["dll"])
        if lane.startswith("M"):
            helpfile=q/"native-help.log"
            call([dotnet(lane),dll,"--help"],helpfile,env_for(lane,PRODUCT/lane),dll.parent,30)
            helptext=helpfile.read_text()
            # Match complete option lines, not prefixes of different options.
            for switch in ("--filter-method","--report-xunit-xml","--report-xunit-xml-filename",
                           "--results-directory","--seed","--parallel"):
                require(re.search(r"^\s*"+re.escape(switch)+r"\s*$",helptext,re.MULTILINE) is not None,
                        "actual MTP runner lacks required switch "+switch)
        rc,passed=invoke_unit(lane,info,CLASS+"QualificationIdentity",q/"identity",trace=True)
    else:
        rc,passed=invoke_functional(lane,info,"identity",q/"identity")
    require(passed and rc==0,"identity probe failed")
    es=events(q/"identity/trace.jsonl")
    ids=[e["detail"] for e in es if e["kind"]=="identity"]
    require(len(ids)==1,"identity probe missing or repeated")
    data=ids[0]; version=LOCK["lanes"][lane]["runtime"]
    require(data["runtime"]==version,"actual runtime version differs")
    root=lab.WORK/lane/"shared"
    for key,framework in (("core","Microsoft.NETCore.App"),("aspnet","Microsoft.AspNetCore.App")):
        require(pathlib.Path(data[key]).is_relative_to(root/framework/version),"actual framework binding differs")
    require(digest(pathlib.Path(data["product"]))==info["product_sha256"],"loaded product identity differs")
    write(q/"actual-identity.json",data)
    print("QUALIFIED IDENTITY",lane,flush=True)

def qualify_case_controls(run, prior):
    # One isolated baseline-only execution per applicable case/lane; no C perturbation.
    # Count control traffic separately, including the four previously run loopback requests.
    totals={lane:(7 if lane.endswith("-functional") else 0) for lane in LOCK["lanes"]}
    outcomes=[]
    def preserve():
        write(run/"qualification-requests.json",totals)
        write(run/"scenario-controls.json",outcomes)
    for kind, cases in (("unit",UNIT),("functional",FUNCTIONAL)):
        for case in cases:
            for lane in ("S-"+kind,"M-"+kind):
                check_resources(True)
                folder=run/"scenario-controls"/lane/case
                entry={"lane":lane,"case":case,"expected_requests":CONTROL_REQUESTS[kind][case],
                    "status":"INCONCLUSIVE","trace":(folder/"trace.jsonl").relative_to(run).as_posix()}
                outcomes.append(entry)
                try:
                    budget=2000-totals[lane]
                    require(budget>=entry["expected_requests"],"qualification request cap")
                    if kind=="unit":
                        rc,passed=invoke_unit(lane,prior["lanes"][lane],CASE_CLASS+case,folder,trace=True,request_limit=budget)
                    else:
                        rc,passed=invoke_functional(lane,prior["lanes"][lane],"control-"+case,folder,request_limit=budget)
                    entry["exit"]=rc
                    es=events(folder/"trace.jsonl")
                    starts=[e["detail"] for e in es if e["kind"]=="request-start"]
                    totals[lane]+=len(starts);entry["observed_requests"]=len(starts)
                    entry["perturbations"]=sum(s.get("mode")=="C" for s in starts)
                    require(entry["perturbations"]==0,"unexpected cluster-only perturbation")
                    require(totals[lane]<=2000,"qualification request cap exceeded")
                    asserts=[e["detail"] for e in es if e["kind"]=="assertion"]
                    complete=[e["detail"] for e in es if e["kind"]=="scenario-completed"]
                    entry["assertions"]=len(asserts)
                    entry["nonpassing"]=[x for x in asserts if x.get("status")!="PASS"]
                    require(passed and rc==0,"native control execution did not pass")
                    require(len(starts)==entry["expected_requests"],"baseline schedule incomplete")
                    require(asserts and not entry["nonpassing"],"baseline assertion failed")
                    require(len(complete)==1 and complete[0].get("failures")==[],"completion evidence absent")
                    require([e.get("seq") for e in es]==list(range(1,len(es)+1)),"trace sequence incomplete")
                    entry["status"]="PASS"
                except Exception as exc:
                    entry["error"]=str(exc)
                    # Even on runner/report failure account all visible starts. No guessed completion.
                    if "observed_requests" not in entry:
                        try:
                            starts=[e["detail"] for e in events(folder/"trace.jsonl") if e["kind"]=="request-start"]
                            totals[lane]+=len(starts);entry["observed_requests"]=len(starts)
                            entry["perturbations"]=sum(s.get("mode")=="C" for s in starts)
                        except Exception:
                            entry["request_accounting"]="incomplete"
                    if entry.get("perturbations",0) or entry.get("request_accounting")=="incomplete" or totals[lane]>2000:
                        preserve();raise
                preserve()
                print("SCENARIO CONTROL",lane,case,entry["status"],flush=True)
                check_resources(True)
    require(len(outcomes)==44 and all(e["status"]=="PASS" for e in outcomes),
        "one or more scenario baseline controls failed; review evidence, scientific execution disabled")
    return outcomes,totals

SCIENCE_REQUESTS = {
    "unit":{"CR01":4,"CR02":4,"CR03":3,"CR04":9,"CR05":24,"CR06":51,"CR07":140,"CR08":6,"CR09":12,"CR12":12,"CR15":18},
    "functional":{"CR03":4,"CR05":24,"CR06":51,"CR07":140,"CR10":72,"CR11":84,"CR13":16,"CR14":16,"CR15":18,"CR16":8,"CR17":8}}
STAGES = {f"CR{n:02d}":stage for stage,ns in enumerate(((1,2,3),(4,5,6),(7,8,9),(10,11,12),(13,14),(15,16,17)),1) for n in ns}

PRIOR_RUN = "20261204T041050244Z-7d49ae33"
PRIOR_REV = "951c1c1a60f554f24d31f6e2f178be9050a9f8ef"
PRIOR_SEAL = "d8f54ab52c1a084188c577562f2042b688f1dc9c4470a1ad0df3b2034c456df6"
PRIOR_WALL = 419.590
RECONCILED = {("M-unit",c,1) for c in ("CR01","CR04","CR07","CR12")}

def failure_exit(lane):
    return 2 if lane=="M-unit" else 1

def resume_state(run,prior,rows,assertions,requests):
    old=E/PRIOR_RUN
    require(old.is_dir() and not old.is_symlink(),"retained first execution required")
    require(digest(old/"SHA256SUMS")==PRIOR_SEAL,"prior evidence seal differs")
    entries={}
    for line in (old/"SHA256SUMS").read_text().splitlines():
        sha,rel=line.split("  ",1)
        path=pathlib.PurePosixPath(rel)
        require(not path.is_absolute() and ".." not in path.parts and rel not in entries,"invalid prior seal path")
        f=old/rel
        require(f.is_file() and not f.is_symlink() and digest(f)==sha,"prior evidence changed: "+rel)
        entries[rel]=sha
    require(len(entries)==325 and set(entries)=={f.relative_to(old).as_posix() for f in old.rglob("*") if f.is_file() and f.name!="SHA256SUMS"},"prior evidence coverage differs")
    op=read_json(old/"prepare.json"); om=read_json(old/"runner.json")
    require(op["source_revision"]==om["source_revision"]==PRIOR_REV and om["run"]==PRIOR_RUN,"prior source identity differs")
    require(om["qualification"]=="EXACT_BINDINGS_NAMED_LOOPBACK_AND_SCENARIO_CONTROLS_PASS","prior qualification absent")
    require(op["input_sha256"]==prior["input_sha256"] and op["installed"]==prior["installed"],"resume SDK/runtime inputs differ")
    require({k:v for k,v in op["input_hashes"].items() if k!="package.py"}=={k:v for k,v in prior["input_hashes"].items() if k!="package.py"},"scientific harness changed")
    for lane in prior["lanes"]:
        for k in ("dll_sha256","product_sha256","runtimeconfig_sha256","graph"):
            require(op["lanes"][lane][k]==prior["lanes"][lane][k],"resume artifact differs "+lane+" "+k)
        require(digest(old/"qualification"/lane/"resolved-graph.json")==digest(run/"qualification"/lane/"resolved-graph.json"),"resume resolved graph differs")
    old_summary=read_json(old/"scientific-summary.json")
    require(len(old_summary)==52,"prior schedule count differs")
    previous_requests={lane:0 for lane in requests}
    reviewed={}
    for entry in old_summary:
        lane,case,n=entry["lane"],entry["case"],entry["repetition"]
        key=(lane,case,n)
        require(key in rows and key not in reviewed,"duplicate or invalid prior repetition")
        folder=old/"raw"/lane/case/str(n)
        es=events(folder/"trace.jsonl")
        checks=[e["detail"] for e in es if e["kind"]=="assertion"]
        starts=[e["detail"] for e in es if e["kind"]=="request-start"]
        bad=[x["assertion"] for x in checks if x["status"]=="FAIL"]
        done=[e["detail"] for e in es if e["kind"]=="scenario-completed"]
        require([e["seq"] for e in es]==list(range(1,len(es)+1)) and len(starts)==SCIENCE_REQUESTS[lane.split("-")[1]][case],"prior trace/schedule incomplete")
        require(checks and all(x["status"] in ("PASS","FAIL") for x in checks) and len(done)==1 and done[0]["failures"]==bad,"prior control/completion invalid")
        require(entry["exit"]==(failure_exit(lane) if bad else 0),"prior exit mismatch")
        if lane.endswith("-unit"):
            report=folder/("result.xml" if lane=="M-unit" else "result.trx")
            require(report_count(report,case,1)==(not bad),"prior native report mismatch")
        status="FAIL" if bad else "PASS"
        if key in RECONCILED:
            require(entry["status"]=="INCONCLUSIVE" and entry.get("error")=="native result/trace mismatch" and status=="FAIL" and entry["exit"]==2,"unexpected reconciliation")
        else: require(entry["status"]==status,"prior disposition differs")
        rows[key]=status
        reviewed[key]=status
        previous_requests[lane]+=len(starts)
    require(set(RECONCILED).issubset(reviewed) and list(reviewed.values()).count("PASS")==30 and list(reviewed.values()).count("FAIL")==22,"reconciliation counts differ")
    require(previous_requests==read_json(old/"requests.json"),"prior request accounting differs")
    require(read_json(old/"qualification-requests.json")=={"S-unit":175,"M-unit":175,"S-functional":292,"M-functional":292},"prior qualification counts differ")
    # Preserve original sealed directory verbatim inside the new evidence package.
    dst=run/"prior"/PRIOR_RUN
    shutil.copytree(old,dst)
    require(digest(dst/"SHA256SUMS")==PRIOR_SEAL and all(digest(dst/rel)==sha for rel,sha in entries.items()),"prior copy differs")
    with (old/"results.csv").open(newline="") as f:
        for a in csv.DictReader(f):
            key=(a["lane"],a["case_id"],int(a["run"]))
            require(key in reviewed,"prior assertion references unknown repetition")
            notes=json.loads(a["notes"])
            if key in RECONCILED:
                require(a["status"]=="INCONCLUSIVE" and notes["raw_status"] in ("PASS","FAIL"),"prior assertion reconciliation mismatch")
                a["status"]=notes["raw_status"]
                notes["administrative_reconciliation"]="MTP assertion failure exit2; original CSV preserved"
            a["evidence_path"]="prior/"+PRIOR_RUN+"/"+a["evidence_path"]
            a["notes"]=json.dumps(notes,ensure_ascii=False)
            assertions.append([a[k] for k in ("case_id","lane","run","assertion","expected","observed","status","evidence_path","notes")])
    require(len(assertions)==6144,"prior assertion row count differs")
    requests.update(previous_requests)
    return {"prior_run":PRIOR_RUN,"prior_seal":PRIOR_SEAL,"carried":52,"corrected":4,
            "prior_requests":previous_requests,"prior_qualification_requests":read_json(old/"qualification-requests.json")}

def scientific_run(run,prior,rows,assertions,requests,control_requests,qualification_seconds):
    resumed=resume_state(run,prior,rows,assertions,requests)
    write(run/"resumption.json",resumed)
    # One continuation only; preserve this state even if execution is interrupted.
    marker=S/"cr-scientific-continuation-20261204T041050244Z-7d49ae33.json"
    require(not marker.exists(),"scientific continuation already attempted; review evidence before further action")
    write(marker,{"run":run.name,"prior":PRIOR_RUN})
    # Conservative allowance: charge the full baseline qualification wall time to both scientific phases.
    # Existing named native tests are not counted by the custom trace; reserve 32 request equivalents
    # for them in each unit lane, conservatively above their five selected single-test methods.
    budgets={lane:2000-control_requests[lane]-resumed["prior_qualification_requests"][lane]-(64 if lane.endswith("-unit") else 0) for lane in requests}
    for lane,budget in budgets.items():
        kind=lane.split("-")[1]
        pending=sum(SCIENCE_REQUESTS[kind][case] for (l,case,n),status in rows.items() if l==lane and status=="NOT RUN")
        require(requests[lane]+pending<=budget,"cumulative scientific schedule exceeds lane cap")
    invalid_stages=set()
    summaries=[]
    def preserve():
        save_rows(run,rows,assertions)
        write(run/"requests.json",requests)
        write(run/"scientific-summary.json",summaries)
        write(run/"stopped-stages.json",sorted(invalid_stages))
    preserve()
    for kind,cases in (("unit",UNIT),("functional",FUNCTIONAL)):
        arm(min(2400-qualification_seconds-PRIOR_WALL,7200-elapsed()-PRIOR_WALL))
        for case in cases:
            for lane in ("S-"+kind,"M-"+kind):
                for n in (1,2,3):
                    if rows[(lane,case,n)]!="NOT RUN" or STAGES[case] in invalid_stages: continue
                    check_resources(True)
                    folder=run/"raw"/lane/case/str(n)
                    expected=SCIENCE_REQUESTS[kind][case]
                    key=(lane,case,n)
                    entry={"lane":lane,"case":case,"repetition":n,"expected_requests":expected,"status":"INCONCLUSIVE"}
                    summaries.append(entry)
                    err=None
                    checks=[]; es=[]; rc=None; passed=False
                    try:
                        budget=budgets[lane]-requests[lane]
                        require(budget>=expected,"remaining lane request cap insufficient")
                        if kind=="unit":
                            rc,passed=invoke_unit(lane,prior["lanes"][lane],CASE_CLASS+case,folder,trace=True,request_limit=budget,scientific=True)
                        else:
                            rc,passed=invoke_functional(lane,prior["lanes"][lane],case,folder,request_limit=budget,scientific=True)
                        entry["exit"]=rc
                    except Exception as exc:
                        err=str(exc)
                    # Never turn an absent native report, a timeout, or an incomplete trace into a counterexample.
                    try:
                        es=events(folder/"trace.jsonl")
                        starts=[e["detail"] for e in es if e["kind"]=="request-start"]
                        requests[lane]+=len(starts)
                        entry["observed_requests"]=len(starts)
                        entry["cluster_only_requests"]=sum(x.get("mode")=="C" for x in starts)
                        checks=[e for e in es if e["kind"]=="assertion"]
                        done=[e["detail"] for e in es if e["kind"]=="scenario-completed"]
                        bad=[e["detail"]["assertion"] for e in checks if e["detail"].get("status")=="FAIL"]
                        entry["assertions"]=len(checks)
                        entry["failed_assertions"]=len(bad)
                        require(requests[lane]<=budgets[lane],"lane cap exceeded")
                        require([e.get("seq") for e in es]==list(range(1,len(es)+1)),"trace sequence incomplete")
                        require(len(starts)==expected,"scientific schedule incomplete")
                        require(case=="CR17" or entry["cluster_only_requests"]>0,"missing cluster-only perturbation")
                        require(checks and all(e["detail"].get("status") in ("PASS","FAIL","INCONCLUSIVE") for e in checks),"assertion evidence missing or invalid")
                        require(not any(e["detail"].get("status")=="INCONCLUSIVE" for e in checks),"invalid control or observability")
                        require(len(done)==1 and done[0].get("failures")==bad,"completion/assertion evidence mismatch")
                        require(err is None and passed==(not bad) and rc==(failure_exit(lane) if bad else 0),"native result/trace mismatch")
                        entry["status"]="FAIL" if bad else "PASS"
                    except Exception as exc:
                        entry["error"]=(err+"; " if err else "")+str(exc)
                        if "observed_requests" not in entry: entry["request_accounting"]="incomplete"
                    rows[key]=entry["status"]
                    # Raw assertion dispositions are retained; invalidate interpretation if the row did not complete.
                    for e in checks:
                        detail=e["detail"]
                        status=detail["status"] if entry["status"]!="INCONCLUSIVE" else "INCONCLUSIVE"
                        assertions.append([case,lane,n,detail["assertion"],json.dumps(detail["expected"]),
                            json.dumps(detail.get("observed")),status,(folder/"trace.jsonl").relative_to(run).as_posix(),
                            json.dumps({"seq":e["seq"],"raw_status":detail["status"],"control":detail.get("control"),"detail":detail.get("detail")},ensure_ascii=False)])
                    if entry["status"]=="INCONCLUSIVE" or (case in ("CR13","CR14") and entry["status"]=="FAIL"):
                        invalid_stages.add(STAGES[case])
                    preserve()
                    print("SCIENTIFIC",lane,case,n,entry["status"],flush=True)
                    if entry.get("request_accounting")=="incomplete" or requests[lane]>budgets[lane]:
                        raise RuntimeError("unsafe request accounting; stop all stages")
                    check_resources(True)
                    checks=[] # prevent reuse of evidence after any subsequent exception
    return {"attempted_this_run":len(summaries),"carried":52,"status_counts":{status:list(rows.values()).count(status) for status in ("PASS","FAIL","INCONCLUSIVE","NOT RUN")},"stopped_stages":sorted(invalid_stages),"requests":requests}

def create_rows():
    return {(lane,case,n):"NOT RUN" for lane in LOCK["lanes"] for case in
        (UNIT if lane.endswith("-unit") else FUNCTIONAL) for n in (1,2,3)}

def save_rows(run,rows,assertions):
    with (run/"case-results.csv").open("w",newline="") as f:
        w=csv.writer(f); w.writerow(["lane","case","repetition","status"])
        for (lane,case,n),status in rows.items(): w.writerow([lane,case,n,status])
    with (run/"results.csv").open("w",newline="") as f:
        w=csv.writer(f); w.writerow(["case_id","lane","run","assertion","expected","observed","status","evidence_path","notes"])
        w.writerows(assertions)

def seal(run, manifest_path, manifest):
    write(manifest_path,manifest); lab.seal(run)
    dest=E/(run.name+"-"+manifest["phase"]+".tar.gz")
    with tarfile.open(dest,"w:gz",compresslevel=6) as t:
        t.add(run,arcname=run.name)
    if dest.stat().st_size>LIMIT:
        manifest["status"]="BLOCKED_EVIDENCE_CAP"
        write(manifest_path,manifest); lab.seal(run)
        dest.unlink()
        return False
    return True

def main():
    global START
    require(len(sys.argv)==2 and sys.argv[1] in ("prepare","runner"),"prepare or runner required")
    phase=sys.argv[1]; mode=os.environ.get("CR_MODE","qualify")
    require(mode in ("qualify","execute"),"explicit qualify or execute mode required")
    token=os.environ.get("CR_RUN_ID","")
    require(re.fullmatch(r"[A-Za-z0-9_-]{8,80}",token),"valid host run ID required")
    START=float(os.environ["CR_START_EPOCH"])
    require(0<=elapsed()<7200,"invalid or expired host wall start")
    if mode=="execute": require(elapsed()+PRIOR_WALL<7200,"cumulative execution wall budget exhausted")
    require(int(os.environ["CR_HOST_FREE_BYTES"])>=LOCK["profile"]["freeDiskBytes"],"physical backing disk space not verified")
    rev=os.environ.get("CR_SOURCE_REVISION","")
    require(re.fullmatch("[0-9a-f]{40}",rev),"host source commit required")
    S.mkdir(exist_ok=True); E.mkdir(exist_ok=True)
    with (S/"cr-phase.lock").open("a") as lock:
        fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
        run=E/token
        if phase=="prepare":
            READY.unlink(missing_ok=True)
            run.mkdir(exist_ok=False)
        else:
            run.mkdir(exist_ok=True)
        manifest={"phase":phase,"scope":"8A.2","mode":mode,"run":token,"source_revision":rev,
            "spec_revision":"f10f04cc715b5a4b0db77db598da924c522473db",
            "accepted_community_revision":"93d06245b93ca56cc6db8d7001a519b7eb83c7db",
            "start_epoch":START,"elapsed_at_start":elapsed(),"started":lab.utc(),"status":"BLOCKED","seed":1750,
            "input_sha256":digest(lab.INPUT),"input_hashes":input_hashes()}
        log=run/(phase+".log"); rc=1
        rows=create_rows(); assertions=[]; requests={lane:0 for lane in LOCK["lanes"]}
        try:
            previous=PRIOR_WALL if mode=="execute" else 0
            arm((2400-elapsed()-previous) if phase=="prepare" else min(2400-previous,7200-elapsed()-previous))
            qualification_started=time.monotonic()
            manifest["environment"]=check_resources(phase=="runner")
            if phase=="prepare":
                shutil.copyfile(lab.INPUT,run/"inputs.json")
                shutil.copyfile("/opt/lab/os-packages.tsv",run/"os-packages.tsv")
                lab.CACHE.mkdir(exist_ok=True)
                for p in (lab.WORK,PRODUCT):
                    if p.exists(): shutil.rmtree(p)
                    p.mkdir()
                def alarm(sig,frame): raise TimeoutError("preparation wall budget exhausted")
                signal.signal(signal.SIGALRM,alarm); signal.setitimer(signal.ITIMER_REAL,max(0.001,remaining()))
                try:
                    archives={(a["kind"],a["version"]):stage_archive(a,log) for a in LOCK["artifacts"]}
                    manifest["archives"]=[{"file":a["file"],"sha512":digest(archives[(a["kind"],a["version"])],"sha512")} for a in LOCK["artifacts"]]
                    manifest["installed"]={}
                    for lane,spec in LOCK["lanes"].items():
                        manifest["installed"][lane]=lab.install_lane(lane,spec,archives,log)
                        check_resources(False)
                    manifest["lanes"]={}
                    for lane in ("S-unit","M-unit","S-functional","M-functional"):
                        manifest["lanes"][lane]=prepare_lane(lane,run,manifest["lanes"])
                        check_resources(False)
                    manifest["status"]="PREPARED_REVIEW_REQUIRED"; rc=0
                finally: signal.setitimer(signal.ITIMER_REAL,0)
            else:
                require(READY.is_file(),"missing unused successful preparation")
                token_data=read_json(READY); READY.unlink()
                require(token_data=={"run":token,"mode":mode,"revision":rev,"start_epoch":START},"preparation handoff mismatch")
                prior=read_json(run/"prepare.json")
                require(prior["status"]=="PREPARED_REVIEW_REQUIRED","preparation not successful")
                require(prior["elapsed_at_finish"]<=2400,"preparation exceeded cap")
                verify_prepared(run,prior)
                # All four actual bindings must qualify before scientific controls/cases.
                for lane,info in prior["lanes"].items(): qualify_identity(lane,info,run)
                normalized={lane:info["graph"] for lane,info in prior["lanes"].items()}
                if QUALIFIED.exists(): require(read_json(QUALIFIED)==normalized,"previous qualified dependency graph changed")
                for lane in ("S-unit","M-unit"):
                    for index,(method,count) in enumerate(CONTROLS,1):
                        rc0,passed=invoke_unit(lane,prior["lanes"][lane],method,run/"controls"/lane/str(index),count)
                        require(rc0==0 and passed,"upstream named baseline control failed")
                for lane in ("S-functional","M-functional"):
                    rc0,passed=invoke_functional(lane,prior["lanes"][lane],"control",run/"controls"/lane/"loopback")
                    require(rc0==0 and passed,"loopback baseline control failed")
                manifest["qualification"]="EXACT_BINDINGS_AND_NAMED_CONTROLS_AND_LOOPBACK_BASELINE_PASS; scenario-specific qualification pending"
                scenario_results, control_requests=qualify_case_controls(run,prior)
                manifest["scenario_controls"]={"count":len(scenario_results),"requests":control_requests}
                manifest["qualification"]="EXACT_BINDINGS_NAMED_LOOPBACK_AND_SCENARIO_CONTROLS_PASS"
                write(QUALIFIED,normalized)
                if mode=="execute":
                    manifest["scientific"]=scientific_run(run,prior,rows,assertions,requests,control_requests,time.monotonic()-qualification_started)
                    manifest["status"]="SCIENTIFIC_EVIDENCE_REVIEW_REQUIRED"
                    manifest["scientific_status"]="REVIEW_REQUIRED; PASS/FAIL are prospective assertions, not acceptance"
                else:
                    manifest["status"]="QUALIFIED_FOUNDATION_FOR_PACKAGE_REVIEW_REQUIRED"
                    manifest["scientific_status"]="NOT RUN; qualification only"
                rc=0
                write(run/"requests.json",requests)
                save_rows(run,rows,assertions)
            check_resources(phase=="runner")
        except Exception:
            manifest["error"]=traceback.format_exc(); manifest["status"]="BLOCKED"; rc=1
            with log.open("a") as f: f.write(manifest["error"])
            if phase=="runner": save_rows(run,rows,assertions)
        finally:
            manifest["finished"]=lab.utc(); manifest["elapsed_at_finish"]=elapsed()
            manifest["resource_observations"]=lab.metrics()
            if not seal(run,run/(phase+".json"),manifest): rc=1
            if rc==0 and (remaining()<=0 or (phase=="prepare" and elapsed()>2400)):
                manifest["status"]="BLOCKED_WALL_BUDGET"; rc=1
                manifest["elapsed_after_export"]=elapsed()
                seal(run,run/(phase+".json"),manifest)
            if phase=="prepare" and rc==0: write(READY,{"run":token,"mode":mode,"revision":rev,"start_epoch":START})
            print(json.dumps({k:v for k,v in manifest.items() if k not in ("lanes","input_hashes")},indent=2),flush=True)
            print("EVIDENCE",run,flush=True)
        return rc

if __name__=="__main__":
    sys.exit(main())
