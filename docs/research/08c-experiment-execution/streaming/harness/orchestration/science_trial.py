"""Scientific per-trial controller. Separate admission is mandatory.

Only frozen S01-S06 descriptors, no arbitrary workloads. No Docker socket.
Host performs actual container retirement and verifies every role exit.
"""
import csv
import os
from pathlib import Path
import subprocess
import time
from . import prepared as p
from . import science_authority as sa
from .collector import JournalReader,require,write_signal
from .qualify import QualificationCollector
from ..evidence.observation import events,single,interval,before,transport_attempt_counts
from ..evidence.science_evidence import reduce,expectation
from ..evidence.measurements import (sample_rows,point,streaming_window,cancellation_facts,raw_attribution)

MIB=1024**2
PAIR_PREDICATES={"paired native goodput ratio","same-C 10 to 150 MiB RSS growth"}

def total_size(dirs):
    count=0
    for directory in dirs:
        for f in directory.rglob("*"):
            require(not f.is_symlink(),"evidence symlink")
            if f.is_file():count+=f.stat().st_size
    return count

class ScientificCollector(QualificationCollector):
    def __init__(self,*args,approval,marker,binding,evidence,**kwargs):
        super().__init__(*args,evidence=evidence,**kwargs)
        self.approval=approval;self.marker=marker;self.binding=binding
        self.catalog={(x["cell_id"],x["mode"]):x for x in
            p.read(p.ROOT/"harness/fixtures/s02-expectations.json")["cases"]}
        self.retirement=None;self.retired_dirs=[];self.calibration={}
        self.oracles={};self.results={};self.controls_valid=True
        # All retained qualification evidence and a fixed host/export allowance
        # are charged before opening a new scientific trial.
        self.raw_limit=2*1024**3-approval["qualification_raw_bytes"]-160*MIB
        require(self.raw_limit>0,"no remaining raw evidence allocation")
        self.prior_bytes=0
        if self.trial["sequence"]>1:
            index=p.read(p.CONTROL/"science-plan-index.json")
            prev=next(n for n in index["trials"] if n.split("-")[0]=="t"+str(self.trial["sequence"]-1))
            receipt=p.read(p.CONTROL/prev/"host-trial-closed.json",65536)
            self.prior_bytes=int(receipt["cumulative_role_raw_bytes"])
        require(0<=self.prior_bytes<self.raw_limit,"retained evidence cap")
        self.last_size_check=-1
        self.safety_cursor=0
        self.safety_counts={}
    def check(self):
        super().check()
        now=time.monotonic()
        if now-self.last_size_check>=1:
            current=total_size([self.evidence,*self.dirs.values(),*self.retired_dirs])
            require(self.prior_bytes+current<=self.raw_limit,"aggregate retained raw evidence cap")
            self.last_size_check=now
    def safety(self):
        # Live positive violations can be detected before journals seal. Never
        # use absence as a pass until independent complete journal evidence.
        require(not self.matching("resolver-sentinel-hit"),"resolver sentinel reached")
        require(not self.matching("generator-repeat") and not self.matching("negative-replay-reserialization"),
                "unexpected client body reserialization")
        require(not self.matching("http-unbound-event"),"unbound transport evidence")
        require(not self.matching("gate-watchdog"),"fault gate watchdog is not candidate cancellation")
        for e in self.events[self.safety_cursor:]:
            corr=e["correlation"]
            if not corr:continue
            require(corr in self.attempts,"unregistered correlation")
            a=self.attempts[corr]
            oracle=self.oracles.get(corr)
            if not oracle:continue
            expect=expectation(self.trial,a,oracle,self.catalog)
            k=(corr,e["phase"],e["role"])
            self.safety_counts[k]=self.safety_counts.get(k,0)+1
            if e["phase"]=="sink-attempt":
                require(e["role"]=="sink-"+a["role"].lower(),"unauthorized sink")
                require(expect.get("target") is not None and e["role"]=="sink-"+expect["target"].lower(),
                        "wrong or forbidden sink target")
                allowed=2 if a.get("explicit_proxy_replay") else 1
                require(sum(self.safety_counts.get((corr,"sink-attempt",r),0) for r in ("sink-a","sink-b"))<=allowed,"unexpected sink attempt")
            if e["phase"]=="commit":
                require(e["bytes"]==oracle["request"]["Bytes"] and
                        e["detail"]==oracle["request"]["Sha256"],"incomplete or corrupt commit")
                require(sum(self.safety_counts.get((corr,"commit",r),0) for r in ("sink-a","sink-b"))==1,"duplicate successful commit")
                require(expect.get("commits")!=0,"unexpected commit")
            if e["phase"]=="negative-resend-start":
                require(a.get("explicit_proxy_replay") is True and e["attempt"]==corr+".2" and
                        self.safety_counts[k]==1,"unplanned explicit replay")
            if e["phase"]=="http-request-headers-start":
                allowed=2 if e["role"]=="proxy" and a.get("explicit_proxy_replay") else 1
                require(self.safety_counts[k]<=allowed,
                        "unexpected transport send attempt")
        self.safety_cursor=len(self.events)
    def wait_baseline(self):
        if self.trial["mode"]=="direct":return
        warm=[e for e in self.events if e["phase"]=="generator-terminal" and
              self.attempts.get(e["correlation"],{}).get("phase")=="warmup"]
        require(len(warm)==self.trial["concurrency"],"warmup terminal coverage")
        last=max(warm,key=lambda x:x["ticks"])
        path=self.dirs["proxy"]/"metrics.csv";boot=self.readers["proxy"].boot
        def ready():
            if not path.is_file():return False
            data=path.read_bytes()
            if not data.endswith(b"\n"):return False
            with path.open(encoding="utf-8",newline="") as stream:
                rows=list(csv.DictReader(stream))
            if not rows:return False
            row={k:int(v) for k,v in rows[-1].items() if k!="utc"}
            return row["active_streams"]==0 and before(last,point(row,boot,"proxy"),self.calibration) is True
        self.wait(ready,5)
    def retire_proxy(self,gate):
        require(self.retirement is None and self.trial["group"]=="S05","unexpected repeated retirement")
        old=self.readers["proxy"];old_dir=self.dirs["proxy"];boot=old.boot
        require(boot is not None,"old proxy boot absent")
        launch=p.read(self.control/"proxy.launch.json",65536)
        launch["deadline_seconds"]=max(1,int(self.deadline-time.monotonic()))
        p.write_once(self.control/"proxy-g2.launch.json",launch)
        self.role_signal("proxy","stop")
        p.write_once(self.control/"retire-request.json",{"trial":self.trial["trial"],
            "old_boot":boot,"correlation":gate["correlation"],"phase":gate["detail"]})
        print("SCIENCE_RETIRE_REQUEST "+self.trial["trial"]+" "+boot,flush=True)
        self.wait(lambda:old.complete(),8)
        receipt_path=self.control/"retirement.json"
        self.wait(lambda:receipt_path.is_file(),30)
        receipt=p.read(receipt_path,65536)
        require(receipt["trial"]==self.trial["trial"] and receipt["old_boot"]==boot and
                receipt["old_id"]!=receipt["new_id"] and receipt["old_exit_code"]==0 and
                receipt["old_oom"] is False and receipt["old_removed"] is True and
                receipt["new_running"] is True,"actual host retirement not verified")
        self.retired_dirs.append(old_dir)
        self.dirs["proxy"]=old_dir.with_name(old_dir.name+"-g2")
        self.readers["proxy"]=JournalReader("proxy",self.dirs["proxy"]/"events.jsonl")
        def new_ready():
            b=self.readers["proxy"].boot
            if not b:return None
            require(b!=boot,"old proxy boot reused")
            ready=[e for e in self.matching("role-ready",role="proxy") if e["boot"]==b]
            identity=[e for e in self.matching("loaded-identity",role="proxy") if e["boot"]==b]
            if len(ready)==len(identity)==1 and ready[0]["detail"]==self.trial["trial"]:return b
        new_boot=self.wait(new_ready,30)
        lo=time.monotonic_ns();self.role_signal("proxy","clock")
        echo=self.wait(lambda:next((e for e in self.matching("clock-echo",role="proxy")
                                     if e["boot"]==new_boot),None),10)
        hi=time.monotonic_ns();n=echo["ticks"]*10**9//echo["frequency"]
        cal={"boot":new_boot,"frequency":echo["frequency"],"offset_low_ns":lo-n,
             "offset_high_ns":hi-n,"uncertainty_ns":hi-lo}
        self.calibration["proxy"]=cal;self.calibration[new_boot]=cal
        self.retirement={**receipt,"new_boot":new_boot,"verified":True}
    def batch(self,index,batch):
        self.role_signal("generator","batch","batch-"+str(index))
        def done():
            self.safety()
            self.process_gates(retire_proxy=self.retire_proxy)
            return len(self.matching("batch-end",role="generator"))==index
        self.wait(done,self.deadline-time.monotonic())
        result=self.batch_result(index)
        if isinstance(result,dict):result=[result]
        require(isinstance(result,list) and len(result)==len(batch),"batch result coverage")
        by={a["Correlation"]:a for a in result}
        require(set(by)=={a["correlation"] for a in batch},"batch correlation coverage")
        # Wait for terminal evidence on every actually received sink attempt.
        def settled():
            self.safety()
            for a in batch:
                corr=a["correlation"]
                if len(self.matching("sink-terminal",correlation=corr))!=len(self.matching("sink-attempt",correlation=corr)):
                    return False
            return True
        self.wait(settled,5)
        self.results.update(by)
        if batch[0]["phase"]!="main":
            self.positive(batch,result,self.oracles)
            for a in batch:
                counts=transport_attempt_counts(self.events,a["correlation"])
                require(counts=={"generator":1,"proxy":0 if self.trial["mode"]=="direct" else 1},
                        "positive control transport count")
            if batch[0]["phase"]=="warmup":self.wait_baseline()
    def assess_all(self):
        proxy_samples=None
        if "proxy" in self.dirs:proxy_samples=sample_rows(self.dirs["proxy"]/"metrics.csv")
        window=streaming_window(self.trial,self.events,self.calibration,proxy_samples,
             self.readers["proxy"].boot if "proxy" in self.readers else None) if self.trial["group"]=="S04" else None
        summaries=[];hard_missing=False;failed=False;pending=False
        for a in self.attempts.values():
            corr=a["correlation"];client=self.results[corr];oracle=self.oracles[corr]
            extra={}
            if a["phase"]=="main":
                if a.get("kind")=="malformed-framing":extra=raw_attribution(self.events,corr,client,self.calibration)
                elif self.trial["group"]=="S04":extra=window or {}
                elif self.trial["group"]=="S05":extra=cancellation_facts(self.trial,a,client,self.events,self.calibration,self.retirement)
            reduced=reduce(self.trial,a,oracle,client,self.events,self.calibration,self.catalog,
                           complete=True,controls_valid=self.controls_valid,extra=extra)
            v=reduced.get("verdict",{})
            assertions=v.get("assertions",[])
            missing=[x["predicate"] for x in assertions if x["result"]=="MISSING"]
            hard_missing|=any(x not in PAIR_PREDICATES for x in missing) or not assertions
            pending|=any(x in PAIR_PREDICATES for x in missing)
            failed|=any(x["result"]=="FAIL" for x in assertions)
            if a["phase"]!="main" and v.get("status")!="PASS":hard_missing=True
            summaries.append({"correlation":corr,"phase":a["phase"],"client":client,"oracle":oracle,
                              "extra":extra,**reduced})
        status="INCONCLUSIVE" if hard_missing else "FAIL" if failed else "PENDING_PAIR" if pending else "PASS"
        return status,summaries,window
    def traffic(self):
        # Reserved full offered bounds are charged even when a send terminates
        # early. Inspect observed body counters separately; never assume a
        # missing count is zero or equate it to TLS packet overhead.
        observed=[]
        for corr,a in self.attempts.items():
            x=[e for e in self.events if e["correlation"]==corr]
            oracle=self.oracles[corr]
            req=oracle["request"]["Bytes"];resp=oracle["response"]["Bytes"]
            for e in x:
                if e["phase"] in ("http-request-content-stop","generator-upload-progress","sink-inbound-progress",
                                  "proxy-inbound-progress","inbound-eof","sink-read-eof","raw-offered"):
                    require(0<=e["bytes"]<=req,"request body counter outside offered bound")
                if e["phase"] in ("proxy-response-written","sink-response-progress","sink-last-response",
                                  "generator-download-progress","generator-terminal"):
                    require(0<=e["bytes"]<=resp,"response body counter outside offered bound")
                if e["phase"] in ("http-request-content-stop","proxy-response-written","sink-read-eof",
                                  "sink-last-response","generator-terminal","generator-error"):
                    observed.append({k:e[k] for k in ("role","phase","correlation","attempt","bytes","detail")})
        return {"charged_requests":self.trial["reserved_requests"],
                "charged_traffic_bytes":self.trial["reserved_traffic_bytes"],"observed":observed}
    def run_science_trial(self):
        self.ready(90)
        cal=self.calibrate()
        self.calibration={**cal,**{v["boot"]:v for v in cal.values()}}
        self.oracles={x["correlation"]:x for x in p.read(self.dirs["generator"]/"oracles.json")}
        require(set(self.oracles)==set(self.attempts),"oracle coverage")
        self.role_signal("generator","start")
        for index,batch in enumerate(self.trial["batches"],1):self.batch(index,batch)
        self.wait(lambda:self.readers["generator"].complete(),10)
        for role in self.readers:
            if role!="generator":self.role_signal(role,"stop")
        self.wait(lambda:all(r.complete() for r in self.readers.values()),10)
        self.safety()
        require(all(sample_rows(path/"metrics.csv") for path in [*self.dirs.values(),*self.retired_dirs]),"missing role metrics")
        status,summaries,window=self.assess_all()
        traffic=self.traffic()
        self.samples.close()
        report={"schema":1,"scope":"SCIENCE","trial":self.trial["trial"],"sequence":self.trial["sequence"],
                "lane":self.trial["lane"],"rep":self.trial["rep"],"group":self.trial["group"],
                "cell_id":self.trial["cell_id"],"mode":self.trial["mode"],"status":status,
                "controls_valid":self.controls_valid,"journal_seals_verified":True,
                "role_boots":{r:x.boot for r,x in self.readers.items()},"calibration":self.calibration,
                "retirement":self.retirement,"window":window,"traffic":traffic,"attempts":summaries,
                "elapsed_seconds":time.monotonic()-self.phase_started}
        p.write_once(self.evidence/"trial-result.json",report)
        raw=total_size([self.evidence,*self.dirs.values(),*self.retired_dirs])
        require(self.prior_bytes+raw<=self.raw_limit,"aggregate raw cap at trial seal")
        # Host independently inspects every actual exit before writing its own
        # closure receipt. A non-safety candidate FAIL is retained evidence.
        p.write_once(self.control/"collector-trial-closed.json",{"trial":self.trial["trial"],
            "sequence":self.trial["sequence"],"marker_sha256":self.marker,
            "report_sha256":p.file_sha(self.evidence/"trial-result.json"),
            "status":status,"continue_permitted":status in ("PASS","FAIL","PENDING_PAIR"),
            "cumulative_role_raw_bytes":self.prior_bytes+raw})
        print("SCIENCE_TRIAL_CLOSED "+self.trial["trial"]+" "+status,flush=True)
        require(status!="INCONCLUSIVE","missing or invalid scientific evidence")

