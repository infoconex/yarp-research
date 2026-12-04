"""Static trial expansion and budget checks. No execution entry point.

The accepted schedule remains authoritative; this module produces per-attempt
descriptors for a future controller, not traffic or qualification evidence.
"""
import csv
import hashlib
import json
from pathlib import Path

MIB = 1024**2
BODY = 150*MIB
METADATA = 16384
PINS = {
    "workload-cells.csv":"32c25b732e6b3ac22f18fe412e5bea2b6799a973",
    "scientific-schedule.csv":"430ca1e62a2d36903075c7f10397f96e892c22f5",
    "qualification-controls.csv":"3c3bac6317db9076c84fa54287b317df880b4f3c",
}

def require(value, message):
    if not value:
        raise ValueError(message)

def read_accepted(root, filename):
    # The accepted CSV Git blobs contain LF; normalize a Windows checkout's CRLF.
    b = (root / "data" / filename).read_bytes().replace(b"\r\n",b"\n")
    git_sha = hashlib.sha1(b"blob " + str(len(b)).encode("ascii") + b"\0" + b).hexdigest()
    require(git_sha == PINS[filename], "accepted CSV changed: " + filename)
    return list(csv.DictReader(b.decode("utf-8").splitlines()))

def attempt(trial, phase, index, *, request, response, **kw):
    require(0 <= request <= BODY+1 and 0 <= response <= BODY+1, "body size outside contract")
    return {"correlation":trial+"-"+phase+"-"+str(index),"phase":phase,
            "request_bytes":request,"response_bytes":response, **kw}

