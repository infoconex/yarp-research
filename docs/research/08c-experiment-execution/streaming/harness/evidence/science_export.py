"""Offline science reduction and bounded evidence sealing. Never launches traffic."""
import csv
import json
from collections import Counter,defaultdict
from statistics import median
from contextlib import ExitStack
from pathlib import Path
from ..orchestration import prepared as p, science_authority as sa
from ..orchestration.plans import expand
from ..orchestration.authority import file_sha
from ..orchestration.collector import JournalReader
from .seal import seal, safe_name, RAW_LIMIT, ZIP_LIMIT
from .measurements import paired_streaming
from .science_evidence import reduce

def compact(x):
    return json.dumps(x,separators=(",",":"),ensure_ascii=True,allow_nan=False)

class Budget:
    def __init__(self,root,limit):
        self.root=root;self.limit=limit;self.used=0;self.names=set()
    def charge(self,n):
        p.require(self.used+n<=self.limit,"aggregate raw evidence ceiling")
        self.used+=n
    def target(self,name):
        p.require(safe_name(name) and name not in self.names,"invalid/duplicate evidence name")
        self.names.add(name)
        path=self.root/name;path.parent.mkdir(parents=True,exist_ok=True)
        return path
    def copy(self,source,name):
        p.require(source.is_file() and not source.is_symlink(),"invalid evidence source")
        dest=self.target(name)
        with source.open("rb") as inp,dest.open("xb") as out:
            while True:
                chunk=inp.read(65536)
                if not chunk:break
                self.charge(len(chunk));out.write(chunk)
    def writer(self,stack,name):
        stream=stack.enter_context(self.target(name).open("xb"))
        budget=self
        class Writer:
            def write(self,s):
                b=s.encode("utf-8");budget.charge(len(b));stream.write(b)
                return len(s)
        return Writer()

def receipt(trial,host,marker):
    name=trial["trial"]
    path=Path("/observed/collector")/name/"trial-result.json"
    hp=host/(name+"-host-closed.json")
    cp=host/(name+"-collector-closed.json")
    if not path.exists() or not hp.exists() or not cp.exists() or not marker:return None
    r=p.read(path);h=p.read(hp);c=p.read(cp)
    for doc in (r,h,c):
        p.require(doc["trial"]==name and doc["sequence"]==trial["sequence"],"trial receipt mismatch")
    sha=file_sha(path)
    p.require(h["marker_sha256"]==c["marker_sha256"]==marker and
              h["report_sha256"]==c["report_sha256"]==sha and
              h["all_owned_roles_exited"] is True and h["continue_permitted"] is True and
              c["status"]==r["status"] and c["continue_permitted"] is True and
              r["journal_seals_verified"] is True and r["controls_valid"] is True,
              "closed trial evidence mismatch")
    for role in trial["roles"]:
        ex=p.read(host/(name+"-"+role+".exit.json"))
        ins=p.read(host/(name+"-started-"+role+".inspect.json"))
        p.require(ex["running"] is False and ex["oomKilled"] is False and ex["exitCode"]==0
                  and ins["role"]==role and ins["readonly"] is True,"role exit/profile mismatch")
        if role!="collector":
            p.require(ins["ipc"]=="none" and all(not m["rw"] for m in ins["mounts"] if m["destination"] in ("/state","/control")),
                      "data-role writable mount mismatch")
    if r.get("retirement"):
        retirement=r["retirement"]
        p.require(retirement["verified"] is True,"retirement evidence incomplete")
        old=p.read(host/(name+"-retired-proxy.exit.json"))
        new=p.read(host/(name+"-g2-started-proxy.inspect.json"))
        p.require(old["exitCode"]==0 and not old["oomKilled"] and old["id"]!=new["id"],"old/new proxy evidence mismatch")
    return r

def key(t):return (t["cell_id"],t["lane"],t["rep"],t["mode"])

def folders(t):
    for role in t["roles"]:
        folder=Path("/observed")/role/t["trial"]
        if folder.exists():yield role,folder
        if role=="proxy":
            second=folder.with_name(folder.name+"-g2")
            if second.exists():yield role,second

def journal_rows(t):
    rows=[];seen=set()
    for role,folder in folders(t):
        path=folder/"events.jsonl"
        if not path.exists():continue
        reader=JournalReader(role,path)
        while True:
            batch=reader.poll()
            rows.extend(batch)
            p.require(len(rows)<=100000,"trial journal reduction bound")
            if not batch:break
        p.require(reader.complete(),"unsealed closed journal")
        seen.add(role)
    p.require(seen==set(t["roles"])-{"collector"},"missing role journal")
    return rows

