"""Allow only a new stable version of the existing NIF.NET package."""
import json
import os
import re
from pathlib import Path
from urllib.request import urlopen
from xml.etree import ElementTree
from zipfile import ZipFile

INDEX = "https://api.nuget.org/v3-flatcontainer/nif.net/index.json"


def stable(version):
    if not re.fullmatch(r"(?:0|[1-9][0-9]*)(?:\.(?:0|[1-9][0-9]*)){2}", version):
        raise ValueError(f"Expected a stable major.minor.patch version, got {version}")
    return tuple(map(int, version.split(".")))


def validate(folder, tag, version, published):
    target = stable(version)
    if tag != f"v{version}":
        raise ValueError("Tag does not match PackageVersion")
    previous = [stable(v) for v in published if "-" not in v]
    if not previous or target <= max(previous):
        raise ValueError("Expected an existing NIF.NET package and a newer version")
    package = folder / f"NIF.NET.{version}.nupkg"
    if list(folder.glob("*.nupkg")) != [package]:
        raise ValueError("Expected exactly one NIF.NET package matching the tag")
    check_identity(package, version)


def check_identity(package, version):
    with ZipFile(package) as archive:
        manifest, = [name for name in archive.namelist() if name.endswith(".nuspec")]
        root = ElementTree.fromstring(archive.read(manifest))
        if (root.findtext("{*}metadata/{*}id") != "NIF.NET" or
                root.findtext("{*}metadata/{*}version") != version):
            raise ValueError("Unexpected NuGet package ID or version")


if __name__ == "__main__":
    version = ElementTree.parse("NIF.NET/NIF.NET.csproj").findtext(".//PackageVersion")
    with urlopen(INDEX, timeout=30) as response:
        validate(Path("release"), os.environ["GITHUB_REF_NAME"], version,
                 json.load(response)["versions"])