def expand(root):
    cells = read_accepted(root,"workload-cells.csv")
    schedule = read_accepted(root,"scientific-schedule.csv")
    catalog = json.loads((root/"harness/workload-plan.json").read_text())
    recipes = json.loads((root/"harness/fixtures/s02.json").read_text())
    by_id = {x["cell_id"]:x for x in catalog["cells"]}
    recipe_by_id = {x["id"]:x for x in recipes["fixtures"]}
    require(len(cells)==len(by_id)==153 and len(schedule)==2028, "accepted count mismatch")
    require(set(by_id)=={x["cell_id"] for x in cells}, "cell mapping mismatch")
    accepted_by_id = {x["cell_id"]:x for x in cells}
    seen=set()
    totals=[0,0]
    for sequence,row in enumerate(schedule,1):
        cell=by_id[row["cell_id"]]
        accepted=accepted_by_id[row["cell_id"]]
        group=row["group"]; mode=row["mode"]; lane=row["lane"]; rep=int(row["rep"])
        trial="t"+str(sequence)+"-"+lane+"-"+str(rep)
        key=(row["cell_id"],mode,lane,rep)
        require(int(row["sequence"])==sequence and key not in seen and lane in ("S","M")
                and rep in (1,2,3) and int(row["seed"])==8100+rep, "trial identity/order mismatch")
        seen.add(key)
        c=int(row["concurrency"]); legs=1 if mode=="direct" else 2
        require(group==cell["group"]==accepted["group"] and c==cell["concurrency"]==int(accepted["concurrency"])
                and 1<=c<=4 and int(row["legs"])==legs, "trial topology mismatch")
        batches=[]
        if int(row["pre_controls"]):
            batches.append([attempt(trial,"pre",i,request=1024,response=1024,role="A",format="soap11")
                            for i in range(int(row["pre_controls"]))])
        if int(row["warmup_requests"]):
            req,resp=(1024,MIB) if cell["direction"]=="download" else (MIB,1024)
            require(int(row["warmup_requests"])==c, "warmup slot count")
            batches.append([attempt(trial,"warmup",i,request=req,response=resp,role="A",
                                     format=cell["format"],pace_seconds=15)
                            for i in range(c)])
        kind=cell["kind"]; main=[]
        if kind=="transport-series":
            for i,item in enumerate(cell["series"]):
                size=1024 if item.startswith("1k") else 10*MIB
                outcome=item.split("-",1)[1]
                main.append([attempt(trial,"main",i,request=size,response=size,role="A",
                              format=cell["format"],outcome=outcome)])
        elif kind=="classification-fixture":
            recipe=recipe_by_id[cell["fixture_id"]]
            main.append([attempt(trial,"main",0,request=recipe["byte_count"],response=1024,
                          role=cell["role"],format=recipe["format"],fixture_id=recipe["id"],
                          selector=recipe["headers"]["X-Lab-Target"],
                          split_offsets=recipe["split_offsets"],pause_after_offset=recipe["pause_after_offset"])])
        elif kind in ("cap-boundary","gzip-boundary","malformed-framing"):
            req=cell["main_bytes_per_slot"] if kind=="cap-boundary" else MIB if kind=="gzip-boundary" else 1024
            main.append([attempt(trial,"main",0,request=req,response=1024,role="A",format=cell["format"],
                         known_length=cell.get("known_length",True),expect_continue=cell.get("expect_continue",False),
                         locked_feature=cell.get("locked_feature"),kind=kind,
                         decoded_bytes=cell["main_bytes_per_slot"] if kind=="gzip-boundary" else None,
                         raw_cell_id=cell["cell_id"] if kind=="malformed-framing" else None,
                         request_is_upper_bound=kind=="gzip-boundary")])
        elif kind=="streaming-window":
            size=cell["main_bytes_per_slot"]
            req,resp=(1024,size) if cell["direction"]=="download" else (size,1024)
            main.append([attempt(trial,"main",i,request=req,response=resp,role="A",format=cell["format"],
                         sink_read_rate=cell["sink_read_rate"]) for i in range(c)])
        elif kind=="event-fault":
            size=cell["main_bytes_per_slot"]
            req,resp=(1024,size) if cell["direction"]=="download" else (size,1024)
            if cell["fault"]!="total":
                # Preserve full 10 MiB each-direction allowance for event-gated phase tests.
                req=resp=10*MIB
            main.append([attempt(trial,"main",0,request=req,response=resp,role="A",format=cell["format"],
                         fault=cell["fault"],gate=cell["phase"],rate=cell.get("rate",0),
                         total_seconds=cell.get("total_seconds"),idle_seconds=cell.get("idle_seconds"))])
        elif kind=="ambiguous-commit":
            main.append([attempt(trial,"main",0,request=10*MIB,response=1024,role="A",
                         format=cell["format"],fault=cell["fault_phase"],
                         explicit_proxy_replay=mode=="negative-replay")])
        else:
            raise ValueError("unknown case kind")
        batches.extend(main)
        if int(row["post_controls"]):
            batches.append([attempt(trial,"post",i,request=1024,response=1024,role="A",format="soap11")
                            for i in range(int(row["post_controls"]))])
        flat=[a for batch in batches for a in batch]
        require(len(flat)==int(row["total_requests"])-int(row["explicit_replay"]),
                "request descriptor mismatch")
        require(sum(len(b) for b in main)==int(row["main_requests"]) and
                all(1<=len(b)<=c for b in batches), "offered concurrency mismatch")
        replay=int(row["explicit_replay"])
        require(replay==(1 if mode=="negative-replay" else 0), "explicit replay mismatch")
        actual_bound=sum(a["request_bytes"]+a["response_bytes"] for a in flat)
        if replay:
            actual_bound+=int(accepted["main_payload_bound_one_leg_bytes"])
        reserved=int(row["reserved_traffic_bytes"])
        require(legs*(actual_bound+(len(flat)+replay)*METADATA)<=reserved, "descriptor exceeds accepted reservation")
        totals[0]+=len(flat)+replay; totals[1]+=reserved
        yield {"trial":trial,"sequence":sequence,"lane":lane,"rep":rep,"seed":int(row["seed"]),
               "group":group,"cell_id":cell["cell_id"],"mode":mode,"transport":cell["transport"],
               "direction":cell["direction"],
               "concurrency":c,"roles":["generator","sink-a","sink-b","collector"]+
                   ([] if mode=="direct" else ["proxy"]),
               "reserved_requests":len(flat)+replay,"reserved_traffic_bytes":reserved,
               "batches":batches,"explicit_proxy_replay":replay,"execution_permitted":False}
    require(totals==[7632,232926801408], "accepted aggregate mismatch")

def qualification(root):
    read_accepted(root,"qualification-controls.csv")
    q=json.loads((root/"harness/qualification-batches.json").read_text())
    require(q["status"]=="CANDIDATE_PLAN_NOT_EXECUTABLE" and q["accepted_control_blob"]==PINS["qualification-controls.csv"],
            "qualification plan source mismatch")
    require(len(q["batches"])==18 and sum(x["requests"] for x in q["batches"])==116 and
            sum(x["reserved_bytes"] for x in q["batches"])==11345428480,"qualification accounting mismatch")
    require(all(x["concurrency"]<=4 for x in q["batches"]), "qualification concurrency")
    return q
