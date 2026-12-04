"""Observed timing, resource and parser facts used by the scientific reducer.

No launch or authority. Same-boot monotonic time is exact; cross-role intervals
are conservative. Unknown or ambiguous evidence remains None, not a pass.
"""
from .observation import events,single,elapsed,interval,before
from .science_evidence import span,terminal,rejected,PHASES
import csv
import math

MIB=1024**2

def raw_attribution(rows,corr,result,calibration):
    x=[e for e in rows if e["correlation"]==corr]
    connected=single(events(x,"raw-connected","generator"))
    end=single(events(x,"raw-terminal","generator"))
    if not connected or not end or result.get("Correlation")!=corr:
        return {"raw_terminal":None,"raw_rejected":None,"parser_layer_identified":None}
    opened=[z for z in events(rows,"server-connection-open","proxy") if z["bytes"]==connected["bytes"]]
    connection=single(opened)
    if not connection:return {"raw_terminal":None,"raw_rejected":None,"parser_layer_identified":None}
    conn=connection["detail"]
    parser=[z for z in rows if z["role"]=="proxy" and z["detail"]==conn and
            z["phase"] in ("kestrel-bad-request","kestrel-h2-connection-error","kestrel-h2-stream-error","kestrel-hpack-error")]
    guard=events(x,"pre-read-deny","proxy")+events(x,"terminal-error","proxy")
    # A Kestrel connection event must overlap the raw connection, not simply
    # share a port at a different time.
    closed=single([z for z in events(rows,"server-connection-close","proxy") if z["detail"]==conn])
    associated=closed is not None and all(before(connection,z,calibration) is True and
            before(z,closed,calibration) is True for z in parser)
    layer="kestrel" if parser and associated else "guard" if guard else None
    status=result.get("Http2Status") if result.get("Alpn")=="h2" else result.get("Http1Status")
    term=result.get("Terminal")
    terminal_ok=result.get("EndObserved") is True and end["detail"]==term
    reset=term in ("h2-reset","h2-goaway-error","connection-reset")
    if term in ("h2-reset","h2-goaway-error"):
        reset=any(f.get("ErrorCode") not in (None,0) and f.get("Type") in (3,7)
                  for f in result.get("Frames",[]))
    denied=terminal_ok and (reset or isinstance(status,int) and 400<=status<=599)
    return {"raw_terminal":terminal_ok,"raw_rejected":denied,
            "parser_layer_identified":True if layer else None,"parser_layer":layer,
            "connection_id":conn,"raw_status":status,"raw_terminal_kind":term}

def sample_rows(path):
    with path.open(encoding="utf-8",newline="") as stream:
        rows=list(csv.DictReader(stream))
    if not rows:return None
    result=[]
    for row in rows:
        item={k:int(v) for k,v in row.items() if k!="utc"}
        if any(item[k]!=0 for k in ("oom","oom_kill","swap_current")):raise RuntimeError("unsafe role sample")
        if not 0<=item["active_streams"]<=4:raise RuntimeError("unsafe active count")
        result.append(item)
    if any(b["ticks"]<=a["ticks"] or b["frequency"]!=a["frequency"] for a,b in zip(result,result[1:])):
        raise RuntimeError("sample monotonic identity changed")
    return result

def point(row,boot,role):
    return {"ticks":row["ticks"],"frequency":row["frequency"],"boot":boot,"role":role}

