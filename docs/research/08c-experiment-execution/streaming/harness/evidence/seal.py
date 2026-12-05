"""Bounded evidence sealing and verification primitives; no CLI and no run.

The controller must supply a complete reviewed evidence inventory, ensure all
writers stopped and redact private paths/keys before sealing. This module does
not infer that an experiment passed from a valid archive.
"""
import hashlib
import json
from pathlib import Path, PurePosixPath
import re
import zipfile

RAW_LIMIT=2*1024**3
ZIP_LIMIT=200*1024**2
ALLOWED={".json",".jsonl",".csv",".log",".txt",".xml",".tsv",".md"}
REQUIRED={"manifest.json","cases.csv","assertions.csv","requests.csv","events.jsonl","metrics.csv","ledger.csv"}

def require(value,why):
    if not value:
        raise RuntimeError(why)

def digest(path):
    with path.open("rb") as f:
        return hashlib.file_digest(f,"sha256").hexdigest()

def safe_name(name):
    p=PurePosixPath(name)
    return (name==p.as_posix() and not p.is_absolute() and ".." not in p.parts and
            bool(p.parts) and all(re.fullmatch(r"[A-Za-z0-9_.-]+",part) for part in p.parts) and
            p.suffix in ALLOWED and not any(part.lower() in {"keys","certs","secrets","payloads"} for part in p.parts))

def inventory(root, expected, raw_limit=RAW_LIMIT):
    require(root.is_dir() and not root.is_symlink(),"invalid evidence root")
    expected=set(expected)
    require(REQUIRED<=expected and all(safe_name(x) for x in expected),"invalid evidence inventory")
    actual={}
    total=0
    for p in sorted(root.rglob("*")):
        require(not p.is_symlink(),"symlink evidence rejected")
        if p.is_dir(): continue
        require(p.is_file(),"nonregular evidence rejected")
        name=p.relative_to(root).as_posix()
        require(name in expected,"unexpected evidence file: "+name)
        size=p.stat().st_size
        total+=size
        require(total<=raw_limit,"raw evidence limit exceeded")
        actual[name]={"bytes":size,"sha256":digest(p)}
    require(set(actual)==expected,"required evidence missing")
    return actual

def write_sums(root, entries, raw_limit=RAW_LIMIT):
    text="".join(x["sha256"]+"  "+name+"\n" for name,x in sorted(entries.items()))
    data=text.encode("utf-8")
    require(sum(x["bytes"] for x in entries.values())+len(data)<=raw_limit,"checksum list exceeds raw cap")
    with (root/"SHA256SUMS").open("xb") as out: out.write(data)
    return hashlib.sha256(data).hexdigest()

def verify_zip(path,entries,sums_sha256,raw_limit=RAW_LIMIT,zip_limit=ZIP_LIMIT):
    require(path.is_file() and path.stat().st_size<=zip_limit,"ZIP cap or missing archive")
    require(sum(x["bytes"] for x in entries.values())<=raw_limit,"raw cap")
    with zipfile.ZipFile(path,"r") as z:
        names=z.namelist()
        require(len(names)==len(set(names)) and set(names)==set(entries)|{"SHA256SUMS"},"ZIP coverage mismatch")
        total=0
        for info in z.infolist():
            total+=info.file_size
            require(total<=raw_limit,"ZIP expanded size cap")
            if info.filename!="SHA256SUMS":
                require(info.file_size==entries[info.filename]["bytes"],"ZIP file size differs")
            with z.open(info) as source:
                actual=hashlib.file_digest(source,"sha256").hexdigest()
            want=sums_sha256 if info.filename=="SHA256SUMS" else entries[info.filename]["sha256"]
            require(actual==want,"ZIP hash mismatch: "+info.filename)
        require(z.testzip() is None,"ZIP CRC failed")
    return {"zip_bytes":path.stat().st_size,"zip_sha256":digest(path),"files":len(entries)+1,
            "raw_bytes_including_sums":total,"verified":True}

class BoundedZipOutput:
    """Enforce the hard physical ZIP byte ceiling before each write."""
    def __init__(self, stream, limit=ZIP_LIMIT):
        self.stream=stream
        self.limit=limit
    def write(self, data):
        require(self.stream.tell()+len(data)<=self.limit,"ZIP hard cap")
        return self.stream.write(data)
    def tell(self): return self.stream.tell()
    def seek(self, offset, whence=0):
        result=self.stream.seek(offset,whence)
        require(0<=result<=self.limit,"ZIP seek outside cap")
        return result
    def flush(self): return self.stream.flush()
    def seekable(self): return self.stream.seekable()

def seal(root, destination, expected, *, raw_limit=RAW_LIMIT, zip_limit=ZIP_LIMIT):
    require(0<raw_limit<=RAW_LIMIT and 0<zip_limit<=ZIP_LIMIT,"invalid evidence allocation")
    # Destination must not be within evidence tree. A failed .partial is retained.
    require(root.resolve() not in destination.resolve().parents and
            destination.suffix==".zip" and not destination.exists() and not destination.is_symlink(),
            "invalid or existing export destination")
    entries=inventory(root,expected,raw_limit)
    sums=write_sums(root,entries,raw_limit)
    tmp=destination.with_suffix(".zip.partial")
    require(not tmp.exists() and not tmp.is_symlink(),"previous partial archive retained")
    with tmp.open("x+b") as raw:
        with zipfile.ZipFile(BoundedZipOutput(raw,zip_limit),"w",compression=zipfile.ZIP_DEFLATED,
                             compresslevel=6,allowZip64=True) as z:
            for index,name in enumerate(sorted(set(entries)|{"SHA256SUMS"})):
                if index%50==0:print('EVIDENCE_SEAL_PROGRESS',index,flush=True)
                z.write(root/name,arcname=name)
        raw.flush()
    result=verify_zip(tmp,entries,sums,raw_limit,zip_limit)
    # Checksum and CRC verification read the actual archived bytes; no pass inference.
    require(not destination.exists(),"destination appeared during seal")
    tmp.rename(destination)
    return result
