from pathlib import Path
from zipfile import ZipFile
from xml.etree import ElementTree

version = ElementTree.parse("NIF.NET/NIF.NET.csproj").findtext(".//PackageVersion")
with ZipFile(f"artifacts/NIF.NET.{version}.nupkg") as package:
    for name in ("lib/netstandard2.1/NIF.NET.dll", "README.md", "LICENSE"):
        if not package.read(name):
            raise SystemExit(f"Empty package entry: {name}")
    if package.read("README.md") != Path("README.md").read_bytes():
        raise SystemExit("The package README differs from the repository README")
