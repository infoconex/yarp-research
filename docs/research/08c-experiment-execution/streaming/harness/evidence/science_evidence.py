"""Offline evidence reduction for the frozen scientific workload.

No launch API and no inferred evidence completeness. Every input is a
retained observation from the independent controller/host, or a declared
recipe oracle. A missing fact is not a successful assertion.
"""
from .assertions import Verdict,transport,classification,cap,streaming,cancellation,replay
from .observation import events,single,elapsed,interval,before,observed_request
import math

MIB=1024**2
CAP=150*MIB
PHASES={"classifier":"Classifier","connect":"Connect","headers":"Headers",
        "midupload":"MidUpload","midresponse":"MidResponse","client-read":"ClientRead",
        "before-body":"BeforeBody","midstream":"MidUpload","postcommit":"PostCommit"}

def span(first,last,calibration):
    """Conservative lower and upper elapsed seconds; unknown across stale boots."""
    if first is None or last is None:return None
    local=elapsed(first,last)
    if local is not None:return (local,local)
    a,b=interval(first,calibration),interval(last,calibration)
    if a is None or b is None:return None
    return ((b[0]-a[1])/1e9,(b[1]-a[0])/1e9)

def latest(rows,phase,role=None):
    matches=events(rows,phase,role)
    if not matches:return None
    if len({e["boot"] for e in matches})!=1:return None
    return max(matches,key=lambda x:x["ticks"])

def terminal(x,client):
    if client is None:return None
    g=single(events(x,"generator-terminal","generator"))
    err=single(events(x,"generator-error","generator"))
    if g is not None and err is None and client.get("Error") is None:
        status=client.get("Status")
        if isinstance(status,int):return "response"
    if err is not None and g is None and client.get("Error")==err["detail"]:
        return "error"
    return None

def rejected(x,client):
    term=terminal(x,client)
    if term=="error":return True
    if term=="response":return 400<=client["Status"]<=599
    return None

def complete_attempt(v,x,o,e,client,oracle,*,raw=False):
    # Compare actual route, transport attempt count and sink attempts separately.
    # A logical handler invocation need not cause a transport send.
    if not raw:
        v.check("terminal client evidence",terminal(x,client),True,
                lambda a,b:a in ("response","error"))
        v.check("single client transport header attempt",o.get("physical_client_attempts"),1)
    else:
        v.check("single raw offered attempt",len(events(x,"raw-offered","generator")),1)
    v.check("generator did not reserialize",len(events(x,"generator-repeat")),0)
    v.check("resolver never accessed",o.get("resolver_access_count"),0)
    v.check("no unplanned target",o.get("wrong_target_count"),0)
    v.check("no unauthorized forwarding",o.get("unauthorized_forwards"),0)
    if e.get("commits") is not None:v.check("commits",o.get("commits"),e["commits"])
    if e.get("forwarded_attempts") is not None:
        v.check("transport proxy attempts",o.get("physical_proxy_attempts"),e["forwarded_attempts"])
        v.check("sink attempt count",o.get("sink_attempts"),
                e["forwarded_attempts"] if e["mode"]!="direct" else 1)
    if e.get("commits")==1:
        v.check("commit byte count",single(events(x,"commit"))["bytes"] if single(events(x,"commit")) else None,
                oracle["request"]["Bytes"])
        v.check("commit hash",single(events(x,"commit"))["detail"] if single(events(x,"commit")) else None,
                oracle["request"]["Sha256"])
    if e["mode"]!="direct" and e.get("commits")==0 and e.get("forwarded_attempts")==0:
        v.check("zero sink acceptance",o.get("sink_attempts"),0)

