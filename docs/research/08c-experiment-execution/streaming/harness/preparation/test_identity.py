"""Synthetic, filesystem-only checks of the actual proof parser and marker guard.

Run as python -m unittest harness.preparation.test_identity from streaming/.
No container, compilation, networking, real reservation or experimental traffic.
"""
from copy import deepcopy
from dataclasses import replace
import hashlib
import json
from pathlib import Path
import tempfile
import unittest

from . import identity as loaded
from ..orchestration import authority as a

class IdentityProofTests(unittest.TestCase):
    def setUp(self):
        self.expected={key: str(i+1)*64 for i,key in enumerate(loaded.HASHES)}
        self.expected.update(lane="S",upstream_commit="a"*40)
        self.proof={"status":"PASS","negative_controls":list(loaded.NEGATIVES),
                    "observed":{key:True for key in loaded.FLAGS}}
        self.proof["observed"].update({key:self.expected[key] for key in loaded.HASHES})
        self.proof["observed"].update(architecture="X64",runtime_version="10.0.15",
                                      informational_version_sha256="f"*64)

    def test_expected_identity_both_lanes(self):
        pins={"upstream":{"stable":"a"*40,"main":"b"*40}}
        for lane in ("S","M"):
            record={"lane":lane,"product_sha256":"1"*64,"harness_sha256":"2"*64,
                    "installed":{"corelib_sha256":"3"*64,"aspnet_sha256":"4"*64}}
            expected=loaded.expected_identity(record,pins)
            self.assertEqual(expected["upstream_commit"],pins["upstream"]["stable" if lane=="S" else "main"])
            self.assertEqual(expected["asp_net_hosting_sha256"],"4"*64)
        record["lane"]="X"
        with self.assertRaises(RuntimeError):
            loaded.expected_identity(record,pins)

    def test_valid_proof(self):
        self.assertEqual(loaded.validate_observed(self.proof,self.expected),self.proof)

    def test_flags_fail_closed(self):
        for key in loaded.FLAGS:
            for invalid in (False,1,None):
                with self.subTest(key=key,invalid=invalid):
                    proof=deepcopy(self.proof)
                    proof["observed"][key]=invalid
                    with self.assertRaises(RuntimeError):
                        loaded.validate_observed(proof,self.expected)

    def test_loaded_identity_mismatches(self):
        for key,value in [("architecture","not-X64"),("runtime_version","10.0.14"),
                          ("informational_version_sha256","unsafe text")]+[(key,"0"*64) for key in loaded.HASHES]:
            with self.subTest(key=key):
                proof=deepcopy(self.proof)
                proof["observed"][key]=value
                with self.assertRaises(RuntimeError):
                    loaded.validate_observed(proof,self.expected)

    def test_missing_extra_and_negative_control_evidence(self):
        for key in ("status","observed","negative_controls"):
            proof=deepcopy(self.proof);del proof[key]
            with self.subTest(key=key),self.assertRaises(RuntimeError):
                loaded.validate_observed(proof,self.expected)
        for key in self.proof["observed"]:
            proof=deepcopy(self.proof);del proof["observed"][key]
            with self.subTest(key=key),self.assertRaises(RuntimeError):
                loaded.validate_observed(proof,self.expected)
        proof=deepcopy(self.proof);proof["observed"]["raw_path"]="/secret"
        with self.assertRaises(RuntimeError):
            loaded.validate_observed(proof,self.expected)
        for key in loaded.NEGATIVES:
            proof=deepcopy(self.proof);proof["negative_controls"].remove(key)
            with self.subTest(negative=key),self.assertRaises(RuntimeError):
                loaded.validate_observed(proof,self.expected)

    def test_probe_exactly_one_record(self):
        with tempfile.TemporaryDirectory() as tmp:
            log=Path(tmp)/"probe.log"
            line=loaded.PREFIX+json.dumps(self.proof)+"\n"
            log.write_text("COMMAND synthetic\n"+line+"EXIT 0\n",encoding="utf-8")
            self.assertEqual(loaded.read_probe(log,self.expected),self.proof)
            for text in ("EXIT 0\n",line+line):
                log.write_text(text,encoding="utf-8")
                with self.assertRaises(RuntimeError):
                    loaded.read_probe(log,self.expected)
            log.write_text(loaded.PREFIX+"{malformed\n",encoding="utf-8")
            with self.assertRaises(ValueError):
                loaded.read_probe(log,self.expected)

class BindingTests(unittest.TestCase):
    def setUp(self):
        token="8C1-QUAL-SYNTHETIC"
        record="Current status: ACTIVE\n| "+token+" | 8C.1 | lab | ACTIVE | preflight, preparation and qualification |\n"
        self.record=record
        self.auth=a.QualificationAuthority(token,"a"*40,"b"*40,
                    hashlib.sha256(record.encode()).hexdigest(),"c"*40)
        self.binding=a.PreparationBinding("synthetic-new-run",self.auth,"sha256:"+"a"*64,
            "b"*64,"c"*64,"d"*64,"e"*64,{"S":"1"*64,"M":"2"*64},
            {"S":"3"*64,"M":"4"*64},{"S":"5"*64,"M":"6"*64})

    def test_all_five_tokens_retired(self):
        self.assertEqual(len(a.RETIRED_TOKENS),5)
        a.validate_qualification(self.record,self.auth)
        for token in a.RETIRED_TOKENS:
            with self.subTest(token=token),self.assertRaises(RuntimeError):
                a.validate_qualification(self.record,replace(self.auth,reservation=token))
            with self.subTest(binding=token),self.assertRaises(RuntimeError):
                a.validate_binding(replace(self.binding,authority=replace(self.auth,reservation=token)))

    def test_retired_run_rejected(self):
        for run in a.RETIRED_RUNS:
            with self.subTest(run=run),self.assertRaises(RuntimeError):
                a.validate_binding(replace(self.binding,run_id=run))

    def test_cold_and_warm_evidence_required(self):
        for name in ("cold_build_record_sha256","lane_build_record_sha256","graph_lock_sha256"):
            for value in ({},{"S":"1"*64},{"S":"1"*64,"M":"bad"}):
                with self.subTest(name=name,value=value),self.assertRaises(RuntimeError):
                    a.validate_binding(replace(self.binding,**{name:value}))

    def test_marker_binds_cold_and_warm_and_is_one_use(self):
        with tempfile.TemporaryDirectory() as tmp:
            folder=Path(tmp)
            sha=a.write_prepared_marker(folder,self.binding)
            for name in ("cold_build_record_sha256","lane_build_record_sha256"):
                changed=replace(self.binding,**{name:{"S":"7"*64,"M":"8"*64}})
                with self.subTest(name=name),self.assertRaises(RuntimeError):
                    a.consume_prepared_marker(folder,changed,sha)
            self.assertFalse((folder/"consumed.json").exists())
            self.assertTrue(a.consume_prepared_marker(folder,self.binding,sha))
            with self.assertRaises(FileExistsError):
                a.consume_prepared_marker(folder,self.binding,sha)

    def test_invalid_binding_cannot_create_marker(self):
        with tempfile.TemporaryDirectory() as tmp:
            folder=Path(tmp)
            with self.assertRaises(RuntimeError):
                a.write_prepared_marker(folder,replace(self.binding,cold_build_record_sha256={}))
            self.assertFalse((folder/"prepared.json").exists())

if __name__=="__main__":
    unittest.main()
