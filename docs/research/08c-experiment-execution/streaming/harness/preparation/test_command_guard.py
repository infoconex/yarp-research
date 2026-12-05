"""Synthetic subprocess tests; no SDK, Docker, restore or scientific workload."""
import pathlib
import subprocess
import sys
import tempfile
import unittest
from .command_guard import run_logged


class CommandGuardTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.log = pathlib.Path(self.temp.name) / "test.log"
        self.failures = []
        self.checks = 0

    def check(self):
        self.checks += 1

    def failed(self, log, code):
        self.failures.append((log, code))

    def run_command(self, source, timeout=2):
        run_logged([sys.executable, "-c", source], self.log,
                   self.check, self.failed, timeout=timeout)

    def test_independent_commands(self):
        self.run_command("print('first')")
        self.run_command("print('second')")
        self.assertIn(b"first", self.log.read_bytes())
        self.assertIn(b"second", self.log.read_bytes())
        self.assertGreater(self.checks, 2)
        self.assertEqual(self.failures, [])

    def test_failed_command_diagnostics(self):
        with self.assertRaisesRegex(RuntimeError, "command failed"):
            self.run_command("print('failure'); raise SystemExit(7)")
        self.assertEqual(self.failures, [(self.log, 7)])
        self.assertIn(b"EXIT 7", self.log.read_bytes())

    def test_stalled_command(self):
        with self.assertRaises((TimeoutError, subprocess.TimeoutExpired)):
            self.run_command("import time; print('started',flush=True); time.sleep(60)", .4)
        self.assertIn(b"started", self.log.read_bytes())
        self.assertEqual(self.failures, [])

    def test_invalid_timeout(self):
        for value in (0, -1, 1201):
            with self.assertRaises(ValueError):
                self.run_command("raise SystemExit(99)", value)

    def test_guard_failure(self):
        def check():
            self.checks += 1
            if self.checks > 2:
                raise RuntimeError("resource guard")
        with self.assertRaisesRegex(RuntimeError, "resource guard"):
            run_logged([sys.executable,"-c","import time; time.sleep(60)"],
                       self.log,check,self.failed,timeout=2)


if __name__ == "__main__":
    unittest.main()