def run():
    print('SCIENCE_EXPORT_START',flush=True)
    run,auth,envelope,approval=sa.context()
    host=Path("/host")
    final=p.read(host/"host-final.json")
    p.require(final["run"]==run and final["reservation"]==auth.reservation,"host identity mismatch")
    base=p.EVIDENCE/"export";base.mkdir(exist_ok=False)
    root=base/"raw";root.mkdir()
    raw=RAW_LIMIT-approval["qualification_raw_bytes"]
    zipped=ZIP_LIMIT-approval["qualification_zip_bytes"]
    p.require(raw>0 and zipped>0,"no remaining evidence budget")
    budget=Budget(root,raw)
    marker_path=p.CONTROL/"science-admitted.json"
    marker=file_sha(marker_path) if marker_path.exists() else None
    budget.copy(p.CONTROL/"science-authority.json","science-authority.json")
    budget.copy(p.CONTROL/"science-go-no-go.json","science-go-no-go.json")
    budget.copy(p.CONTROL/"reservation.md","reservation.md")
    trials=list(expand(p.ROOT))
    p.require(len(trials)==2028 and sum(t["reserved_requests"] for t in trials)==7632,"science schedule mismatch")
    catalog={(x["cell_id"],x["mode"]):x for x in p.read(p.ROOT/"harness/fixtures/s02-expectations.json")["cases"]}
    windows={};statuses={};errors={}
    # Only small scalar summaries are retained across trials; raw event arrays
    # and full per-request reports are read one trial at a time.
    for index,t in enumerate(trials):
        if index%50==0:print('SCIENCE_EXPORT_RECEIPTS',index,flush=True)
        try:
            r=receipt(t,host,marker)
            if r:
                statuses[key(t)]=r["status"]
                if r["window"] is not None and r["status"] in ("PASS","PENDING_PAIR"):
                    windows[key(t)]=r["window"]
        except (RuntimeError,ValueError,KeyError,OSError) as e:
            errors[t["trial"]]=type(e).__name__
    for f in sorted(host.iterdir()):
        p.require(f.is_file() and not f.is_symlink(),"unexpected host evidence")
        budget.copy(f,"host/"+f.name)
    if marker:budget.copy(marker_path,"science-admitted.json")
    counts=Counter();by_case=defaultdict(list)
    with ExitStack() as stack:
        def table(name,fields):
            w=csv.writer(budget.writer(stack,name));w.writerow(fields);return w
        cases=table("cases.csv",["trial","group","cell_id","lane","rep","mode","status","reason","reserved_requests","reserved_traffic_bytes"])
        assertions=table("assertions.csv",["trial","correlation","predicate","expected","observed","result"])
        requests=table("requests.csv",["trial","correlation","phase","status","kind","expected","observed"])
        ledger=table("ledger.csv",["trial","role","boot","sequence","phase","correlation","attempt","bytes","detail"])
        metrics=table("metrics.csv",["trial","role","generation","sample_json"])
        events=budget.writer(stack,"events.jsonl")
        for index,t in enumerate(trials):
            if index%50==0:print('SCIENCE_EXPORT_PROGRESS',index,flush=True)
            name=t["trial"];r=None;rows=[];reason=errors.get(name,"")
            try:
                if not reason:
                    r=receipt(t,host,marker)
                    if r:rows=journal_rows(t)
            except (RuntimeError,ValueError,KeyError,OSError) as e:
                reason=type(e).__name__;r=None
            # Preserve original evidence even for a partially started trial.
            observed=0
            for role,folder in folders(t):
                for f in sorted(folder.iterdir()):
                    p.require(f.is_file() and not f.is_symlink(),"unexpected role evidence")
                    p.require(f.name in ("events.jsonl","metrics.csv","collector-metrics.csv","trial-result.json","oracles.json","isolation.json")
                              or (f.name.startswith("batch-") and f.suffix==".json"),"unregistered role evidence")
                    budget.copy(f,"roles/"+role+"/"+folder.name+"/"+f.name);observed+=1
                    if f.name=="events.jsonl":
                        with f.open(encoding="utf-8") as inp:
                            for line in inp:
                                p.require(len(line)<=8192,"event line bound")
                                try:e=json.loads(line)
                                except ValueError:continue # original incomplete line retained above
                                events.write(compact({"trial":name,**e})+"\n")
                                if e.get("phase") in ("commit","duplicate-commit-attempt"):
                                    ledger.writerow([name,e["role"],e["boot"],e["seq"],e["phase"],e["correlation"],e["attempt"],e["bytes"],e["detail"]])
                    if f.name in ("metrics.csv","collector-metrics.csv"):
                        with f.open(encoding="utf-8",newline="") as inp:
                            for row in csv.DictReader(inp):metrics.writerow([name,role,folder.name,compact(row)])
            result_status=[]
            by={x["correlation"]:x for x in r["attempts"]} if r else {}
            valid=True
            if t["group"] in ("S01","S04") and t["mode"]!="direct":
                valid=statuses.get((t["cell_id"],t["lane"],t["rep"],"direct"))=="PASS"
            for batch in t["batches"]:
                for a in batch:
                    corr=a["correlation"];prior=by.get(corr)
                    if not prior:
                        status="INCONCLUSIVE" if observed or reason else "NOT RUN"
                        requests.writerow([name,corr,a["phase"],status,"","",""]);result_status.append(status);continue
                    extra=prior["extra"]
                    if t["group"]=="S04" and a["phase"]=="main":
                        extra=paired_streaming(t,r["window"] or {},windows)
                    reduced=reduce(t,a,prior["oracle"],prior["client"],rows,r["calibration"],catalog,
                                   complete=True,controls_valid=valid,extra=extra)
                    verdict=reduced.get("verdict",{});status=verdict.get("status","INCONCLUSIVE")
                    result_status.append(status)
                    requests.writerow([name,corr,a["phase"],status,verdict.get("characterization") or ("NEGATIVE_CONTROL" if verdict.get("negative_control") else "ASSERTION"),compact(reduced.get("expected")),compact(reduced.get("observed"))])
                    for v in verdict.get("assertions",[]):
                        assertions.writerow([name,corr,v["predicate"],compact(v["expected"]),compact(v["observed"]),v["result"]])
            status=("INCONCLUSIVE" if "INCONCLUSIVE" in result_status else "FAIL" if "FAIL" in result_status else
                    "PASS" if result_status and all(x=="PASS" for x in result_status) else "NOT RUN")
            if not valid:reason="paired direct control absent or failed"
            counts[status]+=1
            w=windows.get(key(t),{})
            by_case[(t["group"],t["cell_id"],t["lane"],t["mode"])].append((t["rep"],status,w.get("goodput_mib_s"),w.get("rss_increment_bytes")))
            cases.writerow([name,t["group"],t["cell_id"],t["lane"],t["rep"],t["mode"],status,reason,t["reserved_requests"],t["reserved_traffic_bytes"]])
        summary=table("case-summary.csv",["group","cell_id","lane","mode","repetitions","rep_statuses","median_goodput_mib_s","max_incremental_rss_bytes","status"])
        for k,reps in sorted(by_case.items()):
            p.require(sorted(x[0] for x in reps)==[1,2,3],"case replication mismatch")
            states=[x[1] for x in sorted(reps)]
            good=[x[2] for x in reps if x[2] is not None and x[1]=="PASS"]
            rss=[x[3] for x in reps if x[3] is not None and x[1]=="PASS"]
            status="PASS" if states==["PASS"]*3 else "INCONCLUSIVE" if "INCONCLUSIVE" in states or "NOT RUN" in states else "FAIL"
            summary.writerow([*k,3,compact(states),median(good) if len(good)==3 else "",
                              max(rss) if len(rss)==3 else "",status])
        manifest=budget.writer(stack,"manifest.json")
        manifest.write(compact({"schema":1,"run":run,"scope":"SCIENCE","reservation":auth.reservation,
             "implementation_revision":auth.implementation_revision,"qualification_revision":auth.qualification_revision,
             "owner_approval_revision":auth.owner_approval_revision,"image_id":envelope["image_id"],
             "qualified_marker_sha256":approval["prepared_marker_sha256"],"qualification_zip_sha256":approval["qualification_zip_sha256"],
             "status":"REVIEW_REQUIRED" if final["status"]=="COMPLETED" and not counts["INCONCLUSIVE"] and not counts["NOT RUN"] else "INCONCLUSIVE",
             "trial_counts":dict(counts),"host":final,"note":"Archive integrity is not owner acceptance; native characterization and negative controls are not candidate passes."})+"\n")
    result=seal(root,base/(run+".zip"),budget.names,raw_limit=raw,zip_limit=zipped)
    p.write_once(base/"archive.json",result)
    print("EVIDENCE_SEALED "+result["zip_sha256"],flush=True)
