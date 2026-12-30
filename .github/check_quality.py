"""Measure the current checkout and keep machine-readable results for CI."""
from collections import Counter
import json
from pathlib import Path
from subprocess import run
import sys
from tempfile import TemporaryDirectory
from xml.etree import ElementTree

artifacts = Path("artifacts").resolve()
artifacts.mkdir(exist_ok=True)


def coverage():
    with TemporaryDirectory() as results:
        run(["dotnet", "test", "NIF.NET.Tests", "-c", "Release", "--no-build",
             "--collect", "XPlat Code Coverage", "--results-directory", results],
            check=True)
        report, = Path(results).rglob("coverage.cobertura.xml")
        (artifacts / report.name).write_bytes(report.read_bytes())
        root = ElementTree.parse(report).getroot()
    for metric in ("lines", "branches"):
        covered = int(root.attrib[f"{metric}-covered"])
        total = int(root.attrib[f"{metric}-valid"])
        print(f"{metric}: {covered}/{total}")
        if total <= 0 or covered != total:
            raise SystemExit(f"Expected complete {metric} coverage")


def mutations():
    output = artifacts / "stryker"
    run(["dotnet", "stryker", "--concurrency", "2", "--reporter", "json",
         "--reporter", "html", "--reporter", "cleartext", "--output", str(output)],
        cwd="NIF.NET.Tests", check=True)
    data = json.loads((output / "reports/mutation-report.json").read_text())
    counts = Counter(m["status"] for f in data["files"].values() for m in f["mutants"])
    print(counts)
    tested = sum(counts.values()) - counts["Ignored"] - counts["CompileError"]
    if tested <= 0 or counts["Killed"] / tested < 0.95:
        raise SystemExit("Expected tests to kill at least 95% of eligible mutants")


if __name__ == "__main__":
    {"coverage": coverage, "mutations": mutations}[sys.argv[1]]()
