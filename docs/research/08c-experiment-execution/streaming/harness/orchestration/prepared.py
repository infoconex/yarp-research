"""Qualification preparation, admission and binding. No standalone CLI.

Only invoked by the reviewed host adapter inside owned capped containers.
No scientific authorization. All previous state is preserved.
"""
import hashlib
import json
import os
from pathlib import Path
import re
import time
from .authority import (QualificationAuthority, PreparationBinding, validate_qualification,
    write_prepared_marker, consume_prepared_marker, validate_binding, canonical, file_sha,
    require, write_once, RETIRED_RUNS)
from ..preparation import inputs, build, identity as loaded
from ..evidence.observation import detector_control

ROOT=Path("/opt/streaming")
STATE=Path("/state")
CONTROL=Path("/control")
EVIDENCE=Path("/evidence")

def read(path,limit=32*1024**2):
    require(path.is_file() and not path.is_symlink() and 0<path.stat().st_size<=limit,
            "missing or oversized required document")
    return json.loads(path.read_text(encoding="utf-8"))

def context():
    run=os.environ.get("LAB_RUN","")
    require(re.fullmatch(r"[a-z0-9_-]{1,64}",run) and run not in RETIRED_RUNS,
            "invalid or retired owned run")
    envelope=read(CONTROL/"authority.json")
    authority=QualificationAuthority(**envelope["authority"])
    record=(CONTROL/"reservation.md").read_text(encoding="utf-8")
    validate_qualification(record,authority)
    require(envelope["run_id"]==run and envelope["image_id"]==os.environ.get("LAB_IMAGE_ID"),
            "run/image authority mismatch")
    require(envelope["configuration_sha256"]==file_sha(CONTROL/"configuration.json"),
            "frozen configuration mismatch")
    return run,authority,envelope

def tree_hash():
    records=[]
    for directory in ("harness","data"):
        for p in sorted((ROOT/directory).rglob("*")):
            require(not p.is_symlink(),"source symlink")
            if p.is_file():
                # Python bytecode is not an accepted input and must not be written.
                require("__pycache__" not in p.parts and p.suffix!=".pyc","unexpected generated code")
                records.append([p.relative_to(ROOT).as_posix(),file_sha(p)])
    return hashlib.sha256(canonical(records)).hexdigest()

def binding_for(run,authority,envelope):
    root=STATE/"runs"/run
    records={}
    graph={}
    cold_records={}
    for lane in ("S","M"):
        path=root/lane/"build-identity.json"
        identity=read(path)
        require(identity["lane"]==lane,"build identity mismatch")
        loaded.validate_observed(identity["loaded_identity"],loaded.expected_identity(identity,inputs.lock()))
        cold_path=STATE/"runs"/(run+"-cold")/lane/"build-identity.json"
        cold_identity=read(cold_path)
        require(cold_identity["lane"]==lane,"cold build identity mismatch")
        loaded.validate_observed(cold_identity["loaded_identity"],loaded.expected_identity(cold_identity,inputs.lock()))
        cold_records[lane]=file_sha(cold_path)
        output=root/lane/"workspace/host/bin/Release/net10.0"
        require(set(x["path"] for x in identity["outputs"])==
                {p.relative_to(output).as_posix() for p in output.rglob("*") if p.is_file()},
                "compiled output coverage changed")
        for x in identity["outputs"]:
            p=output/x["path"]
            require(not p.is_symlink() and file_sha(p)==x["sha256"],"compiled output changed")
        for x in identity["graph"]["assets"]+identity["graph"]["locks"]:
            p=root/lane/"workspace"/x["path"]
            require(not p.is_symlink() and file_sha(p)==x["sha256"],"resolved graph changed")
        for name,package in identity["graph"]["packages"].items():
            path_pkg=root/lane/"packages"/name
            import base64
            actual=base64.b64encode(bytes.fromhex(inputs.digest(path_pkg,"sha512"))).decode()
            require(actual==package["archive_sha512"] and
                    file_sha(path_pkg.parent/".nupkg.metadata")==package["metadata_sha256"],
                    "NuGet package or provenance changed")
        records[lane]=file_sha(path)
        graph[lane]=hashlib.sha256(canonical(identity["graph"])).hexdigest()
    for a in inputs.lock()["artifacts"]:
        p=STATE/"archives"/a["file"]
        require(p.is_file() and not p.is_symlink() and inputs.digest(p,"sha512")==a["sha512"],
                "archive changed after preparation")
    return PreparationBinding(run,authority,envelope["image_id"],file_sha(ROOT/"harness/inputs.json"),
        tree_hash(),envelope["configuration_sha256"],file_sha(ROOT/"harness/qualification-trials.json"),
        records,graph,cold_records)