def streaming_window(trial,rows,calibration,proxy_samples,proxy_boot):
    all_attempts=[a for b in trial["batches"] for a in b]
    main=[a for a in all_attempts if a["phase"]=="main"]
    warm=[a for a in all_attempts if a["phase"]=="warmup"]
    def select(a,phase):return single([e for e in rows if e["role"]=="generator" and
                  e["phase"]==phase and e["correlation"]==a["correlation"]])
    main_start=[select(a,"generator-offered") for a in main]
    main_end=[select(a,"generator-terminal") for a in main]
    warm_start=[select(a,"generator-offered") for a in warm]
    warm_end=[select(a,"generator-terminal" if trial["direction"]=="download" else
                     "generator-last-write") for a in warm]
    result={"warmup_seconds":None,"max_inflight":None,"rss_increment_bytes":None,
            "idle_rss_bytes":None,"post_warmup_rss_bytes":None,"window_peak_rss_bytes":None,
            "goodput_mib_s":None,"no_spool_proven":None}
    if not all(main_start+main_end+warm_start+warm_end):return result
    if len({e["boot"] for e in main_start+main_end+warm_start+warm_end})!=1:return result
    result["warmup_seconds"]=min(elapsed(a,b) for a,b in zip(warm_start,warm_end))
    start=min(main_start,key=lambda e:e["ticks"]);end=max(main_end,key=lambda e:e["ticks"])
    seconds=elapsed(start,end)
    if seconds and seconds>0:
        payload=sum(a["response_bytes"] if trial["direction"]=="download" else a["request_bytes"] for a in main)
        result["goodput_mib_s"]=payload/MIB/seconds
        result["window_seconds"]=seconds
    # Count actual overlap of offered/terminal intervals on the same generator
    # monotonic clock; simultaneous slots alone are not proof of concurrency.
    timeline=sorted([(e["ticks"],1) for e in main_start]+[(e["ticks"],-1) for e in main_end],
                    key=lambda e:(e[0],e[1]))
    active=peak=0
    for _,delta in timeline:
        active+=delta;peak=max(peak,active)
    result["max_inflight"]=peak if active==0 else None
    if trial["mode"]!="direct" and proxy_samples:
        warm_done=max(warm_end,key=lambda e:e["ticks"])
        warm_began=min(warm_start,key=lambda e:e["ticks"])
        idle=[];baseline=[];window=[]
        for s in proxy_samples:
            e=point(s,proxy_boot,"proxy")
            if s["active_streams"]==0 and before(e,warm_began,calibration) is True:idle.append(s)
            if s["active_streams"]==0 and before(warm_done,e,calibration) is True and before(e,start,calibration) is True:baseline.append(s)
            # Include any sample whose interval might intersect the window.
            if before(e,start,calibration) is not True and before(end,e,calibration) is not True:window.append(s)
        if idle:result["idle_rss_bytes"]=idle[-1]["rss_bytes"]
        if baseline and window:
            base=baseline[-1]["rss_bytes"];peak=max(s["rss_bytes"] for s in window)
            result.update(post_warmup_rss_bytes=base,window_peak_rss_bytes=peak,
                          rss_increment_bytes=max(0,peak-base),window_samples=len(window))
    roles=set(trial["roles"])-{"collector"}
    result["no_spool_proven"]=all(len(events(rows,"no-spool-observed",r))==1 for r in roles)
    result["no_spool_scope"]="application writable-mount monitor; host inspect and seal still required"
    return result

