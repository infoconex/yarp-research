"""Candidate authorization and one-use preparation binding; no entry point.

The local record is not a distributed lock or proof of live remote state. The
future host wrapper must independently verify current main before any operation.
Science intentionally has no authorization or launch API in this module.
"""
from dataclasses import asdict, dataclass
import hashlib
import json
import os
from pathlib import Path
import re

RETIRED_TOKENS=frozenset({"8C1-QUAL-20261203-01","8C1-QUAL-20261204-02","8C1-QUAL-20261204-03","8C1-QUAL-20261204-04","8C1-QUAL-20261204-05"})
RECORD="docs/coordination/resource-reservations.md"
# Retire attempted run identities, not the owner's ability to start a new run.
RETIRED_RUNS=frozenset({"20261204t202655z","20261205t032601812z","20261205t045258755z"})

def require(value, why):
    if not value:
        raise RuntimeError(why)

def valid_sha(s, length=40):
    return isinstance(s,str) and re.fullmatch("[0-9a-f]{"+str(length)+"}",s) is not None

@dataclass(frozen=True)
class QualificationAuthority:
    reservation: str
    grant_revision: str
    confirmed_main: str
    current_record_sha256: str
    implementation_revision: str

def validate_qualification(record_text, authority):
    require(authority.reservation not in RETIRED_TOKENS and
            re.fullmatch(r"8C1-QUAL-[A-Za-z0-9_-]{1,64}",authority.reservation),
            "fresh exclusive reservation required")
    require(all(valid_sha(s) for s in (authority.grant_revision,authority.confirmed_main,
                                      authority.implementation_revision)),
            "invalid revision binding")
    require(valid_sha(authority.current_record_sha256,64) and
            hashlib.sha256(record_text.encode("utf-8")).hexdigest()==authority.current_record_sha256,
            "current record hash mismatch")
    active=[]
    for line in record_text.splitlines():
        if not line.startswith("|"):
            continue
        cells=[v.strip() for v in line.strip("|").split("|")]
        if len(cells)==5 and cells[3]=="ACTIVE":
            active.append(cells)
    require(len(active)==1,"no exclusive active reservation")
    token,activity,resource,status,scope=active[0]
    require(token==authority.reservation and activity=="8C.1" and
            "preflight" in scope.lower() and "preparation" in scope.lower() and
            "qualification" in scope.lower() and "science" not in scope.lower() and
            "scientific" not in scope.lower(),"active grant scope mismatch")
    require("Current status: ACTIVE" in record_text,"central summary does not confirm active grant")
    # This validates text consistency only. Ancestry, exact granted implementation,
    # current remote confirmation and owner authorization are separate wrapper gates.
    return authority

def file_sha(path):
    with path.open("rb") as f:
        return hashlib.file_digest(f,"sha256").hexdigest()

def canonical(value):
    return json.dumps(value,sort_keys=True,separators=(",",":"),ensure_ascii=True).encode("utf-8")

@dataclass(frozen=True)
class PreparationBinding:
    run_id: str
    authority: QualificationAuthority
    image_id: str
    input_sha256: str
    code_tree_sha256: str
    configuration_sha256: str
    fixture_catalog_sha256: str
    lane_build_record_sha256: dict
    graph_lock_sha256: dict
    cold_build_record_sha256: dict

def validate_binding(binding):
    require(re.fullmatch(r"[A-Za-z0-9_-]{1,64}",binding.run_id) and
            binding.run_id not in RETIRED_RUNS,"invalid or retired run ID")
    require(binding.authority.reservation not in RETIRED_TOKENS,"retired token")
    require(re.fullmatch(r"sha256:[0-9a-f]{64}",binding.image_id),"invalid actual image ID")
    require(set(binding.lane_build_record_sha256)=={"S","M"} and
            set(binding.graph_lock_sha256)=={"S","M"} and
            set(binding.cold_build_record_sha256)=={"S","M"},"both lanes required")
    values=[binding.input_sha256,binding.code_tree_sha256,binding.configuration_sha256,
            binding.fixture_catalog_sha256,*binding.lane_build_record_sha256.values(),
            *binding.graph_lock_sha256.values(),*binding.cold_build_record_sha256.values()]
    require(all(valid_sha(x,64) for x in values),"incomplete preparation binding")
    return asdict(binding)

def write_once(path, value):
    require(not path.is_symlink(),"marker symlink rejected")
    with path.open("xb") as f:
        f.write(canonical(value)+b"\n")
        f.flush()
        os.fsync(f.fileno())

def write_prepared_marker(directory, binding):
    """Call only after independently checked actual successful capped builds."""
    expected=validate_binding(binding)
    require(directory.is_dir() and not directory.is_symlink(),"invalid marker directory")
    require(not (directory/"consumed.json").exists(),"already consumed run")
    marker=directory/"prepared.json"
    write_once(marker,{"schema":1,"kind":"PREPARED_NOT_QUALIFIED","binding":expected})
    return file_sha(marker)

def consume_prepared_marker(directory,binding,expected_marker_sha256):
    """Atomic exclusive consume; failure after consumption is terminal, not a retry."""
    expected=validate_binding(binding)
    path=directory/"prepared.json"
    require(path.is_file() and not path.is_symlink() and path.stat().st_size<=65536,
            "missing or invalid preparation marker")
    data=path.read_bytes()
    require(hashlib.sha256(data).hexdigest()==expected_marker_sha256,"marker changed")
    require(json.loads(data)=={"schema":1,"kind":"PREPARED_NOT_QUALIFIED","binding":expected},
            "marker binding mismatch")
    # O_EXCL via xb, including on concurrent consumers. Retain on later failure.
    write_once(directory/"consumed.json",{"schema":1,"kind":"QUALIFICATION_CONSUMED",
                "marker_sha256":expected_marker_sha256,"run_id":binding.run_id,
                "reservation":binding.authority.reservation})
    return True