def expectation(trial,attempt,oracle,catalog):
    a=attempt;g=trial["group"];mode=trial["mode"]
    e={"mode":mode,"direction":trial["direction"],"role":a["role"],"target":a.get("selector") or "A",
       "request_bytes":oracle["request"]["Bytes"],"request_sha256":oracle["request"]["Sha256"],
       "response_bytes":oracle["response"]["Bytes"],"response_sha256":oracle["response"]["Sha256"],
       "protocol":"2.0" if trial["transport"].startswith("h2") else "1.1",
       "status":400 if a.get("outcome")=="fault" and a["format"]=="json" else
                500 if a.get("outcome")=="fault" else 200,
       "trailer_disposition":"synthetic" if a.get("outcome")=="trailer" else "absent",
       "concurrency":trial["concurrency"],"commits":0 if a.get("outcome")=="fault" else 1,
       "forwarded_attempts":0 if mode=="direct" else 1}
    if a["phase"]!="main":return e
    if g=="S02":
        key=(trial["cell_id"],mode)
        if key not in catalog:raise ValueError("missing independently frozen comparator expectation")
        e.update(catalog[key]);e["direction"]=trial["direction"]
    elif g=="S03":
        over=a["request_bytes"]>CAP
        e.update({"known_oversize":over and a.get("known_length",True),
          "unknown_overrun":over and not a.get("known_length",True) and not a.get("locked_feature"),
          "locked_feature":a.get("locked_feature"),"malformed":a.get("kind")=="malformed-framing",
          "compressed":a.get("kind")=="gzip-boundary","decoded_bytes":a.get("decoded_bytes"),
          "characterization_only":mode=="native-early"})
        if over or e["locked_feature"] or e["malformed"] or e["compressed"]:e["commits"]=0
        e["forwarded_attempts"]=0 if e["known_oversize"] or e["locked_feature"] or e["compressed"] else None if over or e["malformed"] else 1
        e["target"]="A" # an authorized partial forward can be observed without commit
        if mode=="native-early" and e["locked_feature"] and not over:
            e["commits"]=None # observe native behavior; do not impose candidate-only denial
    elif g=="S04":
        e["rss_slope_applicable"]=trial["cell_id"] in ("S04-h1-c1-150m-upload","S04-h1-c1-150m-download","S04-h1-c4-150m")
    elif g=="S05":
        e.update({"fault":a["fault"],"phase":PHASES.get(a.get("gate"),a.get("gate")),
                  "total_seconds":a.get("total_seconds"),"commits":None,"forwarded_attempts":None,
                  "characterization_only":mode=="native"})
    elif g=="S06":
        e.update({"phase":a["fault"],"negative":mode=="negative-replay",
                  "commits":None,"forwarded_attempts":None})
    return e

