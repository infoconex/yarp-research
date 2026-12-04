"""Reusable package preparation helpers; not invoked by infrastructure smoke.
Call only under an accepted experiment amendment/resumption.
"""
import hashlib, json, pathlib, subprocess, sys
LOCK=json.loads(pathlib.Path("/opt/lab/inputs.json").read_text())
def hash_file(p):
    with p.open("rb") as f: return hashlib.file_digest(f,"sha256").hexdigest()
def acquire_source(lane, destination):
    """Fetch exact upstream commit into a new empty location; never reset existing work."""
    if lane not in LOCK["upstream"]: raise ValueError("stable or main required")
    dest=pathlib.Path(destination)
    dest.mkdir(parents=True,exist_ok=False)
    sha=LOCK["upstream"][lane]
    def git(*args):
        return subprocess.check_output(["git","-C",str(dest),*args],text=True).strip()
    git("init"); git("remote","add","origin","https://github.com/dotnet/yarp.git")
    git("-c","protocol.file.allow=never","fetch","--depth=1","--no-tags","origin",sha)
    git("checkout","--detach","FETCH_HEAD")
    if git("rev-parse","HEAD")!=sha or git("status","--porcelain"):
        raise RuntimeError("wrong or dirty pinned checkout")
    print(json.dumps({"commit":sha,"NuGet.config_sha256":hash_file(dest/"NuGet.config")},indent=2))
def dependency_evidence(workspace,output):
    """Capture actual resolved graph and lock-file hashes; not an independent trust/lock validator."""
    root=pathlib.Path(workspace)
    paths=sorted(p for p in root.rglob("*") if p.is_file() and p.name in ("project.assets.json","packages.lock.json","NuGet.config"))
    if not any(p.name=="project.assets.json" for p in paths):
        raise RuntimeError("no actual restored project assets")
    records=[]
    for p in paths:
        entry={"path":p.relative_to(root).as_posix(),"sha256":hash_file(p)}
        if p.name=="project.assets.json":
            doc=json.loads(p.read_text())
            entry["libraries"]={k:{"type":v.get("type"),"sha512":v.get("sha512")} for k,v in sorted(doc.get("libraries",{}).items())}
        records.append(entry)
    pathlib.Path(output).write_text(json.dumps(records,indent=2)+"\n")
if __name__=="__main__":
    if len(sys.argv)!=4: raise SystemExit("source_inputs.py acquire stable|main DEST or graph WORKSPACE OUTPUT")
    if sys.argv[1]=="acquire": acquire_source(*sys.argv[2:])
    elif sys.argv[1]=="graph": dependency_evidence(*sys.argv[2:])
    else: raise SystemExit("unknown command")
