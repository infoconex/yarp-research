"""Read and validate the actual preparation probe result; no launch authority."""
import json
import re
from ..orchestration.authority import require

PREFIX = "PREPARATION_IDENTITY "
NEGATIVES = (
    "lane", "upstream-commit", "linux", "architecture", "runtime-version",
    "hosting-name", "hosting-file", "informational-version-present",
    "informational-commit", "product-sha256", "harness-sha256",
    "corelib-sha256", "hosting-sha256", "core-directory", "aspnet-directory",
)
FLAGS = (
    "linux", "hosting_name_matches", "hosting_file_matches",
    "informational_version_present", "informational_commit_matches",
    "core_directory_matches", "asp_net_directory_matches",
)
HASHES = ("product_sha256", "harness_sha256", "corelib_sha256", "asp_net_hosting_sha256")

def expected_identity(record, pins):
    lane = record["lane"]
    require(lane in ("S", "M"), "invalid preparation identity lane")
    return {
        "lane": lane, "product_sha256": record["product_sha256"],
        "harness_sha256": record["harness_sha256"],
        "corelib_sha256": record["installed"]["corelib_sha256"],
        "asp_net_hosting_sha256": record["installed"]["aspnet_sha256"],
        "upstream_commit": pins["upstream"]["stable" if lane == "S" else "main"],
    }

def validate_observed(result, expected):
    require(isinstance(result, dict) and set(result) == {"status", "observed", "negative_controls"}
                and result["status"] == "PASS" and result["negative_controls"] == list(NEGATIVES),
                "missing or failed loaded identity probe/negative controls")
    actual = result["observed"]
    require(isinstance(actual, dict) and set(actual) == set(FLAGS + HASHES + (
                "architecture", "runtime_version", "informational_version_sha256")),
                "loaded identity observation schema")
    require(all(actual[key] is True for key in FLAGS)
                and actual["architecture"] == "X64" and actual["runtime_version"] == "10.0.15",
                "loaded runtime identity predicate failed")
    require(all(isinstance(actual[key], str) and re.fullmatch(r"[0-9a-f]{64}", actual[key])
                for key in HASHES + ("informational_version_sha256",))
                and all(actual[key] == expected[key] for key in HASHES),
                "loaded assembly identity hash mismatch")
    return result

def read_probe(log, expected):
    lines = [line[len(PREFIX):] for line in log.read_text(encoding="utf-8").splitlines()
             if line.startswith(PREFIX)]
    require(len(lines) == 1, "exactly one loaded identity result required")
    return validate_observed(json.loads(lines[0]), expected)
