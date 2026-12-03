"""Offline, non-YARP qualification probe; no SDK installation or assertions about YARP."""
import json, os, pathlib, platform, shutil, socket, time
p = pathlib.Path
c = p("/sys/fs/cgroup")
def read(name):
    return (c / name).read_text().strip()
status = dict(line.split(":", 1) for line in p("/proc/self/status").read_text().splitlines() if ":" in line)
os_release = dict(line.split("=", 1) for line in p("/etc/os-release").read_text().splitlines() if "=" in line)
cpu = read("cpu.max").split()
with socket.socket() as s:
    s.bind(("127.0.0.1", 0))
    s.listen(1)
    with socket.create_connection(s.getsockname(), timeout=2) as client:
        with s.accept()[0] as conn:
            client.sendall(b"qualification")
            loopback = conn.recv(32) == b"qualification"
facts = {
    "os": os_release.get("PRETTY_NAME", "").strip('"'),
    "kernel": platform.release(), "architecture": platform.machine(),
    "uid": os.getuid(), "gid": os.getgid(), "cap_eff": status["CapEff"].strip(),
    "no_new_privs": status["NoNewPrivs"].strip(), "cpu_max": cpu,
    "memory_max": read("memory.max"), "swap_max": read("memory.swap.max"),
    "pids_max": read("pids.max"), "free_bytes": shutil.disk_usage("/work").free,
    "interfaces": sorted(x.name for x in p("/sys/class/net").iterdir()),
    "timezone": list(time.tzname), "loopback": loopback,
    "memory_peak": read("memory.peak"), "memory_events": read("memory.events"),
    "cpu_stat": read("cpu.stat")
}
checks = {
    "exact_os": facts["os"] == "Ubuntu 24.04.5 LTS",
    "exact_kernel": facts["kernel"] == "6.18.58.1-microsoft-standard-WSL2",
    "native_amd64": facts["architecture"] == "x86_64",
    "nonroot": (facts["uid"], facts["gid"]) == (10001, 10001),
    "no_caps": int(facts["cap_eff"], 16) == 0,
    "no_new_privs": facts["no_new_privs"] == "1",
    "cpu": len(cpu) == 2 and cpu[0] != "max" and int(cpu[0]) == 2 * int(cpu[1]),
    "memory": facts["memory_max"] == "4294967296",
    "swap": facts["swap_max"] == "0",
    "pids": facts["pids_max"] == "256",
    "disk": facts["free_bytes"] >= 26843545600,
    "network_none": facts["interfaces"] == ["lo"],
    "loopback": loopback, "utc": facts["timezone"] == ["UTC", "UTC"]
}
print(json.dumps({"scope":"infrastructure-only","facts":facts,"checks":checks,
                  "status":"PASS" if all(checks.values()) else "BLOCKED"}, indent=2))
raise SystemExit(0 if all(checks.values()) else 2)
