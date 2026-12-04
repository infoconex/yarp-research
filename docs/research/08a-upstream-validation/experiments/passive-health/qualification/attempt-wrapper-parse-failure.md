# Qualification attempt — PowerShell parse failure

Owner reported a ParserError at line 72 of run.ps1 after a successful fast-forward to e2d9adfff225edb89eabb5613bf6c2a41fb2dd4c. The script never entered execution. No Docker build, restore, test, or experimental assertion was started by that command.

Readback of the exact revision confirmed malformed line 63 and duplicated script tail. Root cause: the final argument-quoting patch accidentally expanded the JavaScript replacement-string suffix token, inserting the remaining script into the PowerShell string. The correction reconstructs the affected block without replacement-string expansion and removes the duplicated tail. The original resource/security checks, phase budgets, cache behavior and qualification-only default remain unchanged.

Structural review: one BoundedDocker definition, one InspectContainer definition, one completion statement, intact trailing-backslash regex and explicit Windows argument quoting. PowerShell runtime/parser is not installed in the chat environment; actual syntax validation remains a local prerequisite. Owner should parse the corrected script without executing it before re-running qualification. No PH results; prior evidence retained. This is a pre-execution implementation correction, not a retry of a scientific scenario. No shared infrastructure changes.
