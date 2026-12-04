"""Independent observation-to-assertion reducers; not wired to a runner.

A producer must construct observations from actual role journals, runtime identity,
calibrated monotonic clocks, inspect/cgroup evidence and independent oracles.
Missing evidence is never a PASS. Deliberate negative controls are distinct.
"""
from dataclasses import dataclass,asdict

MIB=1024**2
CAP=150*MIB

@dataclass
class Assertion:
    predicate: str
    expected: object
    observed: object
    result: str

class Verdict:
    def __init__(self):
        self.assertions=[]
    def check(self,name,observed,expected,compare=lambda a,b:a==b):
        result="MISSING" if observed is None else "PASS" if compare(observed,expected) else "FAIL"
        self.assertions.append(Assertion(name,expected,observed,result))
    def finish(self,valid_controls,complete_evidence,negative=False):
        if valid_controls is not True or complete_evidence is not True or not self.assertions:
            status="INCONCLUSIVE"
        elif any(x.result=="FAIL" for x in self.assertions):
            status="FAIL"
        elif any(x.result=="MISSING" for x in self.assertions):
            status="INCONCLUSIVE"
        else:
            status="PASS"
        return {"status":status,"negative_control":negative,"assertions":[asdict(x) for x in self.assertions]}

def transport(v,o,e):
    v.check("status",o.get("status"),e["status"])
    v.check("request bytes",o.get("sink_request_bytes"),e["request_bytes"])
    v.check("request SHA256",o.get("sink_request_sha256"),e["request_sha256"])
    v.check("response bytes",o.get("client_response_bytes"),e["response_bytes"])
    v.check("response SHA256",o.get("client_response_sha256"),e["response_sha256"])
    v.check("client negotiated protocol",o.get("client_protocol"),e["protocol"])
    v.check("sink negotiated protocol",o.get("sink_protocol"),e["protocol"])
    v.check("trailer",o.get("trailer_disposition"),e["trailer_disposition"])

def classification(v,o,e):
    # expected endpoint and allowed forwards come from fixture/role/comparator
    # contract, not from the observed selected target.
    v.check("wrong target count",o.get("wrong_target_count"),0)
    v.check("unauthorized forwards",o.get("unauthorized_forwards"),0)
    v.check("resolver access count",o.get("resolver_access_count"),0)
    v.check("forwarded attempts",o.get("forwarded_attempts"),e["forwarded_attempts"])
    v.check("sink commits",o.get("commits"),e["commits"])
    if e["forwarded_attempts"]:
        v.check("actual sink target",o.get("sink_target"),e["target"])
    if e["commits"]:
        v.check("accepted bytes",o.get("sink_request_bytes"),e["request_bytes"])
        v.check("accepted SHA256",o.get("sink_request_sha256"),e["request_sha256"])
    if e["mode"]=="prefix":
        if e.get("coarse_deny"):
            v.check("coarse denial before body read",o.get("body_read_calls"),0)
        else:
            v.check("prefix byte bound",o.get("prefix_bytes"),65536,lambda a,b:0<=a<=b)
            v.check("prefix deadline",o.get("prefix_elapsed_seconds"),2,lambda a,b:0<=a<=b)
    if e.get("receiver_split_required"):
        v.check("actual receiver split",o.get("split_observed"),True)

def cap(v,o,e):
    v.check("commits",o.get("commits"),e["commits"])
    v.check("first read preceded by effective cap or deny",o.get("cap_or_deny_before_read"),True)
    if e.get("known_oversize") or e.get("locked_feature") or e.get("compressed"):
        v.check("forwarded attempts",o.get("forwarded_attempts"),0)
    if e.get("unknown_overrun"):
        v.check("overrun aborted",o.get("overrun_aborted"),True)
    if e.get("malformed"):
        v.check("reject or reset",o.get("rejected_or_reset"),True)
        v.check("parser layer identified",o.get("parser_layer_identified"),True)
    if e.get("compressed"):
        v.check("decoded expansion not started",o.get("expansion_started"),False)
        v.check("gzip decoded bytes",o.get("fixture_decoded_bytes"),e["decoded_bytes"])
        v.check("gzip wire byte cap",o.get("fixture_wire_bytes"),MIB,lambda a,b:0<a<=b)
    if e["commits"]:
        v.check("sink bytes",o.get("sink_request_bytes"),e["request_bytes"])
        v.check("sink SHA256",o.get("sink_request_sha256"),e["request_sha256"])

