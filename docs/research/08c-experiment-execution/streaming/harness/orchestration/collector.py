"""Bounded role-journal reader and candidate collector controls; no CLI.

All file paths are within the owned run's mounted control/evidence directories.
No Docker socket, host settings, arbitrary network or process operations.
The host lifecycle adapter and full observation reducer are not yet wired.
"""
import json
import os
from pathlib import Path
import re
import time

MAX_LINE=8192
MAX_RAW=2*1024**3
ROLES={"proxy","sink-a","sink-b","generator","collector"}

def require(ok,why):
    if not ok: raise RuntimeError(why)

def label(value):
    require(isinstance(value,str) and re.fullmatch(r"[A-Za-z0-9._-]{1,96}",value)
            and value not in (".",".."),"invalid control identity")
    return value

def write_signal(directory,name,value):
    require(directory.is_dir() and not directory.is_symlink(),"invalid control directory")
    require("/" not in name and "\\" not in name,"invalid control filename")
    dest=directory/name
    tmp=directory/(name+".partial")
    require(not dest.exists() and not dest.is_symlink(),"stale or repeated signal")
    with tmp.open("xb") as f:
        f.write(json.dumps(value,separators=(",",":")).encode("utf-8"))
        f.flush();os.fsync(f.fileno())
    # Same filesystem; one collector writer. No replace of a prior signal.
    require(not dest.exists(),"concurrent signal writer")
    tmp.rename(dest)

class JournalReader:
    def __init__(self,role,path):
        require(role in ROLES,"unknown journal role")
        self.role=role;self.path=path;self.offset=0;self.boot=None
        self.seq=0;self.ticks=-1;self.frequency=None;self.sealed=False
    def poll(self):
        if not self.path.exists():return []
        require(self.path.is_file() and not self.path.is_symlink(),"invalid journal file")
        require(self.offset<=self.path.stat().st_size<=MAX_RAW,"journal truncated/oversize")
        out=[]
        with self.path.open("rb") as f:
            f.seek(self.offset)
            # One bounded slice per poll, then revisit other roles.
            for _ in range(128):
                line=f.readline(MAX_LINE+1)
                if not line:break
                require(len(line)<=MAX_LINE,"journal line exceeds bound")
                if not line.endswith(b"\n"):break
                e=json.loads(line)
                require(not self.sealed,"event after journal seal")
                require(e["role"]==self.role and e["seq"]==self.seq+1 and
                        isinstance(e["ticks"],int) and e["ticks"]>=self.ticks and
                        isinstance(e["frequency"],int) and e["frequency"]>0,
                        "journal sequence/time/role mismatch")
                if self.boot is None:
                    self.boot=label(e["boot"]);self.frequency=e["frequency"]
                require(e["boot"]==self.boot and e["frequency"]==self.frequency,
                        "unexpected boot or frequency change")
                self.seq=e["seq"];self.ticks=e["ticks"];self.offset=f.tell()
                out.append(e)
                if e["phase"]=="journal-sealed":self.sealed=True
        return out

    def complete(self):
        return self.sealed and self.path.is_file() and self.offset==self.path.stat().st_size

