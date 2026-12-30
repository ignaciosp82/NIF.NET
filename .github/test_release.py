import unittest
from io import BytesIO
from unittest.mock import patch
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZipFile

from check_release import validate
from wait_nuget import wait_for_package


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

    @patch("wait_nuget.time.sleep")
    @patch("wait_nuget.urlopen")
    def test_delayed_index_and_download(self, fetch, sleep):
        indexed = b'{"versions":["1.0.2"]}'
        fetch.side_effect = [
            BytesIO(b'{"versions":["1.0.1"]}'), BytesIO(indexed), OSError("404"),
            BytesIO(indexed), (self.folder / "NIF.NET.1.0.2.nupkg").open("rb"),
        ]
        wait_for_package("1.0.2", attempts=3)
        self.assertEqual(sleep.call_count, 2)
        self.assertTrue(fetch.call_args.args[0].endswith("/1.0.2/nif.net.1.0.2.nupkg"))

    @patch("wait_nuget.urlopen")
    def test_unavailable_version(self, fetch):
        fetch.return_value = BytesIO(b'{"versions":[]}')
        with self.assertRaises(TimeoutError):
            wait_for_package("1.0.2", attempts=1)

    @patch("wait_nuget.urlopen")
    def test_wrong_download(self, fetch):
        fetch.side_effect = [BytesIO(b'{"versions":["1.0.3"]}'),
                             (self.folder / "NIF.NET.1.0.2.nupkg").open("rb")]
        with self.assertRaises(ValueError):
            wait_for_package("1.0.3", attempts=1)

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
