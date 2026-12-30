import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZipFile

from check_release import validate


class ReleaseTests(unittest.TestCase):
    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.folder = Path(temp.name)
        self.pack()

    def pack(self, name="NIF.NET", version="1.0.2"):
        with ZipFile(self.folder / "NIF.NET.1.0.2.nupkg", "w") as archive:
            archive.writestr("NIF.NET.nuspec", f"<package><metadata><id>{name}</id>"
                             f"<version>{version}</version></metadata></package>")

    def test_update(self):
        validate(self.folder, "v1.0.2", "1.0.2", ["1.0.1"])

    def test_missing_duplicate_or_older(self):
        for versions in ([], ["1.0.2"], ["1.0.10"]):
            with self.subTest(versions=versions), self.assertRaises(ValueError):
                validate(self.folder, "v1.0.2", "1.0.2", versions)

    def test_wrong_tag(self):
        with self.assertRaises(ValueError):
            validate(self.folder, "v1.0.3", "1.0.2", ["1.0.1"])

    def test_renamed_package(self):
        for name, version in (("Other", "1.0.2"), ("NIF.NET", "1.0.3")):
            self.pack(name, version)
            with self.subTest(name=name), self.assertRaises(ValueError):
                validate(self.folder, "v1.0.2", "1.0.2", ["1.0.1"])


if __name__ == "__main__":
    unittest.main()
