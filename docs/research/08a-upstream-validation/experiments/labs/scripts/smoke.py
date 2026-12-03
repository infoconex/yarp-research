"""Infrastructure only: no .NET/YARP imports, builds or tests."""
import datetime, hashlib, http.client, http.server, json, os, pathlib, platform
import shutil, socket, subprocess, threading, time, traceback

out = pathlib.Path("/evidence")
out.mkdir(exist_ok=True)
checks = []
def check(name, condition, observed):
    checks.append({"name": name, "status": "PASS" if condition else "FAIL", "observed": observed})
def read(path):
    return pathlib.Path(path).read_text().strip()
def main():
    check("linux-amd64", platform.system() == "Linux" and platform.machine() == "x86_64", platform.platform())
    os_release = read("/etc/os-release")
    check("ubuntu-24.04", 'ID=ubuntu' in os_release and 'VERSION_ID="24.04"' in os_release, os_release)
    check("non-root", os.getuid() == 10001, os.getuid())
    status = read("/proc/self/status")
    check("no-capabilities", int(next(x.split()[1] for x in status.splitlines() if x.startswith("CapEff:")),16)==0, "CapEff")
    check("no-new-privileges", "NoNewPrivs:\t1" in status, "NoNewPrivs")
    check("UTC", time.tzname[0] == "UTC", time.tzname)
    # Docker Desktop modern Linux uses cgroup v2. Fail closed on an unsupported layout.
    cg = pathlib.Path("/sys/fs/cgroup")
    mem = read(cg / "memory.max")
    quota, period = read(cg / "cpu.max").split()
    swap = read(cg / "memory.swap.max")
    profile = json.loads(read("/opt/lab/versions.json"))["smoke"]
    check("512MiB-memory-limit", mem == str(profile["memoryBytes"]), mem)
    check("1-cpu-quota", quota != "max" and int(quota) == profile["cpu"] * int(period), [quota,period])
    check("no-extra-swap", swap == str(profile["swapBytes"]), swap)
    disk = shutil.disk_usage("/work").free
    check("5GiB-free-storage", disk >= profile["freeDiskBytes"], disk)
    interfaces = sorted(p.name for p in pathlib.Path("/sys/class/net").iterdir())
    check("loopback-only-interface", interfaces == ["lo"], interfaces)
    routes = read("/proc/net/route")
    check("no-ipv4-default-route", not any(x.split()[1]=="00000000" for x in routes.splitlines()[1:] if len(x.split())>1), routes)
    class Handler(http.server.BaseHTTPRequestHandler):
        def do_GET(self):
            self.send_response(200)
            self.send_header("Content-Length","5")
            self.end_headers()
            self.wfile.write(b"smoke")
        def log_message(self, *args): pass
    with http.server.HTTPServer(("127.0.0.1",0),Handler) as server:
        thread = threading.Thread(target=server.handle_request, daemon=True)
        thread.start()
        conn = http.client.HTTPConnection("127.0.0.1",server.server_port,timeout=5)
        try:
            conn.request("GET","/")
            response = conn.getresponse()
            body = response.read()
            check("ephemeral-loopback-http", response.status==200 and body==b"smoke", {"status":response.status,"body":body.decode()})
        finally:
            conn.close()
        thread.join(5)
        check("loopback-completion", not thread.is_alive(), thread.is_alive())
    probe = out / "probe.txt"
    probe.write_text("infrastructure-only\n")
    check("evidence-writable", probe.read_text()=="infrastructure-only\n", str(probe))
    shutil.copyfile("/opt/lab/os-packages.tsv",out/"os-packages.tsv")

try:
    main()
except Exception:
    checks.append({"name":"unexpected-exception","status":"FAIL","observed":traceback.format_exc()})
finally:
    result = {"scope":"infrastructure-only","utc":datetime.datetime.now(datetime.timezone.utc).isoformat(),
              "kernel":platform.release(),"checks":checks,
              "status":"PASS" if checks and all(x["status"]=="PASS" for x in checks) else "FAIL"}
    # Observational data only; do not infer a measured minimum from one run.
    metrics = {}
    for name in ("memory.peak", "memory.current", "memory.events", "cpu.stat"):
        try:
            metrics[name] = read("/sys/fs/cgroup/" + name)
        except OSError:
            metrics[name] = None
    result["resource_observations"] = metrics
    (out/"smoke.json").write_text(json.dumps(result,indent=2)+"\n")
    with (out/"SHA256SUMS").open("w") as sums:
        for p in sorted(out.iterdir()):
            if p.is_file() and p.name!="SHA256SUMS":
                sums.write(hashlib.sha256(p.read_bytes()).hexdigest()+"  "+p.name+"\n")
    print(json.dumps(result,indent=2),flush=True)
raise SystemExit(0 if result["status"]=="PASS" else 1)

