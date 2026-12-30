import json
import sys
from pathlib import Path
from subprocess import check_output, run
from tempfile import TemporaryDirectory
from xml.etree import ElementTree

version = ElementTree.parse("NIF.NET/NIF.NET.csproj").findtext(".//PackageVersion")
project = Path("tests/Consumer/Consumer.csproj").resolve()
artifacts = Path("artifacts").resolve()


def consume(target="net8.0", baseline=False, benchmark=False):
    # Isolate both dependencies and outputs even when the candidate is also 1.0.2.
    with TemporaryDirectory() as temp:
        # Select the SDK with matching offline targeting packs.
        major = target.removeprefix("net").split(".")[0]
        sdk = {"version": f"{major}.0.100", "rollForward": "latestFeature"}
        Path(temp, "global.json").write_text(json.dumps({"sdk": sdk}))
        package = "1.0.2" if baseline else version
        source = "https://api.nuget.org/v3/index.json" if baseline else str(artifacts)
        props = [f"-p:NifVersion={package}", f"-p:RestorePackagesPath={temp}/packages",
                 f"-p:TargetFramework={target}", f"-p:ArtifactsPath={temp}/build"]
        if not baseline:
            props.append("-p:DefineConstants=CANDIDATE")
        run(["dotnet", "restore", project, "--source", source,
             "-p:NuGetAudit=false", *props], cwd=temp, check=True)
        run(["dotnet", "build", project, "-c", "Release", "--no-restore", *props],
            cwd=temp, check=True)
        dll, = Path(temp, "build", "bin").rglob("Consumer.dll")
        return check_output(["dotnet", str(dll), *(["benchmark"] if benchmark else [])],
                            text=True)


mode = sys.argv[1] if len(sys.argv) > 1 else "net8.0"
if mode == "regression":
    previous = consume(baseline=True)
    current = consume()
    if previous != current:
        raise SystemExit(f"1.0.2 results:\n{previous}Candidate results:\n{current}")
elif mode == "benchmark":
    rows = consume(benchmark=True)
    if len(rows.splitlines()) != 8:
        raise SystemExit("Incomplete measurements")
    (artifacts / "benchmark.csv").write_text("identifier,ns_per_call,bytes_per_call\n" + rows)
else:
    print(consume(mode))
