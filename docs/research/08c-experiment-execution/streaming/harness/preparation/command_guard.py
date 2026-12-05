"""Bound one external preparation command, independently of phase duration."""
import json
import os
import selectors
import signal
import subprocess
import time

COMMAND_TIMEOUT = 1200
LOG_LIMIT = 16 * 1024**2


def run_logged(args, log, check, failed, *, cwd=None, env=None, timeout=COMMAND_TIMEOUT):
    if not 0 < timeout <= COMMAND_TIMEOUT:
        raise ValueError("invalid command watchdog")
    args = [str(x) for x in args]
    check()
    with log.open("ab") as out:
        def emit(data):
            if out.tell() + len(data) > LOG_LIMIT:
                raise RuntimeError("preparation per-log cap")
            out.write(data)
            out.flush()
        emit(("\nCOMMAND " + json.dumps(args) + "\n").encode())
        print("PREPARATION_COMMAND_START " + log.name, flush=True)
        end = time.monotonic() + timeout
        last = time.monotonic()
        proc = subprocess.Popen(args, cwd=cwd, env=env, stdout=subprocess.PIPE,
                                stderr=subprocess.STDOUT, start_new_session=True)
        def remaining():
            left = end - time.monotonic()
            if left <= 0:
                raise TimeoutError("preparation command watchdog: " + log.name)
            return left
        try:
            with selectors.DefaultSelector() as selector:
                selector.register(proc.stdout, selectors.EVENT_READ)
                while selector.get_map():
                    check()
                    for key, _ in selector.select(timeout=min(.25, remaining())):
                        block = os.read(key.fileobj.fileno(), 65536)
                        if not block:
                            selector.unregister(key.fileobj)
                            break
                        emit(block)
                        if time.monotonic() - last >= 10:
                            print("PREPARATION_COMMAND_PROGRESS", log.name, out.tell(), flush=True)
                            last = time.monotonic()
                rc = proc.wait(timeout=remaining())
            emit(("\nEXIT " + str(rc) + "\n").encode())
            if rc != 0:
                failed(log, rc)
                raise RuntimeError("preparation command failed: " + log.name)
        except BaseException:
            try:
                os.killpg(proc.pid, signal.SIGKILL)
            except ProcessLookupError:
                pass
            try:
                proc.wait(timeout=5)
            except subprocess.TimeoutExpired as error:
                raise RuntimeError("preparation process termination unconfirmed") from error
            raise
        finally:
            proc.stdout.close()
    check()
    print("PREPARATION_COMMAND_COMPLETE " + log.name, flush=True)