def run():
    run_id,a,approval,binding,marker=sa.runtime();trial=sa.trial()
    p.cgroup_verify("collector");isolation=p.isolation()
    seconds=int(os.environ["LAB_SECONDS"]);require(1<=seconds<=7200,"individual scientific trial watchdog")
    deadline=time.monotonic()+seconds
    control=sa.reserve(trial,marker)
    evidence=p.EVIDENCE/trial["trial"];evidence.mkdir(exist_ok=False)
    p.write_once(evidence/"isolation.json",isolation)
    # Use the exact admitted descriptor bytes, not reserialized equivalents.
    source=p.CONTROL/"science-plan"/(trial["trial"]+".json")
    with (control/"trial.json").open("xb") as f:f.write(source.read_bytes())
    dotnet,dll,identity=p.runtime_identity(approval["qualification_run"],trial["lane"],binding)
    for role in trial["roles"]:
        launch={"run":run_id,"reservation":a.reservation,"role":role,
                "trial_sha256":p.file_sha(control/"trial.json"),"marker_sha256":marker,
                "identity":identity,"deadline_seconds":seconds,"limits":p.role_limit(role),
                "journal_limit":4*MIB}
        p.write_once(control/(role+".launch.json"),launch)
    env=dict(os.environ,LAB_ROLE="collector",DOTNET_ROOT=str(dotnet.parent),
             DOTNET_ROLL_FORWARD="Disable",DOTNET_CLI_HOME="/tmp")
    subprocess.run([str(dotnet),str(dll),"science-tls"],env=env,check=True,timeout=max(1,deadline-time.monotonic()))
    p.write_once(control/"staged.json",{"trial":trial["trial"],"marker_sha256":marker})
    print("SCIENCE_STAGED "+trial["trial"],flush=True)
    dirs={r:Path("/observed")/r/trial["trial"] for r in trial["roles"] if r!="collector"}
    collector=ScientificCollector(run_id,trial,control,dirs,deadline,evidence=evidence,
                                 approval=approval,marker=marker,binding=binding)
    try:collector.run_science_trial()
    except BaseException as e:
        if not (evidence/"trial-result.json").exists():
            p.write_once(evidence/"trial-result.json",{"status":"INCONCLUSIVE","scope":"SCIENCE",
                "trial":trial["trial"],"sequence":trial["sequence"],"error_type":type(e).__name__,"reason":str(e)[:512]})
        raise
    finally:collector.samples.close()