def marker_controls(root,binding):
    # Deliberately separate scratch markers; never touch the actual run marker.
    folder=root/"marker-controls";folder.mkdir(exist_ok=False)
    findings=[]
    def expect_failure(name,action):
        try:action()
        except (RuntimeError,FileNotFoundError,FileExistsError,ValueError):
            findings.append({"control":name,"result":"PASS","expected":"rejected"})
        else:raise RuntimeError("marker negative unexpectedly accepted: "+name)
    missing=folder/"missing";missing.mkdir()
    expect_failure("missing-marker",lambda:consume_prepared_marker(missing,binding,"0"*64))
    changed=folder/"changed";changed.mkdir()
    original=write_prepared_marker(changed,binding)
    with (changed/"prepared.json").open("ab") as f:f.write(b" ")
    expect_failure("changed-marker",lambda:consume_prepared_marker(changed,binding,original))
    once=folder/"once";once.mkdir()
    sha=write_prepared_marker(once,binding)
    from dataclasses import replace
    wrong=replace(binding,configuration_sha256="0"*64)
    expect_failure("wrong-binding",lambda:consume_prepared_marker(once,wrong,sha))
    require(consume_prepared_marker(once,binding,sha),"valid marker did not consume")
    findings.append({"control":"valid-once","result":"PASS","expected":"consumed"})
    expect_failure("repeated-consume",lambda:consume_prepared_marker(once,binding,sha))
    return findings

def verify_fixtures():
    catalog=read(ROOT/"harness/fixtures/s02.json")
    require(catalog["fixture_count"]==len(catalog["fixtures"])==46,"fixture catalog count")
    ids=set();result=[]
    for f in catalog["fixtures"]:
        require(f["id"] not in ids and 0<f["byte_count"]<=131072,"fixture identity or size")
        ids.add(f["id"])
        encoding={"utf8":"utf-8","utf16le":"utf-16-le","utf16be":"utf-16-be"}[f["encoding"]]
        initial=bytes.fromhex(f["bom_hex"]);sha=hashlib.sha256(initial);size=len(initial)
        for segment in f["segments"]:
            b=segment["text"].encode(encoding,errors="strict")
            repeat=segment["repeat"]
            require(type(repeat) is int and repeat>0 and b and size+len(b)*repeat<=f["byte_count"],"recipe bound")
            for _ in range(repeat):sha.update(b)
            size+=len(b)*repeat
        require(size==f["byte_count"] and sha.hexdigest()==f["sha256"],"independent fixture checksum")
        offsets=f["split_offsets"]
        require(offsets==sorted(set(offsets)) and all(0<x<size for x in offsets),"split range")
        require(f["pause_after_offset"] is None or f["pause_after_offset"] in offsets,"pause boundary")
        end=f["discriminator_end_offset_exclusive"]
        require(end is None or 0<end<=size,"discriminator boundary")
        result.append({"fixture":f["id"],"bytes":size,"sha256":sha.hexdigest(),"split_offsets":offsets})
    return result

def prepare():
    run,authority,envelope=context()
    started=time.monotonic()
    print("PREPARATION_FIXTURE_CHECK",flush=True)
    # Both independent builds share only immutable verified archive bytes, not
    # compiled product/workspace. A warm build uses cold exact generated locks.
    fixtures=verify_fixtures()
    cold=build.prepare_candidate(run+"-cold",allow_download=False)
    warm=build.prepare_candidate(run,reviewed_prior=cold,allow_download=False)
    root=STATE/"runs"/run
    print("PREPARATION_BINDING_CHECK",flush=True)
    binding=binding_for(run,authority,envelope)
    findings=marker_controls(root,binding)
    detector=detector_control()
    markers=root/"markers";markers.mkdir(exist_ok=False)
    sha=write_prepared_marker(markers,binding)
    report={"status":"PREPARED_NOT_QUALIFIED","run":run,"marker_sha256":sha,
            "binding":validate_binding(binding),"marker_controls":findings,"attempt_detector_control":detector,"fixture_integrity":fixtures,
            "cold":{l:file_sha(STATE/"runs"/(run+"-cold")/l/"build-identity.json") for l in cold},
            "warm":{l:file_sha(root/l/"build-identity.json") for l in warm},
            "elapsed_seconds":time.monotonic()-started}
    write_once(EVIDENCE/"prepared-report.json",report)
    print("PREPARED_NOT_QUALIFIED",flush=True)

def admit():
    run,authority,envelope=context()
    binding=binding_for(run,authority,envelope)
    root=STATE/"runs"/run
    marker=root/"markers"/"prepared.json"
    sha=file_sha(marker)
    reviewed=read(CONTROL/"prepared-acceptance.json")
    require(reviewed=={"run":run,"reservation":authority.reservation,
                       "marker_sha256":sha,"reviewed":True},
            "prepared evidence review missing or mismatched")
    require(consume_prepared_marker(root/"markers",binding,sha),"one-use marker rejected")
    write_once(EVIDENCE/"admitted.json",{"status":"QUALIFICATION_CONSUMED","run":run,
                                       "reservation":authority.reservation,"marker_sha256":sha})
    print("QUALIFICATION_CONSUMED",flush=True)

