"""Confirm the published version is available to consumers before announcing it."""
import json
import os
import time
from http.client import IncompleteRead
from io import BytesIO
from urllib.request import urlopen
from zipfile import BadZipFile

from check_release import INDEX, check_identity, stable


def wait_for_package(version, attempts=90):
    stable(version)
    url = f"{INDEX.rsplit('/', 1)[0]}/{version}/nif.net.{version}.nupkg"
    for attempt in range(1, attempts + 1):
        try:
            with urlopen(INDEX, timeout=20) as response:
                versions = json.load(response)["versions"]
            if version in versions:
                with urlopen(url, timeout=30) as response:
                    check_identity(BytesIO(response.read()), version)
                print(f"NIF.NET {version} is publicly available.")
                return
            print(f"NIF.NET {version} is not indexed yet ({attempt}/{attempts}).")
        except (OSError, IncompleteRead, BadZipFile, json.JSONDecodeError) as error:
            print(f"NuGet request failed ({attempt}/{attempts}): {error}")
        if attempt < attempts:
            time.sleep(60)
    raise TimeoutError(f"Could not verify NIF.NET {version}. Retry the availability job.")


if __name__ == "__main__":
    wait_for_package(os.environ["GITHUB_REF_NAME"].removeprefix("v"))
