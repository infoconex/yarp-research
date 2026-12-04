"""Independent reduction of retained event evidence; no live traffic entry.

Absence is zero only for a complete, verified role-journal collection.
Caller must independently establish complete sequence/boot/exit coverage.
Cross-role timestamps are interval-valued; overlapping intervals are unknown.
"""
from .assertions import assess

def events(rows,phase,role=None):
    return [e for e in rows if e["phase"]==phase and (role is None or e["role"]==role)]

def transport_attempt_counts(rows,correlation):
    x=[e for e in rows if e.get("correlation")==correlation]
    return {role:len(events(x,"http-request-headers-start",role))
            for role in ("generator","proxy")}

def detector_control():
    # Explicit fabricated detector input, not observed HTTP activity.
    rows=[{"phase":"http-request-headers-start","role":"generator","correlation":"control"},
          {"phase":"http-request-headers-start","role":"proxy","correlation":"control"}]
    one=transport_attempt_counts(rows,"control")
    duplicate=transport_attempt_counts(rows+[dict(rows[1])],"control")
    if one!={"generator":1,"proxy":1} or duplicate!={"generator":1,"proxy":2}:
        raise RuntimeError("transport attempt detector control failed")
    return {"scope":"SYNTHETIC_DETECTOR_INPUT_NO_NETWORK","single":one,"duplicate":duplicate,
            "result":"PASS"}

def single(rows):
    return rows[0] if len(rows)==1 else None

def elapsed(first,last):
    if not first or not last or first["boot"]!=last["boot"] or first["frequency"]!=last["frequency"]:
        return None
    result=(last["ticks"]-first["ticks"])/first["frequency"]
    return result if result>=0 else None

def interval(event,calibration):
    if event is None:return None
    c=calibration.get(event["role"])
    if not c or c["boot"]!=event["boot"] or c["frequency"]!=event["frequency"]:return None
    n=event["ticks"]*10**9//event["frequency"]
    return n+c["offset_low_ns"],n+c["offset_high_ns"]

def before(first,last,calibration):
    if not first or not last:return None
    if first["boot"]==last["boot"] and first["frequency"]==last["frequency"]:
        return first["ticks"]<last["ticks"]
    a,b=interval(first,calibration),interval(last,calibration)
    if a is None or b is None:return None
    if a[1]<b[0]:return True
    if a[0]>=b[1]:return False
    return None

def observed_request(rows,correlation,client,expected,calibration,complete):
    if complete is not True:return {}
    x=[e for e in rows if e["correlation"]==correlation]
    sink=events(x,"sink-attempt")
    commit=events(x,"commit")
    valid=single(events(x,"sink-validated"))
    protocol=single(events(x,"sink-protocol"))
    start=single(events(x,"prefix-start","proxy"))
    end=single(events(x,"prefix-end","proxy"))
    send=events(x,"http-request-headers-start","proxy")
    target_roles={e["role"] for e in sink}
    target=next(iter(target_roles))[-1].upper() if len(target_roles)==1 else None
    response=(client or {}).get("Response") or {}
    proxy_auth=events(x,"final-authorized","proxy")
    expected_target=expected.get("target")
    unauthorized=sum(1 for e in sink if e["role"]!="sink-"+str(expected.get("role","A")).lower())
    wrong=sum(1 for e in sink if e["role"]!="sink-"+str(expected_target).lower()) if "target" in expected else None
    offset_set={e["bytes"] for e in events(x,"receiver-split-exact","proxy")}
    outcome={"status":(client or {}).get("Status"),
        "sink_request_bytes":valid["bytes"] if valid else None,
        "sink_request_sha256":valid["detail"] if valid else None,
        "client_response_bytes":response.get("Bytes"),"client_response_sha256":response.get("Sha256"),
        "client_protocol":(client or {}).get("Protocol"),
        "sink_protocol":{"HTTP/1.1":"1.1","HTTP/2":"2.0"}.get(protocol["detail"]) if protocol else None,
        "trailer_disposition":(client or {}).get("Trailer") if client else None,
        "forwarded_attempts":len(send),"logical_forwarded_attempts":len(events(x,"outbound-handler-send","proxy")),
        "commits":len(commit),"sink_target":target,"unauthorized_forwards":unauthorized,
        "wrong_target_count":wrong,"resolver_access_count":len(events(rows,"resolver-sentinel-hit")),
        "body_read_calls":len(events(x,"inbound-first-read-call","proxy")),
        "prefix_bytes":end["bytes"] if end else None,"prefix_elapsed_seconds":elapsed(start,end),
        "split_observed":set(expected.get("split_offsets",[]))<=offset_set,
        "proxy_resend_count":len(events(x,"negative-resend-start","proxy")),
        "physical_client_attempts":len(events(x,"http-request-headers-start","generator")),
        "physical_proxy_attempts":len(send),"sink_attempts":len(sink),
        "configured_authorized_targets":[e["detail"] for e in proxy_auth]}
    if expected.get("direction")=="download":
        # Strong witness: consumer has bytes before producer's final write.
        outcome["early_outbound_proven"]=before(single(events(x,"generator-first-response","generator")),
                                                  single(events(x,"sink-last-response")),calibration)
    else:
        outcome["early_outbound_proven"]=before(single(events(x,"sink-first-read")),
                                                  single(events(x,"inbound-eof","proxy")),calibration)
    return outcome

def classification_result(rows,correlation,client,expectation,calibration,*,complete,controls_valid):
    observed=observed_request(rows,correlation,client,expectation,calibration,complete)
    result=assess("S02",observed,expectation,controls_valid=controls_valid,evidence_complete=complete)
    # The shared reducer does not yet enforce all terminal and attempt
    # predicates. Preserve the observation but never upgrade it to PASS.
    if result["status"]=="PASS":
        result["status"]="INCONCLUSIVE"
        result["reason"]="Terminal rejection/reset and transport correlation review not integrated"
    return {"expected":expectation,"observed":observed,"verdict":result}
