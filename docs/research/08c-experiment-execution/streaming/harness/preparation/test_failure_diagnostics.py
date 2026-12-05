"""Pure synthetic regression checks; no Docker, SDK, restore or workload."""
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

from .failure_diagnostics import HEAD_BYTES, PREFIX, TAIL_BYTES, failure_diagnostic


class FailureDiagnosticsTests(unittest.TestCase):
    def test_exact_small_failure(self):
        with TemporaryDirectory() as directory:
            root = Path(directory)
            log = root / "runs/cold/S/logs/host-build.log"
            log.parent.mkdir(parents=True)
            content = b'COMMAND ["dotnet", "build"]\nerror ASPDEPR004\nEXIT 1\n'
            log.write_bytes(content)
            record = failure_diagnostic(log, root, 1)
            self.assertTrue(record.startswith(PREFIX))
            self.assertNotIn("\n", record)
            value = json.loads(record[len(PREFIX):])
            self.assertEqual(value["path"], "runs/cold/S/logs/host-build.log")
            self.assertEqual(value["exit_code"], 1)
            self.assertEqual(value["tail"], content.decode())
            self.assertFalse(value["truncated"])
            self.assertEqual(log.read_bytes(), content)

    def test_large_failure_bounded(self):
        with TemporaryDirectory() as directory:
            root = Path(directory)
            log = root / "host-build.log"
            content = b"COMMAND\n" + b"x" * (TAIL_BYTES * 4) + b"\nEXIT 7\n"
            log.write_bytes(content)
            value = json.loads(failure_diagnostic(log, root, 7)[len(PREFIX):])
            self.assertTrue(value["truncated"])
            self.assertEqual(value["log_bytes"], len(content))
            self.assertEqual(value["tail_offset"], len(content) - TAIL_BYTES)
            self.assertEqual(value["head"], content[:HEAD_BYTES].decode())
            self.assertEqual(value["tail"], content[-TAIL_BYTES:].decode())
            self.assertEqual(log.read_bytes(), content)

    def test_invalid_utf8_and_empty_log(self):
        with TemporaryDirectory() as directory:
            root = Path(directory)
            log = root / "host-build.log"
            for content in (b"", b"\xff\xfe\nEXIT 1\n"):
                log.write_bytes(content)
                value = json.loads(failure_diagnostic(log, root, 1)[len(PREFIX):])
                self.assertEqual(value["tail"], content.decode("utf-8", errors="replace"))
                self.assertFalse(value["truncated"])

    def test_outside_state_rejected(self):
        with TemporaryDirectory() as directory:
            root = Path(directory)
            with self.assertRaises(ValueError):
                failure_diagnostic(root.parent / "other.log", root, 1)
            with self.assertRaises(ValueError):
                failure_diagnostic(root / "../other.log", root, 1)


if __name__ == "__main__":
    unittest.main()
