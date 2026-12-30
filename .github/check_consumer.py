from pathlib import Path
from subprocess import run
from tempfile import TemporaryDirectory
from xml.etree import ElementTree

version = ElementTree.parse("NIF.NET/NIF.NET.csproj").findtext(".//PackageVersion")
project = "tests/Consumer/Consumer.csproj"
with TemporaryDirectory() as cache:
    # An empty cache prevents an older build with the same version from passing.
    properties = [f"-p:NifVersion={version}", f"-p:RestorePackagesPath={cache}"]
    run(["dotnet", "restore", project, "--source", str(Path("artifacts").resolve()),
         "-p:NuGetAudit=false", *properties], check=True)
    run(["dotnet", "run", "--project", project, "-c", "Release", "--no-restore",
         *properties], check=True)