class Collector:
    def __init__(self,run,trial,control,role_dirs,deadline):
        self.run=label(run);self.trial=trial;self.control=control
        require(0<deadline-time.monotonic()<=7200,"invalid individual trial watchdog")
        self.deadline=deadline
        expected=set(trial["roles"])-{"collector"}
        require(set(role_dirs)==expected,"unexpected role set")
        self.dirs=role_dirs
        self.readers={r:JournalReader(r,path/"events.jsonl") for r,path in role_dirs.items()}
        self.events=[];self.seen_gates=set();self.gate_observed_at={}
        self.attempts={x["correlation"]:x for b in trial["batches"] for x in b}
        require(len(self.attempts)==sum(len(b) for b in trial["batches"]),"duplicate correlation")
        self.phase_started=time.monotonic()
    def check(self):
        require(time.monotonic()<self.deadline,"individual trial watchdog expired")
        # Role journal/metric bytes are only part of total evidence. Host must
        # account for prepare logs, inspect, Docker logs and aggregate exports.
        total=0
        for d in self.dirs.values():
            if not d.exists():continue
            for f in d.rglob("*"):
                require(not f.is_symlink(),"unexpected evidence symlink")
                if f.is_file():total+=f.stat().st_size
        require(total<=MAX_RAW,"role evidence cap exceeded")
    def poll(self):
        self.check()
        new=[]
        for reader in self.readers.values():new.extend(reader.poll())
        self.events.extend(new)
        # This is a candidate bounded in-memory collector. For complete runs,
        # serialize each trial and release memory; no package-wide event list.
        require(len(self.events)<=100000,"trial event collection bound exceeded")
        return new
    def wait(self,predicate,seconds):
        until=min(self.deadline,time.monotonic()+seconds)
        while time.monotonic()<until:
            self.poll()
            value=predicate()
            if value:return value
            time.sleep(.01)
        raise TimeoutError("required observed event not reached")
    def matching(self,phase,*,role=None,correlation=None):
        return [e for e in self.events if e["phase"]==phase and
                (role is None or e["role"]==role) and
                (correlation is None or e["correlation"]==correlation)]
    def ready(self,seconds):
        def all_ready():
            result={}
            for role in self.readers:
                ev=self.matching("role-ready",role=role)
                if len(ev)!=1:return None
                require(ev[0]["detail"]==self.trial["trial"],"wrong ready trial")
                ident=self.matching("loaded-identity",role=role)
                require(len(ident)==1 and ident[0]["boot"]==ev[0]["boot"],"identity not established")
                result[role]=ev[0]["boot"]
            return result
        return self.wait(all_ready,seconds)
    def role_signal(self,role,action,correlation=None):
        require(role in self.readers and self.readers[role].boot is not None,"role boot absent")
        boot=self.readers[role].boot
        fields=[self.run,label(self.trial["trial"]),label(role),label(boot),label(action),
                "global" if correlation is None else label(correlation)]
        require(action in ("start","stop","abort","batch","clock") and
                ((action in ("abort","batch"))==(correlation is not None)),"wrong role signal")
        write_signal(self.control,".".join(fields)+".json",
                     {"Run":self.run,"Trial":self.trial["trial"],"Role":role,"Boot":boot,
                      "Action":action,"Correlation":correlation})
    def gate_signal(self,event,decision):
        corr=label(event["correlation"]);boot=label(event["boot"]);phase=label(event["detail"])
        require(event["phase"]=="gate-arrival" and event in self.events and
                decision in ("Release","Abort"),"invalid gate decision")
        require(self.readers[event["role"]].boot==boot,"stale gate boot")
        folder=self.control/self.run
        folder.mkdir(exist_ok=True)
        write_signal(folder,corr+"."+boot+"."+phase+".decision.json",
                     {"Run":self.run,"Correlation":corr,"Boot":boot,"Phase":phase,"Decision":decision})
    def process_gates(self,*,retire_proxy=None):
        """React to observed phase barriers only; unknown/missing controls hold."""
        for event in self.matching("gate-arrival"):
            key=(event["role"],event["boot"],event["seq"])
            if key in self.seen_gates:continue
            a=self.attempts.get(event["correlation"])
            require(a is not None and a["phase"]=="main","gate on non-main or unknown request")
            corr=event["correlation"];phase=event["detail"]
            if phase in ("FixtureSplit1","FixtureSplit2"):
                offsets=a.get("split_offsets") or []
                i=0 if phase=="FixtureSplit1" else 1
                require(event["role"]=="generator" and i<len(offsets) and
                        event["bytes"]==offsets[i],"split gate identity mismatch")
                receiver=self.matching("receiver-split-exact",role="proxy",correlation=corr)
                if not any(e["bytes"]==offsets[i] for e in receiver):continue
                if a.get("pause_after_offset")==offsets[i]:
                    if self.trial["mode"]=="prefix":
                        # Release only after observed prefix termination; timing
                        # and rejection assertions are independent of this decision.
                        if not self.matching("prefix-end",role="proxy",correlation=corr):continue
                    else:
                        # Header comparator has no prefix deadline. Hold the
                        # actual receiver split for >2s, then release; no
                        # inference that a timer alone proves correctness.
                        split_key=(event["role"],event["boot"],event["seq"])
                        observed_at=self.gate_observed_at.setdefault(split_key,time.monotonic())
                        if time.monotonic()-observed_at<2.1:continue
                self.gate_signal(event,"Release")
            elif self.trial["group"]=="S05":
                fault=a.get("fault")
                if fault=="idle":
                    # A paused client reader cannot itself observe an incoming reset.
                    # Release it only after actual proxy termination, not a timer.
                    if phase=="ClientRead":
                        if not self.matching("proxy-terminal",role="proxy",correlation=corr):continue
                        self.gate_signal(event,"Release")
                    # Leave other gates held; candidate cancellation must be observed.
                    # Native predispatch lacks classifier deadline and needs
                    # separate bounded characterization policy.
                    if phase=="Classifier" and self.trial["mode"]=="native":
                        # Native predispatch is not a candidate timeout. Hold
                        # actual arrival beyond the candidate 5s bound, then
                        # release and characterize observed outcome.
                        arrived=self.gate_observed_at.setdefault(key,time.monotonic())
                        if time.monotonic()-arrived<5.1:continue
                        self.gate_signal(event,"Release")
                elif fault=="abort":
                    self.role_signal("generator","abort",corr)
                elif fault=="shutdown":
                    require(retire_proxy is not None,"actual retirement adapter missing")
                    retire_proxy(event)  # Must prove process exit and fresh replacement.
                else:raise RuntimeError("unexpected S05 gate")
            elif self.trial["group"]=="S06":
                require(event["role"]=="sink-a","S06 gate not on sink")
                expected={"before-body":"BeforeBody","midstream":"MidUpload",
                          "postcommit":"PostCommit"}[a["fault"]]
                require(phase==expected,"S06 phase mismatch")
                if phase=="BeforeBody":require(event["bytes"]==0,"before-body count mismatch")
                if phase=="MidUpload":require(0<event["bytes"]<a["request_bytes"],"midstream bound")
                if phase=="PostCommit":require(len(self.matching("commit",role="sink-a",correlation=corr))==1,
                                               "postcommit gate before actual commit")
                self.gate_signal(event,"Abort")
            else:raise RuntimeError("unexpected gate")
            self.seen_gates.add(key)
    def batch_result(self,index):
        path=self.dirs["generator"]/("batch-"+str(index)+".json")
        if not path.exists():return None
        require(path.is_file() and not path.is_symlink() and path.stat().st_size<=MIB,
                "invalid batch result")
        # Role emits batch-end after file flush; caller must observe it first.
        return json.loads(path.read_text())
    def positive(self,batch,observed,oracles):
        require(isinstance(observed,list) and len(observed)==len(batch),"control result count")
        by={x["Correlation"]:x for x in observed}
        for a in batch:
            corr=a["correlation"];x=by.get(corr);oracle=oracles.get(corr)
            require(x is not None and oracle is not None and x["Status"]==200 and x["Error"] is None,
                    "positive control status/error")
            require(x["Response"]==oracle["response"],"positive response fidelity")
            sink=self.matching("sink-attempt",correlation=corr)
            require(len(sink)==1 and sink[0]["role"]=="sink-a","positive target/attempt count")
            commits=self.matching("commit",correlation=corr)
            require(len(commits)==1 and commits[0]["role"]=="sink-a" and
                    commits[0]["bytes"]==oracle["request"]["Bytes"] and
                    commits[0]["detail"]==oracle["request"]["Sha256"],"positive request/commit fidelity")
            want="2.0" if self.trial["transport"].startswith("h2") else "1.1"
            require(x["Protocol"]==want,"positive client protocol")
            protocol=self.matching("sink-protocol",correlation=corr)
            require(len(protocol)==1 and protocol[0]["detail"]==("HTTP/2" if want=="2.0" else "HTTP/1.1"),
                    "positive sink protocol")
    # No generic launch/advance loop until the full independent main observation
    # reducer, phase resource watchdog and host retirement/cleanup adapter exist.

MIB=1024**2