def runtime_context():
    run,authority,envelope=context()
    root=STATE/"runs"/run
    marker=root/"markers"/"prepared.json"
    sha=file_sha(marker)
    consumed=read(root/"markers"/"consumed.json",65536)
    require(consumed=={"schema":1,"kind":"QUALIFICATION_CONSUMED","marker_sha256":sha,
                       "run_id":run,"reservation":authority.reservation},"marker not consumed for this run")
    binding=read(marker,65536)["binding"]
    require(binding["run_id"]==run and binding["authority"]["reservation"]==authority.reservation
            and binding["configuration_sha256"]==envelope["configuration_sha256"]
            and binding["image_id"]==envelope["image_id"],"runtime marker identity mismatch")
    return run,authority,envelope,sha,binding

def load_trial():
    name=os.environ.get("LAB_TRIAL","")
    require(re.fullmatch(r"[A-Za-z0-9_-]{1,80}",name),"invalid qualification trial")
    catalog=read(ROOT/"harness/qualification-trials.json")
    require(catalog["scope"]=="QUALIFICATION_ONLY_NOT_AUTHORITY" and len(catalog["trials"])==18,
            "qualification catalog mismatch")
    trial=next((t for t in catalog["trials"] if t["trial"]==name),None)
    require(trial and trial["group"]=="Q00" and trial["explicit_proxy_replay"]==0
            and not trial["execution_permitted"],"nonqualification trial denied")
    return trial

def runtime_identity(run,lane,binding):
    root=STATE/"runs"/run/lane
    record=root/"build-identity.json"
    require(file_sha(record)==binding["lane_build_record_sha256"][lane],"build record hash mismatch")
    b=read(record)
    output=root/"workspace/host/bin/Release/net10.0"
    for p,expected in [(output/"StreamingLab.dll",b["harness_sha256"]),
                        (output/"Yarp.ReverseProxy.dll",b["product_sha256"]),
                        (output/"StreamingLab.runtimeconfig.json",b["runtimeconfig_sha256"]),
                        (output/"StreamingLab.deps.json",b["deps_sha256"])]:
        require(file_sha(p)==expected,"runtime file changed")
    identity={"lane":lane,"product_sha256":b["product_sha256"],"harness_sha256":b["harness_sha256"],
              "corelib_sha256":b["installed"]["corelib_sha256"],
              "asp_net_hosting_sha256":b["installed"]["aspnet_sha256"],
              "upstream_commit":inputs.lock()["upstream"]["stable" if lane=="S" else "main"]}
    require(b["lane"]==lane,"runtime lane mismatch")
    loaded.validate_observed(b["loaded_identity"],identity)
    return root/"sdk"/"dotnet",output/"StreamingLab.dll",identity

def role_limit(role):
    spec=inputs.lock()["roles"][role.replace("-","_")]
    return {"cpu_max":str(round(spec["cpu"]*100000))+" 100000",
            "memory_bytes":spec["memory"],"pids":spec["pids"]}

def cgroup_verify(role):
    p=Path("/sys/fs/cgroup");expected=role_limit(role)
    require((p/"cpu.max").read_text().strip()==expected["cpu_max"]
            and int((p/"memory.max").read_text())==expected["memory_bytes"]
            and int((p/"memory.swap.max").read_text())==0
            and int((p/"pids.max").read_text())==expected["pids"],"role effective cgroup mismatch")
    require(not any(line.split()[0] in ("oom","oom_kill","oom_group_kill") and int(line.split()[1])>0
                    for line in (p/"memory.events").read_text().splitlines()),"role OOM")
    require(int((p/"memory.swap.current").read_text())==0,"role swap")

def isolation(*, negative=False):
    # Internal bridge should not provide a default IPv4/IPv6 route. Do not
    # attempt real external service access. Host also inspects Internal=true,
    # no additional network attachments/ports, and runs bounded TEST-NET probe.
    routes=Path("/proc/net/route").read_text().splitlines()[1:]
    require(not any(x.split()[1]=="00000000" for x in routes if len(x.split())>=8),
            "IPv4 default route present")
    p=Path("/proc/net/ipv6_route")
    if p.exists():
        require(not any(x.split()[0]=="0"*32 and x.split()[1]=="00" and x.split()[-1]!="lo"
                        for x in p.read_text().splitlines()),"IPv6 default route present")
    result={"ipv4_default_route":False,"ipv6_external_default_route":False}
    if negative:
        # TEST-NET-1 only; no DNS, no payload, no real service. Route checks
        # precede this bounded negative. Refusal/timeout alone is not proof.
        import socket
        import errno
        with socket.socket(socket.AF_INET,socket.SOCK_STREAM) as client:
            client.settimeout(1)
            code=client.connect_ex(("192.0.2.1",443))
        require(code in (errno.ENETUNREACH,errno.EHOSTUNREACH,errno.EACCES,errno.EPERM),
                "reserved-address isolation negative did not establish unreachable network")
        result["test_net_negative"]={"address":"192.0.2.1","port":443,"errno":code,"status":"PASS"}
    return result