def streaming(v,o,e):
    transport(v,o,e)
    # Actual cross-role ordering must be bounded by calibrated clock uncertainty.
    # For small bodies below full prefix, exact early outbound may be structurally
    # incompatible; retain actual outcome rather than silently relaxing criterion.
    if e["mode"]!="direct":
        v.check("first outbound precedes inbound EOF",o.get("early_outbound_proven"),True)
        v.check("no payload spool",o.get("no_spool_proven"),True)
        if e["concurrency"]==4:
            v.check("incremental proxy RSS",o.get("rss_increment_bytes"),128*MIB,lambda a,b:a<=b)
        if e.get("rss_slope_applicable"):
            v.check("same-C 10 to 150 MiB RSS growth",o.get("rss_growth_bytes"),64*MIB,lambda a,b:a<=b)
        if e["mode"] in ("header","prefix"):
            v.check("paired native goodput ratio",o.get("paired_goodput_ratio"),.8,lambda a,b:a>=b)
    v.check("warmup duration seconds",o.get("warmup_seconds"),15,lambda a,b:a>=b)
    v.check("observed max in-flight",o.get("max_inflight"),e["concurrency"])

def cancellation(v,o,e):
    v.check("fault phase reached",o.get("phase_reached"),e["phase"])
    v.check("independent watchdog not used as success",o.get("watchdog_terminated"),False)
    if e["fault"]=="idle":
        v.check("idle cancellation after last progress seconds",o.get("cancel_from_last_progress"),5,lambda a,b:0<=a<=b)
        if e["phase"]=="Classifier":
            v.check("classifier deadline precedence seconds",o.get("classifier_deadline_seconds"),2,lambda a,b:0<=a<=b)
    if e["fault"]=="total":
        v.check("total deadline upper bound seconds",o.get("cancel_from_start"),e["total_seconds"]+2,lambda a,b:0<=a<=b)
        v.check("deadline actually reached",o.get("cancel_from_start"),e["total_seconds"],lambda a,b:a>=b)
        v.check("continuous progress before deadline",o.get("continuous_progress_proven"),True)
    v.check("cleanup seconds",o.get("cleanup_seconds"),5,lambda a,b:0<=a<=b)
    v.check("no live stream/connection leak",o.get("no_leak_proven"),True)
    v.check("status/reset correct for phase",o.get("status_reset_correct"),True)
    if e["fault"]=="shutdown":
        v.check("old instance retired",o.get("retired_instance_verified"),True)

def replay(v,o,e):
    v.check("phase reached",o.get("phase_reached"),e["phase"])
    v.check("incomplete commits",o.get("incomplete_commits"),0)
    v.check("explicit proxy resend count",o.get("proxy_resend_count"),1 if e["negative"] else 0)
    if e["negative"]:
        v.check("negative replay detected",o.get("detector_fired"),True)
    else:
        v.check("ambiguous automatic resends",o.get("ambiguous_auto_resends"),0)
        v.check("commits",o.get("commits"),1 if e["phase"]=="postcommit" else 0)
        if e["phase"]=="postcommit":
            v.check("caller outcome ambiguous",o.get("caller_ambiguous"),True)

def assess(group,observations,expected,*,controls_valid,evidence_complete):
    v=Verdict()
    if group not in ("S01","S02","S03","S04","S05","S06"):
        raise ValueError("unknown group")
    negative=bool(expected.get("negative",False))
    if expected.get("characterization_only"):
        # Native behavior is not mislabeled candidate acceptance. Preserve actual
        # observations separately and require full controls/evidence to characterize.
        # Until explicit characterization predicates are implemented, do not
        # invent a result status outside the accepted evidence taxonomy.
        return {"status":"INCONCLUSIVE",
                "characterization":"OBSERVED_NOT_SCORED" if controls_valid and evidence_complete else "INCOMPLETE",
                "negative_control":False,"assertions":[]}
    {"S01":transport,"S02":classification,"S03":cap,"S04":streaming,
     "S05":cancellation,"S06":replay}[group](v,observations,expected)
    return v.finish(controls_valid,evidence_complete,negative=negative)
