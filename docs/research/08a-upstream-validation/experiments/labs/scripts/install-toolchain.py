"""Install only exact approved Linux x64 SDK/framework archives from a verified local lock."""
import hashlib, json, pathlib, re, subprocess, sys, tarfile
lane, directory = sys.argv[1:]
directory = pathlib.Path(directory)
versions = json.loads(pathlib.Path("/opt/lab/versions.json").read_text())
spec = versions["lanes"][lane]
lock = json.loads((directory/"lock.json").read_text())
assert lock["lane"] == lane
expected = [("sdk",spec["sdk"]),("aspnetcore-runtime",spec["runtime"])]
assert [(x["kind"],x["version"]) for x in lock["archives"]] == expected, "Exact SDK and ASP.NET runtime archive required in order"
root = pathlib.Path("/opt/dotnet")
assert not any(root.iterdir()), "Toolchain root must start empty"
for entry in lock["archives"]:
    kind, version = entry["kind"], entry["version"]
    name = f"dotnet-{kind}-{version}-linux-x64.tar.gz" if kind=="sdk" else f"aspnetcore-runtime-{version}-linux-x64.tar.gz"
    assert entry["file"]==name
    assert re.fullmatch(r"[0-9a-fA-F]{128}",entry["sha512"])
    assert entry.get("source","").startswith("https://") and entry.get("checksum_source","").startswith("https://"), "Record trusted provenance"
    p=directory/name
    with p.open("rb") as f:
        digest=hashlib.file_digest(f,"sha512").hexdigest()
    assert digest==entry["sha512"].lower(), "Archive checksum mismatch"
    # Python's data filter rejects unsafe archive paths, special files and escaping links.
    # Runtime overlay must not replace unversioned SDK host files.
    with tarfile.open(p) as archive:
        if kind=="sdk":
            archive.extractall(root,filter="data")
        else:
            members=[m for m in archive.getmembers() if not (root/m.name).exists() or m.isdir()]
            archive.extractall(root,members=members,filter="data")
dotnet=str(root/"dotnet")
sdks=subprocess.check_output([dotnet,"--list-sdks"],text=True)
runtimes=subprocess.check_output([dotnet,"--list-runtimes"],text=True)
assert [x.split()[0] for x in sdks.splitlines()] == [spec["sdk"]], sdks
for framework in ("Microsoft.NETCore.App","Microsoft.AspNetCore.App"):
    assert any(x.split()[:2]==[framework,spec["runtime"]] for x in runtimes.splitlines()), runtimes
(root/"toolchain-lock.json").write_text(json.dumps(lock,indent=2)+"\n")
(root/"inventory.txt").write_text(sdks+runtimes)
print(sdks+runtimes)

