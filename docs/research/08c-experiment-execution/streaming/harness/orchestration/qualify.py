"""No-fault qualification controller, executed only in the capped collector.

No science scheduler, no Docker socket, no production network calls.
Host owns scoped lifecycle and practical per-trial stall watchdogs.
"""
import csv
import json
import os
from pathlib import Path
import subprocess
import time

from .collector import Collector, require
from . import prepared as p
from ..evidence.observation import transport_attempt_counts

def seconds_between(first,last):
    require(first["boot"]==last["boot"] and first["frequency"]==last["frequency"],
            "incomparable within-role time")
    return (last["ticks"]-first["ticks"])/first["frequency"]

def exactly_one(events,name):
    require(len(events)==1,"expected exactly one "+name)
    return events[0]

class QualificationCollector(Collector):
    def __init__(self,*args,evidence,**kwargs):
        super().__init__(*args,**kwargs)
        self.evidence=evidence;self.last_sample=-1
        self.samples=(evidence/"collector-metrics.csv").open("x",encoding="utf-8",newline="")
        self.writer=csv.writer(self.samples)
        self.writer.writerow(["utc_epoch_ns","ticks_ns","memory_current","memory_peak","oom","oom_kill",
                              "swap_current","cpu_usage_usec","cpu_throttled_usec","pids_current","rss_bytes"])
    def check(self):
        super().check()
        now=time.monotonic()
        if now-self.last_sample>=1:
            p.cgroup_verify("collector")
            c=Path("/sys/fs/cgroup")
            mem=dict(x.split() for x in (c/"memory.events").read_text().splitlines())
            cpu=dict(x.split() for x in (c/"cpu.stat").read_text().splitlines())
            status=Path("/proc/self/status").read_text().splitlines()
            rss=next(int(x.split()[1])*1024 for x in status if x.startswith("VmRSS:"))
            self.writer.writerow([time.time_ns(),time.monotonic_ns(),int((c/"memory.current").read_text()),
                int((c/"memory.peak").read_text()),mem["oom"],mem["oom_kill"],
                int((c/"memory.swap.current").read_text()),cpu["usage_usec"],cpu["throttled_usec"],
                int((c/"pids.current").read_text()),rss])
            self.samples.flush();self.last_sample=now
    def calibrate(self):
        result={}
        for role in self.readers:
            before=time.monotonic_ns()
            self.role_signal(role,"clock")
            e=self.wait(lambda: next(iter(self.matching("clock-echo",role=role)),None),10)
            after=time.monotonic_ns()
            ns=e["ticks"]*10**9//e["frequency"]
            result[role]={"boot":e["boot"],"frequency":e["frequency"],"offset_low_ns":before-ns,
                          "offset_high_ns":after-ns,"uncertainty_ns":after-before}
        return result
    def verify_attempt(self,a,observed,oracle):
        expect=a["qualification_expected"];corr=a["correlation"]
        sink=self.matching("sink-attempt",correlation=corr)
        commits=self.matching("commit",correlation=corr)
        sends=self.matching("outbound-handler-send",correlation=corr)
        require(len(sends)==expect["forwards"] and len(sink)==(expect["commits"] if self.trial["mode"]=="direct"
                else expect["forwards"]) and len(commits)==expect["commits"],"qualification attempt/commit count")
        require(not self.matching("resolver-sentinel-hit"),"resolver accessed sentinel")
        require(not self.matching("negative-resend-start") and not self.matching("generator-repeat"),
                "unexpected resend in qualification")
        # Count transport header attempts separately from logical invocations.
        transport=transport_attempt_counts(self.events,corr)
        require(transport["generator"]==(0 if expect["tls_failure"] else 1)
                and transport["proxy"]==expect["forwards"],"qualification transport-attempt count")
        if expect["tls_failure"]:
            require(observed["Correlation"]==corr and observed["Connected"] is True
                    and observed["Rejected"] is True and observed["Probe"]==a["tls_probe"]
                    and observed["PolicyErrors"],"TLS negative not confirmed")
            return {"correlation":corr,"status":"PASS","kind":"negative-tls","observed":observed}
        require(observed["Correlation"]==corr and observed["Status"]==expect["status"]
                and observed["Error"] is None,"qualification status/error mismatch")
        protocol="2.0" if self.trial["transport"].startswith("h2") else "1.1"
        require(observed["Protocol"]==protocol,"client protocol mismatch")
        if expect["commits"]:
            require(oracle is not None and observed["Response"]==oracle["response"],"response hash/count mismatch")
            for role in ["generator"]+([] if self.trial["mode"]=="direct" else ["proxy"]):
                body=exactly_one(self.matching("http-request-content-stop",role=role,correlation=corr),
                                 "transport body completion")
                require(body["bytes"]==oracle["request"]["Bytes"],"transport body-byte count")
            target="sink-"+expect["target"].lower()
            commit=exactly_one(commits,"commit")
            require(sink[0]["role"]==commit["role"]==target and commit["bytes"]==oracle["request"]["Bytes"]
                    and commit["detail"]==oracle["request"]["Sha256"],"target or request fidelity mismatch")
            sp=exactly_one(self.matching("sink-protocol",correlation=corr),"sink protocol")
            require(sp["detail"]==("HTTP/2" if protocol=="2.0" else "HTTP/1.1"),"sink protocol mismatch")
            if self.trial["mode"]!="direct":
                auth=exactly_one(self.matching("final-authorized",correlation=corr),"configured endpoint authorization")
                require(auth["detail"]=="route-"+expect["target"],"wrong actual endpoint")
        else:
            require(not self.matching("final-authorized",correlation=corr),"unauthorized dispatch")
            if a["role"]=="anonymous":
                require(not self.matching("inbound-first-read-call",correlation=corr),"coarse guard read body")
        return {"correlation":corr,"status":"PASS","kind":"positive" if expect["commits"] else "negative-http",
                "observed":observed}
    def run_trial(self):
        self.ready(90)
        calibration=self.calibrate()
        self.role_signal("generator","start")
        oracle_file=self.dirs["generator"]/"oracles.json"
        oracles={x["correlation"]:x for x in p.read(oracle_file)}
        require(set(oracles)==set(self.attempts),"oracle coverage")
        results=[]
        for index,batch in enumerate(self.trial["batches"],1):
            self.role_signal("generator","batch","batch-"+str(index))
            def ended():
                require(not self.matching("gate-arrival"),"fault gate in qualification")
                return len(self.matching("batch-end",role="generator"))==index
            self.wait(ended,min(150,self.deadline-time.monotonic()))
            observed=self.batch_result(index)
            require(observed is not None,"missing batch result")
            if isinstance(observed,dict):observed=[observed]
            require(len(observed)==len(batch),"batch result count")
            by={x["Correlation"]:x for x in observed}
            require(set(by)=={a["correlation"] for a in batch},"batch correlation mismatch")
            for a in batch:
                corr=a["correlation"]
                if a["qualification_expected"]["commits"]:
                    self.wait(lambda:len(self.matching("sink-terminal",correlation=corr))==1,5)
                results.append(self.verify_attempt(a,by[corr],oracles[corr]))
        complete=self.wait(lambda:next(iter(self.matching("role-complete",role="generator")),None),5)
        require(complete["bytes"]==self.trial["concurrency"],"actual generator concurrency differs")
        for role in self.readers:
            if role!="generator":self.role_signal(role,"stop")
        for role in self.readers:
            if role!="generator":self.wait(lambda:len(self.matching("role-stopped",role=role))==1,10)
        self.wait(lambda:all(r.complete() for r in self.readers.values()),5)
        require(not self.matching("http-unbound-event"),"unbound transport telemetry")
        require(all(len(self.matching("no-spool-observed",role=role))==1 for role in self.readers),
                "missing writable-filesystem observation")
        durations=[]
        for a in self.attempts.values():
            corr=a["correlation"];control=self.trial["cell_id"]
            if a.get("tls_probe"):continue
            offered=exactly_one(self.matching("generator-offered",correlation=corr),"offered")
            terminal=exactly_one(self.matching("generator-terminal",correlation=corr),"terminal")
            duration=seconds_between(offered,terminal)
            require(duration>0,"invalid observed duration")
            durations.append({"correlation":corr,"elapsed_seconds":duration,"request_bytes":a["request_bytes"],
                              "response_bytes":a["response_bytes"]})
            if control=="long-progress":
                progress=self.matching("generator-download-progress",correlation=corr)
                require(len(progress)>=2 and progress[-1]["bytes"]==a["response_bytes"] and
                        seconds_between(progress[0],progress[-1])>=90,"long continuous progress duration")
                require(all(b["bytes"]>a["bytes"] and seconds_between(a,b)<=3
                            for a,b in zip(progress,progress[1:])),"continuous progress gap")
            if control=="warmup":
                end=exactly_one(self.matching("generator-last-write",correlation=corr),"warmup last write")
                require(seconds_between(offered,end)>=15,"warmup duration")
        self.poll()
        sample_summary={}
        for role,directory in self.dirs.items():
            with (directory/"metrics.csv").open(encoding="utf-8",newline="") as stream:
                rows=list(csv.DictReader(stream))
            require(rows and all(int(row["oom"])==0 and int(row["oom_kill"])==0
                    and int(row["swap_current"])==0 and 0<=int(row["active_streams"])<=4
                    for row in rows),"missing or unsafe role metrics")
            gaps=[(int(b["ticks"])-int(a["ticks"]))/int(a["frequency"])
                  for a,b in zip(rows,rows[1:])]
            sample_summary[role]={"samples":len(rows),"max_sample_gap_seconds":max(gaps,default=None),
                                  "rss_peak_bytes":max(int(x["rss_bytes"]) for x in rows)}
        self.samples.close()
        report={"status":"PASS","scope":"QUALIFICATION_ONLY","trial":self.trial["trial"],
                "control":self.trial["cell_id"],"lane":self.trial["lane"],
                "attempts":results,"calibration":calibration,"durations":durations,
                "sample_summary":sample_summary,"observed_concurrency":complete["bytes"],"reserved_requests":self.trial["reserved_requests"],
                "reserved_traffic_bytes":self.trial["reserved_traffic_bytes"],
                "elapsed_seconds":time.monotonic()-self.phase_started,
                "role_boots":{role:r.boot for role,r in self.readers.items()}}
        p.write_once(self.evidence/"trial-result.json",report)
        print("QUALIFICATION_TRIAL_PASS "+self.trial["trial"],flush=True)

