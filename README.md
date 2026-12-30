# NIF.NET

A validator for spanish NIFs

[![NuGet Version](https://img.shields.io/nuget/v/NIF.NET)](https://www.nuget.org/packages/NIF.NET)

## Usage
```csharp
INIFValidator nifValidator = new NIFValidator();

// Validate any type of NIF
bool isValidNif = nifValidator.IsValid("12345678Z");

// Validate NIF of natural person (DNI)
bool isValidDni = nifValidator.IsValid("12345678Z", NIFType.NaturalPerson);

// Validate NIF of legal person (old CIF)
bool isValidCif = nifValidator.IsValid("N7685328B", NIFType.LegalPerson);

// Validate NIF of foreigner person (NIE)
bool isValidNie = nifValidator.IsValid("X1234567L", NIFType.Foreigner);
```

## CI and NuGet

Pull requests, pushes to main, v-prefixed tags and manual runs
build the Release package using PackageVersion from NIF.NET.csproj.
Download the NIF.NET artifact from GitHub Actions after all VeriTrellis
requirements pass. The verification artifact contains the plan, HTML report
and gate decision. Only version tags trigger publication.

To reproduce the checks on Linux, use .NET 8, Python 3 and VeriTrellis 0.11.1
in a clean Git checkout. Review the commands in veritrellis.toml before approval.

```bash
dotnet restore
dotnet build -c Release --no-restore
dotnet pack NIF.NET -c Release --no-build -o artifacts
vt init
vt requirements import --apply
vt verify --all --dry-run
vt verify --all --approve DIGEST_FROM_PREVIEW
vt gate --policy release.toml
```

See the [acceptance criteria](openspec/specs/nif/spec.md) and their
[test mappings](test-mappings.yaml). The automatic detection check runs the
full suite. Focused checks provide separate evidence for the other validation
criteria. The gate requires every requirement to be verified.

## Updating NIF.NET on NuGet.org

Use the NuGet account that owns [NIF.NET](https://www.nuget.org/packages/NIF.NET).
Create a [Trusted Publishing policy](https://www.nuget.org/account/trustedpublishing)
for owner `ignaciosp82`, repository `NIF.NET`, workflow `publish.yml` and
environment `nuget`. In GitHub, create the `nuget` environment and set its
`NUGET_USER` variable to the NuGet username. Restrict deployments to release
tags and protect tag creation. No persistent API key is needed.

Set PackageVersion in NIF.NET.csproj to a higher stable major.minor.patch
version and merge the change into main. Push the matching tag (for example
`v1.0.2`) on the reviewed main commit when ready to publish. A tag push
starts the release immediately. Pull requests and pushes to main only verify.

The release workflow runs CI, checks main ancestry, compares the tag and
package metadata against the existing NuGet.org listing and publishes the
same verified artifact. An unavailable listing or duplicate version blocks
publication. Previously published versions remain available.
