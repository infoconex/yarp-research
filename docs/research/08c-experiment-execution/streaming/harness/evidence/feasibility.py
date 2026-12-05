"""Planning sensitivity analysis, never scientific approval."""
import json
from ..orchestration.plans import read_accepted

MIB=1024**2
ESTIMATES={"S01":30,"S02":70,"S03":110,"S04":215,"S05":100,"S06":25}

def project(root,catalog,collector,host):
    samples=[];missing=[]
    for trial in catalog["trials"]:
        name=trial["trial"]
        report=collector/name/"trial-result.json"
        wall=host/(name+"-wall.json")
        if not report.is_file() or not wall.is_file():
            missing.append(name);continue
        r=json.loads(report.read_text());w=json.loads(wall.read_text())
        if r["status"]!="PASS" or w["trial"]!=name or not r.get("durations"):
            missing.append(name);continue
        elapsed=max(x["elapsed_seconds"] for x in r["durations"])
        payload=sum(x["request_bytes"]+x["response_bytes"] for x in r["durations"])
        samples.append({"trial":name,"control":trial["cell_id"],"mode":trial["mode"],
            "lane":trial["lane"],"full_wall_seconds":w["wall_seconds"],
            "longest_request_seconds":elapsed,
            "aggregate_payload_mib_s":payload/MIB/elapsed if elapsed>0 and trial["concurrency"]==len(r["durations"]) else None,
            "unallocated_wall_seconds":max(0,w["wall_seconds"]-elapsed)})
    report={"status":"INCONCLUSIVE","samples":samples,"missing":missing,
            "planning_minutes":ESTIMATES,"planning_total_minutes":550,
            "note":"Planning sensitivity only. No scientific case or capability was tested."}
    if missing:return report
    rates=[s["aggregate_payload_mib_s"] for s in samples if s["control"] in ("H1-C4","H2-C4")]
    if len(rates)!=10 or any(x is None or x<=0 for x in rates):return report
    rate=min(16,min(rates))
    overhead=max(4,max(s["unallocated_wall_seconds"] for s in samples if s["control"]!="identity-controls"))
    seconds=dict.fromkeys(ESTIMATES,0.0)
    for row in read_accepted(root,"scientific-schedule.csv"):
        payload=int(row["payload_bound_one_leg_bytes"])/MIB
        extra=payload*max(0,1/rate-1/16)
        seconds[row["group"]]+=float(row["planning_seconds"])+overhead-4+extra
    projected={g:s/60 for g,s in seconds.items()}
    report.update({"effective_rate_mib_s":rate,"overhead_sensitivity_seconds":overhead,
                   "projected_minutes":projected,"total_minutes":sum(projected.values()),
                   "status":"REVIEW_REQUIRED",
                   "estimate_exceeded":sum(projected.values())>550 or any(projected[g]>estimate for g,estimate in ESTIMATES.items()),
                   "group_estimate_deviation_minutes":{g:projected[g]-estimate for g,estimate in ESTIMATES.items()},
                   "note":"Conservative sensitivity: unallocated wall is not measured startup alone; "
                          "paced bytes also charged for slower rate. No change to workload or approval."})
    return report
