"""Distinct science authority and admission. No owner approval or grant exists.

The host must verify live main, ancestry and exact owner approval plus central
record before staging. These checks only bind staged evidence, not a distributed
lock. Retained qualified state is mounted read-only. No old qualification token
can authorize science. This module is deliberately not a standalone CLI.
"""
import hashlib
import math
import json
import os
from pathlib import Path
import re
from dataclasses import dataclass
from . import prepared as p
from .authority import QualificationAuthority,valid_sha,canonical,file_sha,require,write_once,RETIRED_TOKENS
from .plans import expand,PINS

@dataclass(frozen=True)
class ScientificAuthority:
    reservation:str
    grant_revision:str
    confirmed_main:str
    record_sha256:str
    implementation_revision:str
    qualification_revision:str
    owner_approval_revision:str
    approval_sha256:str

def context():
    run=os.environ.get("LAB_RUN","")
    require(re.fullmatch(r"[a-z0-9_-]{8,48}",run),"invalid science run")
    release=p.read(p.ROOT/"harness/release-status.json",4096)
    require(release.get("scientific_source_ready") is True and
            release["qualification_launch_enabled"] is True and
            release["science_launch_enabled"] is False,"scientific source hold")
    envelope=p.read(p.CONTROL/"science-authority.json",65536)
    a=ScientificAuthority(**envelope["authority"])
    require(re.fullmatch(r"8C1-SCI-[A-Za-z0-9_-]{1,64}",a.reservation),"fresh scientific reservation required")
    require(all(valid_sha(x) for x in (a.grant_revision,a.confirmed_main,a.implementation_revision,
                a.qualification_revision,a.owner_approval_revision)),"invalid revision binding")
    require(valid_sha(a.record_sha256,64) and valid_sha(a.approval_sha256,64),"invalid authority hashes")
    record=(p.CONTROL/"reservation.md").read_text(encoding="utf-8")
    require(hashlib.sha256(record.encode()).hexdigest()==a.record_sha256,"central record changed")
    active=[]
    for line in record.splitlines():
        if line.startswith("|"):
            cells=[x.strip() for x in line.strip("|").split("|")]
            if len(cells)==5 and cells[3]=="ACTIVE":active.append(cells)
    require(len(active)==1 and active[0][0]==a.reservation and active[0][1]=="8C.1"
            and "scientific execution" in active[0][4].lower() and
            "Current status: ACTIVE" in record,"exclusive scientific grant missing")
    require(all(x in record for x in (a.implementation_revision,a.qualification_revision,a.owner_approval_revision)),
            "central grant missing exact review and approval revisions")
    approval_path=p.CONTROL/"science-go-no-go.json"
    require(file_sha(approval_path)==a.approval_sha256,"owner approval document changed")
    approval=p.read(approval_path,65536)
    require(approval.get("decision")=="APPROVE_S01_S06_SCIENTIFIC_EXECUTION" and
            approval.get("qualification_status")=="QUALIFIED" and
            approval.get("implementation_revision")==a.implementation_revision and
            approval.get("qualification_revision")==a.qualification_revision and
            approval.get("feasibility")=="REVIEWED_PLANNING_ESTIMATES" and
            approval.get("qualification_controls_passed") is True,"scientific owner go/no-go missing")
    require(envelope["run_id"]==run and envelope["image_id"]==approval["image_id"]==os.environ.get("LAB_IMAGE_ID"),
            "scientific run/image binding")
    require(re.fullmatch(r"[a-z0-9_-]{8,48}",approval["qualification_run"]) and
            approval["qualification_run"]!=run and approval["qualification_reservation"]!=a.reservation and
            approval["qualification_reservation"] not in RETIRED_TOKENS,
            "qualification/science identity collision")
    require(all(valid_sha(approval[x],64) for x in ("prepared_marker_sha256","qualification_zip_sha256")),
            "qualification evidence binding missing")
    for name,cap in (("qualification_requests",256),("qualification_traffic_bytes",16*1024**3),
                     ("qualification_raw_bytes",2*1024**3),("qualification_zip_bytes",200*1024**2)):
        require(type(approval[name]) is int and 0<approval[name]<=cap,"qualification budget evidence invalid")
    for name in ("prepare_wall_seconds","qualification_wall_seconds","qualification_export_seconds"):
        value=approval[name]
        require(type(value) in (int,float) and math.isfinite(value) and value>=0,
                "invalid observed elapsed time")
    return run,a,envelope,approval

