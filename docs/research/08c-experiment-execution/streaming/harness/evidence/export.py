"""Qualification evidence export inside the capped, network-none exporter.

Retains role and preparation source evidence in named volumes. Export only
explicitly enumerated files. Never include state archives, binaries, keys,
payloads, credentials or arbitrary host filesystem content.
"""
import csv
import json
from pathlib import Path
import shutil

from ..orchestration import prepared as p
from .seal import seal,RAW_LIMIT,safe_name
from .feasibility import project

def write_csv(path,rows,columns):
    with path.open("x",encoding="utf-8",newline="") as f:
        w=csv.DictWriter(f,fieldnames=columns,extrasaction="ignore")
        w.writeheader()
        for row in rows:
            w.writerow({k:(json.dumps(v,separators=(",",":")) if isinstance(v,(dict,list)) else v)
                        for k,v in row.items()})

def run():
    run,authority,envelope=p.context()
    base=p.EVIDENCE/"export";base.mkdir(exist_ok=False)
    root=base/"raw";root.mkdir()
    copied=0
    expected=set()
    print('QUALIFICATION_EXPORT_START',flush=True)
    def copy(source,name):
        nonlocal copied
        p.require(safe_name(name) and source.is_file() and not source.is_symlink(),"invalid evidence source")
        size=source.stat().st_size
        copied+=size
        p.require(copied<=RAW_LIMIT,"raw evidence cap exceeded")
        dest=root/name
        dest.parent.mkdir(parents=True,exist_ok=True)
        p.require(not dest.exists(),"duplicate evidence")
        shutil.copyfile(source,dest)
        expected.add(name)
        if len(expected)%25==0:print('QUALIFICATION_EXPORT_PROGRESS',len(expected),flush=True)
    def optional(source,name):
        if source.exists():copy(source,name)
    host=p.read(Path("/host/host-final.json"))
    p.require(host["run"]==run and host["reservation"]==authority.reservation,"host evidence identity mismatch")
    for f in sorted(Path("/host").rglob("*")):
        p.require(not f.is_symlink(),"host evidence symlink")
        if f.is_file():
            name=f.relative_to("/host").as_posix()
            p.require(safe_name(name),"unexpected host evidence file")
            copy(f,"host/"+name)
    optional(Path("/observed/prepare/prepared-report.json"),"prepare/prepared-report.json")
    optional(Path("/observed/admit/admitted.json"),"prepare/admitted.json")
    for flavor in (run+"-cold",run):
        for lane in ("S","M"):
            folder=p.STATE/"runs"/flavor/lane
            prefix="prepare/"+("cold" if flavor.endswith("-cold") else "warm")+"/"+lane
            optional(folder/"build-identity.json",prefix+"/build-identity.json")
            for f in sorted((folder/"logs").glob("*")):
                if f.is_file() and f.suffix in (".log",".json"):
                    copy(f,prefix+"/logs/"+f.name)
        optional(p.STATE/"runs"/flavor/"archives.log","prepare/"+("cold" if flavor.endswith("-cold") else "warm")+"/archives.log")
    copy(p.CONTROL/"configuration.json","configuration.json")
    copy(p.ROOT/"os-packages.tsv","prepare/os-packages.tsv")
    catalog=p.read(p.ROOT/"harness/qualification-trials.json")
    cases=[];assertions=[];requests=[];ledger=[];metric_rows=[]
    event_path=root/"events.jsonl"
    all_pass=True
    with event_path.open("x",encoding="utf-8") as events:
        for trial in catalog["trials"]:
            name=trial["trial"];report_path=Path("/observed/collector")/name/"trial-result.json"
            report=p.read(report_path) if report_path.exists() else None
            status=report["status"] if report else "NOT RUN"
            all_pass=all_pass and status=="PASS"
            cases.append({"trial":name,"lane":trial["lane"],"control":trial["cell_id"],"mode":trial["mode"],
                          "status":status,"reserved_requests":trial["reserved_requests"],
                          "reserved_traffic_bytes":trial["reserved_traffic_bytes"],
                          "reason":report.get("reason","") if report else "",
                          "evidence_ref":"roles/collector/"+name+"/trial-result.json" if report else ""})
            result_by={a["correlation"]:a for a in report.get("attempts",[])} if report else {}
            for batch in trial["batches"]:
                for a in batch:
                    corr=a["correlation"];result=result_by.get(corr)
                    requests.append({"trial":name,"lane":trial["lane"],"correlation":corr,
                                     "role":a["role"],"expected":a["qualification_expected"],
                                     "observed":result.get("observed") if result else None,
                                     "status":result["status"] if result else "NOT RUN"})
                    if result:
                        assertions.append({"trial":name,"correlation":corr,
                            "predicate":"qualification control contract (raw role evidence retained)",
                            "expected":a["qualification_expected"],"observed":result["observed"],
                            "status":result["status"]})
            for role in trial["roles"]:
                folder=Path("/observed")/role/name
                if not folder.exists():continue
                for f in sorted(folder.iterdir()):
                    if f.is_file() and (f.name in ("events.jsonl","metrics.csv","collector-metrics.csv",
                            "trial-result.json","oracles.json","isolation.json") or
                            f.name.startswith("batch-") and f.suffix==".json"):
                        copy(f,"roles/"+role+"/"+name+"/"+f.name)
                    else:p.require(not f.is_symlink(),"unexpected evidence link")
                raw=folder/"events.jsonl"
                if raw.exists():
                    with raw.open(encoding="utf-8") as stream:
                        for line in stream:
                            p.require(len(line)<=8192,"event line bound")
                            e=json.loads(line)
                            e["trial"]=name;events.write(json.dumps(e,separators=(",",":"))+"\n")
                            if e["phase"] in ("commit","duplicate-commit-attempt"):
                                ledger.append({"trial":name,**e})
                for filename in ("metrics.csv","collector-metrics.csv"):
                    f=folder/filename
                    if f.exists():
                        with f.open(encoding="utf-8",newline="") as stream:
                            for row in csv.DictReader(stream):
                                metric_rows.append({"trial":name,"role":role,**row})
                                p.require(len(metric_rows)<=100000,"qualification metric row bound")
    expected.add("events.jsonl")
    write_csv(root/"cases.csv",cases,["trial","lane","control","mode","status","reserved_requests","reserved_traffic_bytes","reason","evidence_ref"])
    write_csv(root/"assertions.csv",assertions,["trial","correlation","predicate","expected","observed","status"])
    write_csv(root/"requests.csv",requests,["trial","lane","correlation","role","expected","observed","status"])
    write_csv(root/"ledger.csv",ledger,["trial","seq","utc","ticks","frequency","boot","role","phase","correlation","attempt","bytes","detail"])
    keys=sorted({k for x in metric_rows for k in x}-{"trial","role"})
    write_csv(root/"metrics.csv",metric_rows,["trial","role",*keys])
    expected|={"cases.csv","assertions.csv","requests.csv","ledger.csv","metrics.csv"}
    feasibility=project(p.ROOT,catalog,Path("/observed/collector"),Path("/host"))
    p.write_once(root/"feasibility.json",feasibility)
    expected.add("feasibility.json")
    p.write_once(root/"manifest.json",{"schema":1,"run":run,"scope":"QUALIFICATION_ONLY",
        "status":"REVIEW_REQUIRED" if all_pass and host["status"]=="COMPLETED" else "INCONCLUSIVE",
        "science":"NOT RUN","feasibility":feasibility["status"],"reservation":authority.reservation,
        "implementation_revision":authority.implementation_revision,"image_id":envelope["image_id"],
        "host":host,"planned_trials":18,"planned_attempts":116,"all_trial_controls_passed":all_pass,
        "completed_trials":sum(x["status"]=="PASS" for x in cases),
        "note":"No automatic scientific approval or readiness inference from archive integrity."})
    expected.add("manifest.json")
    print('QUALIFICATION_EXPORT_SEAL',flush=True)
    result=seal(root,base/(run+".zip"),expected)
    p.write_once(base/"archive.json",result)
    print("EVIDENCE_SEALED "+result["zip_sha256"],flush=True)