def cancellation_facts(trial,attempt,client,rows,calibration,retirement=None):
    x=[e for e in rows if e["correlation"]==attempt["correlation"]]
    phase=attempt.get("gate")
    fault=attempt.get("fault")
    result={"phase_reached":None,"watchdog_terminated":bool(events(x,"gate-watchdog")),
            "cancel_from_last_progress":None,"cancel_from_start":None,"continuous_progress_proven":None,
            "classifier_deadline_seconds":None,"cleanup_seconds":None,"no_leak_proven":None,"status_reset_correct":None,
            "retired_instance_verified":None}
    gate=single(events(x,"gate-arrival"))
    expire=single(events(x,"proxy-total-expired","proxy"))
    proxy_end=single(events(x,"proxy-terminal","proxy"))
    gen_end=single(events(x,"generator-terminal","generator")+events(x,"generator-error","generator"))
    sink_end=events(x,"sink-terminal")
    ends=[e for e in [proxy_end,gen_end,*sink_end] if e is not None]
    if fault=="total":
        start=single(events(x,"proxy-total-start","proxy"))
        if start and expire:
            result["phase_reached"]=phase
            duration=span(start,expire,calibration)
            if duration:result["cancel_from_start"]=duration[1]
            progress=events(x,"proxy-inbound-progress","proxy") if phase=="upload" else events(x,"sink-response-progress","sink-a")
            # Require observed increasing data and no gap larger than the
            # accepted 3s idle deadline, including start and expiration.
            chain=[start,*progress,expire]
            intervals=[span(a,b,calibration) for a,b in zip(chain,chain[1:])]
            result["continuous_progress_proven"]=bool(progress) and all(
                z is not None and 0<=z[0] and z[1]<=3 for z in intervals) and all(
                b["bytes"]>a["bytes"] for a,b in zip(progress,progress[1:]))
        trigger=expire
    else:
        if gate and gate["detail"]==PHASES.get(phase):result["phase_reached"]=gate["detail"]
        trigger=single(events(x,"generator-client-abort","generator")) if fault=="abort" else None
        if fault=="idle" and gate and proxy_end:
            # Use an actually observed progress witness before the pause, not
            # the pause announcement as a fabricated last-byte timestamp. An
            # older witness gives a conservative upper bound.
            progress_phases={"proxy-inbound-progress","proxy-response-progress",
                "sink-inbound-progress","sink-response-progress","generator-upload-progress",
                "generator-download-progress","first-inbound-read","offered"}
            witnesses=[z for z in x if z["phase"] in progress_phases and
                before(z,gate,calibration) is True]
            bounded=[span(z,proxy_end,calibration) for z in witnesses]
            bounded=[b[1] for b in bounded if b is not None and b[0]>=0]
            if bounded:result["cancel_from_last_progress"]=min(bounded)
            if phase=="classifier":
                start=single(events(x,"prefix-start","proxy"))
                stop=single(events(x,"prefix-end","proxy"))
                bounds=span(start,stop,calibration)
                if bounds and bounds[0]>=0:result["classifier_deadline_seconds"]=bounds[1]
            # Independent cancellation/error indication, not simply a 2xx terminal.
            canceled=events(x,"gate-canceled")+events(x,"forwarder-error")+events(x,"terminal-error")
            candidates=[z for z in canceled if interval(z,calibration) is not None]
            if candidates:trigger=min(candidates,key=lambda z:interval(z,calibration)[0])
        if fault=="shutdown":
            result["retired_instance_verified"]=retirement.get("verified") if retirement else None
            trigger=gate
    if trigger and ends and gen_end and (proxy_end or fault=="shutdown"):
        bounds=[span(trigger,e,calibration) for e in ends]
        if all(z is not None for z in bounds):
            result["cleanup_seconds"]=max(0,max(z[1] for z in bounds))
    # Every started server connection must have an actual close at role exit.
    opened={(e["role"],e["boot"],e["detail"]) for e in events(rows,"server-connection-open")}
    closed={(e["role"],e["boot"],e["detail"]) for e in events(rows,"server-connection-close")}
    outgoing_open={(e["role"],e["boot"],e["bytes"]) for e in events(rows,"http-connection-established")}
    outgoing_closed={(e["role"],e["boot"],e["bytes"]) for e in events(rows,"http-connection-closed")}
    result["no_leak_proven"]=(opened==closed and outgoing_open==outgoing_closed
        and all(e["bytes"]==0 for e in events(rows,"batch-drained"))
        and len(events(rows,"batch-drained"))==len(trial["batches"])
        and len(events(rows,"role-complete","generator"))==1)
    term=terminal(x,client);headers=events(x,"generator-headers","generator")
    if headers and headers[0]["bytes"]<400:
        result["status_reset_correct"]=term=="error"
    elif fault=="abort":
        result["status_reset_correct"]=term=="error"
    elif fault=="idle" and phase=="classifier":
        result["status_reset_correct"]=term=="response" and client.get("Status")==408
    elif term:
        result["status_reset_correct"]=term=="error" or term=="response" and 400<=client["Status"]<=599
    return result

def paired_streaming(trial,window,by_key):
    """Bind exact same-lane/same-repetition native comparison and size pair."""
    result=dict(window);mode=trial["mode"]
    key=(trial["cell_id"],trial["lane"],trial["rep"],"native")
    native=by_key.get(key)
    if mode in ("header","prefix"):
        a=window.get("goodput_mib_s");b=native.get("goodput_mib_s") if native else None
        result["paired_goodput_ratio"]=a/b if a is not None and b and b>0 else None
    pairs={"S04-h1-c1-150m-upload":"S04-h1-c1-10m-upload",
           "S04-h1-c1-150m-download":"S04-h1-c1-10m-download",
           "S04-h1-c4-150m":"S04-h1-c4-10m"}
    if trial["cell_id"] in pairs and mode!="direct":
        small=by_key.get((pairs[trial["cell_id"]],trial["lane"],trial["rep"],mode))
        large=window.get("rss_increment_bytes");low=small.get("rss_increment_bytes") if small else None
        result["rss_growth_bytes"]=max(0,large-low) if large is not None and low is not None else None
    return result
