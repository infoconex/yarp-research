"""Container entrypoint for qualification only; never invoke while suspended."""
import os
from pathlib import Path
import sys

# Avoid creating Python bytecode under immutable input trees.
sys.dont_write_bytecode=True
sys.path.insert(0,"/opt/streaming")
from harness.orchestration import prepared,qualify,science_authority,science_trial
from harness.evidence import export

def main():
    release=prepared.read(prepared.ROOT/"harness/release-status.json",4096)
    prepared.require(release["qualification_launch_enabled"] is True
                     and release["science_launch_enabled"] is False,
                     "repository implementation hold; all execution disabled")
    if len(sys.argv)!=2:raise RuntimeError("exact qualification phase required")
    phase=sys.argv[1]
    if phase=="prepare":prepared.prepare()
    elif phase=="admit":
        prepared.cgroup_verify("collector");prepared.admit()
    elif phase=="collector":qualify.run()
    elif phase=="export":
        prepared.cgroup_verify("collector");export.run()
    elif phase=="role":
        run,auth,envelope,marker,binding=prepared.runtime_context()
        trial=prepared.load_trial()
        role=os.environ.get("LAB_ROLE","")
        prepared.require(role in trial["roles"] and role!="collector","wrong qualification role")
        prepared.cgroup_verify(role)
        prepared.isolation()
        dotnet,dll,_=prepared.runtime_identity(run,trial["lane"],binding)
        env=dict(os.environ,DOTNET_ROOT=str(dotnet.parent),DOTNET_ROLL_FORWARD="Disable",DOTNET_CLI_HOME="/tmp")
        os.execve(dotnet,[str(dotnet),str(dll),"qualification-role"],env)
    elif phase in ("science-admit","science-collector","science-role","science-export"):
        prepared.require(release.get("scientific_source_ready") is True,"scientific source hold")
        if phase=="science-admit":science_authority.admit()
        elif phase=="science-collector":science_trial.run()
        elif phase=="science-export":
            from harness.evidence import science_export
            prepared.cgroup_verify("collector");science_export.run()
        else:
            run,auth,approval,binding,marker=science_authority.runtime()
            trial=science_authority.trial()
            role=os.environ.get("LAB_ROLE","")
            prepared.require(role in trial["roles"] and role!="collector","wrong scientific role")
            prepared.cgroup_verify(role);prepared.isolation()
            dotnet,dll,_=prepared.runtime_identity(approval["qualification_run"],trial["lane"],binding)
            env=dict(os.environ,DOTNET_ROOT=str(dotnet.parent),DOTNET_ROLL_FORWARD="Disable",DOTNET_CLI_HOME="/tmp")
            os.execve(dotnet,[str(dotnet),str(dll),"science-role"],env)
    else:raise RuntimeError("unregistered phase disabled")

if __name__=="__main__":
    try:main()
    except BaseException as error:
        print("QUALIFICATION_ENTRY_FAILED "+type(error).__name__+": "+str(error),file=sys.stderr,flush=True)
        raise SystemExit(1)