def run():
    run_id,authority,envelope,marker,binding=p.runtime_context()
    trial=p.load_trial()
    seconds=int(os.environ["LAB_SECONDS"])
    require(1<=seconds<=7200,"individual qualification trial watchdog")
    deadline=time.monotonic()+seconds
    p.cgroup_verify("collector")
    isolation=p.isolation(negative=True)
    control=p.CONTROL/trial["trial"];control.mkdir(exist_ok=False)
    evidence=p.EVIDENCE/trial["trial"];evidence.mkdir(exist_ok=False)
    p.write_once(evidence/"isolation.json",isolation)
    p.write_once(control/"trial.json",trial)
    dotnet,dll,identity=p.runtime_identity(run_id,trial["lane"],binding)
    for role in trial["roles"]:
        launch={"run":run_id,"reservation":authority.reservation,"role":role,
                "trial_sha256":p.file_sha(control/"trial.json"),"marker_sha256":marker,
                "identity":identity,"deadline_seconds":seconds,"limits":p.role_limit(role),
                "journal_limit":4*1024**2}
        p.write_once(control/(role+".launch.json"),launch)
    env=dict(os.environ,LAB_ROLE="collector",DOTNET_ROOT=str(dotnet.parent),
             DOTNET_ROLL_FORWARD="Disable",DOTNET_CLI_HOME="/tmp")
    subprocess.run([str(dotnet),str(dll),"qualification-tls"],env=env,check=True,
                   timeout=max(1,deadline-time.monotonic()))
    p.write_once(control/"staged.json",{"trial":trial["trial"],"marker_sha256":marker})
    print("QUALIFICATION_STAGED "+trial["trial"],flush=True)
    dirs={r:Path("/observed")/r/trial["trial"] for r in trial["roles"] if r!="collector"}
    collector=QualificationCollector(run_id,trial,control,dirs,deadline,evidence=evidence)
    try:collector.run_trial()
    except BaseException as e:
        if not (evidence/"trial-result.json").exists():
            p.write_once(evidence/"trial-result.json",{"status":"INCONCLUSIVE","scope":"QUALIFICATION_ONLY",
                "trial":trial["trial"],"control":trial["cell_id"],"lane":trial["lane"],
                "error_type":type(e).__name__,"reason":str(e)[:512]})
        raise
    finally:collector.samples.close()