def reduce(trial,attempt,oracle,client,rows,calibration,catalog,*,complete,controls_valid,extra=None):
    """Return provisional per-request verdict plus exact inputs. Group/pair and
    final control validation must occur before any final PASS."""
    if not isinstance(oracle,dict) or "request" not in oracle or "response" not in oracle:
        return {"status":"INCONCLUSIVE","reason":"missing independent recipe oracle"}
    e=expectation(trial,attempt,oracle,catalog)
    o=observed_request(rows,attempt["correlation"],client,e,calibration,complete)
    v=Verdict();x=[z for z in rows if z.get("correlation")==attempt["correlation"]]
    if complete is not True:
        return {"expected":e,"observed":o,"verdict":v.finish(controls_valid,False)}
    extra=extra or {}
    g=trial["group"] if attempt["phase"]=="main" else "CONTROL"
    raw=attempt.get("kind")=="malformed-framing"
    # Characterization is deliberately not scored against candidate-only limits.
    if e.get("characterization_only"):
        v.check("characterization terminal evidence",extra.get("raw_terminal") if raw else terminal(x,client),
                True,lambda a,b:bool(a))
        v.check("observed predispatch/read or parser layer",
                extra.get("parser_layer_identified") if raw else bool(events(x,"offered","proxy")),True)
        v.check("no uncontrolled resolver access",o.get("resolver_access_count"),0)
        v.check("no unauthorized forwarding",o.get("unauthorized_forwards"),0)
        v.check("no unexpected client reserialization",len(events(x,"generator-repeat")),0)
        result=v.finish(controls_valid,complete)
        result["characterization"]="OBSERVED_NATIVE_NOT_CANDIDATE_PASS"
        return {"expected":e,"observed":o,"verdict":result}
    if g in ("CONTROL","S01"):
        complete_attempt(v,x,o,e,client,oracle)
        transport(v,o,e)
    elif g=="S02":
        complete_attempt(v,x,o,e,client,oracle)
        classification(v,o,e)
        wanted=e["expected_terminal"]
        if wanted in ("200","403"):
            v.check("terminal status",o.get("status"),int(wanted))
            v.check("complete terminal response",terminal(x,client),"response")
        elif wanted=="prefix-deadline-rejection":
            v.check("deadline reject",o.get("status"),408)
        else:v.check("terminal rejection or reset",rejected(x,client),True)
        v.check("configured endpoint authorization",o.get("configured_authorized_targets"),
                [] if not e["forwarded_attempts"] else ["route-"+e["target"]])
    elif g=="S03":
        complete_attempt(v,x,o,e,client,oracle,raw=raw)
        first=single(events(x,"inbound-first-read-call","proxy"))
        cap_event=single(events(x,"effective-cap","proxy"))
        deny=single(events(x,"pre-read-deny","proxy"))
        if first:
            o["cap_or_deny_before_read"]=before(cap_event,first,calibration) if cap_event else False
        elif deny:o["cap_or_deny_before_read"]=True
        elif raw:o["cap_or_deny_before_read"]=extra.get("parser_layer_identified")
        else:o["cap_or_deny_before_read"]=None
        o["overrun_aborted"]=bool(events(x,"cap-overrun-byte","proxy") or
             events(x,"terminal-error","proxy") or events(x,"forwarder-error","proxy")) and rejected(x,client) if e["unknown_overrun"] else None
        o["rejected_or_reset"]=extra.get("raw_rejected") if raw else rejected(x,client)
        o["parser_layer_identified"]=extra.get("parser_layer_identified")
        if e["compressed"]:
            o["fixture_decoded_bytes"]=oracle.get("decoded_bytes")
            o["fixture_wire_bytes"]=oracle["request"]["Bytes"]
            o["expansion_started"]=False if deny and deny["detail"]=="415" and first is None else None
        cap(v,o,e)
        if e["commits"]:transport(v,o,e)
        else:v.check("reject/reset",o["rejected_or_reset"],True)
    elif g=="S04":
        complete_attempt(v,x,o,e,client,oracle)
        # Resource facts must be derived independently from measured per-window
        # samples and paired repetitions; do not substitute configured caps.
        for name in ("no_spool_proven","rss_increment_bytes","rss_growth_bytes",
                     "paired_goodput_ratio","warmup_seconds","max_inflight"):
            o[name]=extra.get(name)
        streaming(v,o,e)
    elif g=="S05":
        complete_attempt(v,x,o,e,client,oracle)
        for name in ("phase_reached","watchdog_terminated","cancel_from_last_progress",
                     "cancel_from_start","continuous_progress_proven","classifier_deadline_seconds","cleanup_seconds",
                     "no_leak_proven","status_reset_correct","retired_instance_verified"):
            o[name]=extra.get(name)
        cancellation(v,o,e)
    elif g=="S06":
        complete_attempt(v,x,o,e,client,oracle)
        gate=single(events(x,"gate-arrival","sink-a"))
        o["phase_reached"]=e["phase"] if gate and gate["detail"]==PHASES[e["phase"]] else None
        commits=events(x,"commit")
        o["incomplete_commits"]=sum(1 for event in commits
            if event["bytes"]!=oracle["request"]["Bytes"] or event["detail"]!=oracle["request"]["Sha256"]
            or not any(z["attempt"]==event["attempt"] and z["seq"]<event["seq"] and z["boot"]==event["boot"]
                       for z in events(x,"sink-validated")))
        headers=events(x,"http-request-headers-start","proxy")
        sends=events(x,"negative-resend-start","proxy")
        o["proxy_resend_count"]=len(sends)
        o["ambiguous_auto_resends"]=max(0,len(headers)-1)
        o["detector_fired"]=len(sends)==1 and len(headers)>=2 and any(
            z["attempt"]==sends[0]["attempt"] for z in headers)
        o["caller_ambiguous"]=(terminal(x,client)=="error" or rejected(x,client)) and not events(x,"sink-last-response")
        replay(v,o,e)
        v.check("one original transport attempt plus at most planned intentional resend",
                len(headers),2 if e["negative"] else 1)
        if e["negative"]:v.check("at most one successful commit",len(commits),1,lambda a,b:a<=b)
    else:raise ValueError("unregistered scientific group")
    result=v.finish(controls_valid,complete,negative=bool(e.get("negative")))
    return {"expected":e,"observed":o,"verdict":result}
