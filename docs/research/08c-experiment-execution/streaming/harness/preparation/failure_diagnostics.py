"""Bounded diagnostics for failed preparation commands; no execution authority."""
import json
from pathlib import Path

TAIL_BYTES = 64 * 1024
HEAD_BYTES = 4096
PREFIX = "PREPARATION_COMMAND_FAILURE "


def failure_diagnostic(log: Path, state: Path, exit_code: int) -> str:
    """Keep full logs in state; emit a bounded JSON record for Docker log export."""
    relative = log.relative_to(state).as_posix()
    if not relative or ".." in Path(relative).parts:
        raise ValueError("log outside owned state")
    with log.open("rb") as stream:
        size = stream.seek(0, 2)
        offset = max(0, size - TAIL_BYTES)
        head = b""
        if offset:
            stream.seek(0)
            head = stream.read(min(HEAD_BYTES, offset))
        stream.seek(offset)
        tail = stream.read(TAIL_BYTES)
    return PREFIX + json.dumps({
        "path": relative, "exit_code": exit_code, "log_bytes": size,
        "tail_offset": offset, "truncated": bool(offset),
        "head": head.decode("utf-8", errors="replace"),
        "tail": tail.decode("utf-8", errors="replace"),
    }, ensure_ascii=True, separators=(",", ":"))