def qualified_binding(approval):
    qrun=approval["qualification_run"]
    root=p.STATE/"runs"/qrun
    marker=root/"markers/prepared.json"
    require(file_sha(marker)==approval["prepared_marker_sha256"],"qualified preparation marker changed")
    doc=p.read(marker,65536);b=doc["binding"]
    require(doc["kind"]=="PREPARED_NOT_QUALIFIED" and b["run_id"]==qrun
            and b["authority"]["reservation"]==approval["qualification_reservation"]
            and b["authority"]["implementation_revision"]==approval["implementation_revision"]
            and b["image_id"]==approval["image_id"],"qualified binding mismatch")
    consumed=p.read(root/"markers/consumed.json",65536)
    require(consumed=={"schema":1,"kind":"QUALIFICATION_CONSUMED","marker_sha256":approval["prepared_marker_sha256"],
                       "run_id":qrun,"reservation":approval["qualification_reservation"]},
            "qualification was not consumed")
    return b

def admit():
    p.cgroup_verify("collector")
    run,a,envelope,approval=context()
    b=qualified_binding(approval)
    # Recompute the complete original binding once, under the capped admission
    # role, against the same immutable image and retained read-only state.
    qauth=QualificationAuthority(**b["authority"])
    recreated=p.binding_for(approval["qualification_run"],qauth,
                {"image_id":b["image_id"],"configuration_sha256":b["configuration_sha256"]})
    require(p.validate_binding(recreated)==b,"qualified graph/image/code/input drift")
    plan_dir=p.CONTROL/"science-plan";plan_dir.mkdir(exist_ok=False)
    index={};requests=traffic=0
    for trial in expand(p.ROOT):
        dest=plan_dir/(trial["trial"]+".json")
        write_once(dest,trial);index[trial["trial"]]=file_sha(dest)
        requests+=trial["reserved_requests"];traffic+=trial["reserved_traffic_bytes"]
    require(len(index)==2028 and requests==7632 and traffic==232926801408,"frozen science schedule drift")
    require(requests+approval["qualification_requests"]<=9000 and
            traffic+approval["qualification_traffic_bytes"]<=260*1024**3,"overall package limits")
    index_path=p.CONTROL/"science-plan-index.json"
    write_once(index_path,{"schema":1,"schedule_blob":PINS["scientific-schedule.csv"],"trials":index})
    marker={"schema":1,"kind":"SCIENCE_ADMITTED","run_id":run,"reservation":a.reservation,
            "authority_sha256":file_sha(p.CONTROL/"science-authority.json"),
            "approval_sha256":a.approval_sha256,"index_sha256":file_sha(index_path),
            "prepared_marker_sha256":approval["prepared_marker_sha256"],
            "image_id":approval["image_id"],"qualification_revision":a.qualification_revision}
    write_once(p.CONTROL/"science-admitted.json",marker)
    write_once(p.EVIDENCE/"science-admitted.json",marker)
    print("SCIENCE_ADMITTED_REVIEW_REQUIRED",flush=True)

def runtime():
    run,a,envelope,approval=context()
    b=qualified_binding(approval)
    path=p.CONTROL/"science-admitted.json";marker=p.read(path,65536)
    require(marker["kind"]=="SCIENCE_ADMITTED" and marker["run_id"]==run and
            marker["reservation"]==a.reservation and marker["image_id"]==approval["image_id"] and
            marker["authority_sha256"]==file_sha(p.CONTROL/"science-authority.json") and
            marker["approval_sha256"]==a.approval_sha256 and
            marker["prepared_marker_sha256"]==approval["prepared_marker_sha256"] and
            marker["index_sha256"]==file_sha(p.CONTROL/"science-plan-index.json"),"scientific admission changed")
    return run,a,approval,b,file_sha(path)

def trial():
    name=os.environ.get("LAB_TRIAL","")
    require(re.fullmatch(r"t[1-9][0-9]{0,3}-[SM]-[123]",name),"invalid frozen science trial")
    index=p.read(p.CONTROL/"science-plan-index.json")
    path=p.CONTROL/"science-plan"/(name+".json")
    require(name in index["trials"] and index["trials"][name]==file_sha(path),"trial descriptor drift")
    t=p.read(path,1048576)
    require(t["trial"]==name and t["group"] in ("S01","S02","S03","S04","S05","S06")
            and t["execution_permitted"] is False,"unregistered science trial")
    return t

def reserve(t,marker):
    # Require contiguous schedule and the independent prior host receipt.
    control=p.CONTROL/t["trial"];control.mkdir(exist_ok=False)
    seq=t["sequence"]
    if seq>1:
        index=p.read(p.CONTROL/"science-plan-index.json")
        names=[name for name in index["trials"] if name.split("-")[0]=="t"+str(seq-1)]
        require(len(names)==1,"missing predecessor")
        previous=p.read(p.CONTROL/names[0]/"host-trial-closed.json",65536)
        require(previous["trial"]==names[0] and previous["sequence"]==seq-1
                and previous["marker_sha256"]==marker and previous["continue_permitted"] is True
                and previous["all_owned_roles_exited"] is True,
                "previous trial not safely closed")
    write_once(control/"reserved.json",{"trial":t["trial"],"sequence":seq,"marker_sha256":marker,
               "requests":t["reserved_requests"],"traffic_bytes":t["reserved_traffic_bytes"]})
    return control
