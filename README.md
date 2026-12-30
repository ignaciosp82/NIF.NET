# NIF.NET

[![NuGet](https://img.shields.io/nuget/v/NIF.NET.svg?cacheSeconds=300)](https://www.nuget.org/packages/NIF.NET)
[![VeriTrellis quality gate](https://raw.githubusercontent.com/ignaciosp82/NIF.NET/veritrellis/badges/gate.svg)](https://github.com/ignaciosp82/NIF.NET/tree/veritrellis)
[![VeriTrellis requirements](https://raw.githubusercontent.com/ignaciosp82/NIF.NET/veritrellis/badges/requirements.svg)](https://github.com/ignaciosp82/NIF.NET/tree/veritrellis)
[![VeriTrellis acceptance criteria](https://raw.githubusercontent.com/ignaciosp82/NIF.NET/veritrellis/badges/criteria.svg)](https://github.com/ignaciosp82/NIF.NET/tree/veritrellis)

[VeriTrellis report](https://github.com/ignaciosp82/NIF.NET/tree/veritrellis)

## Installation

```sh
dotnet add package NIF.NET
```

## Usage

Pass the nine-character identifier without spaces or separators. Letters can be uppercase or lowercase.

```csharp
using NIF.NET;

INIFValidator validator = new NIFValidator();

// Detect the identifier type automatically.
validator.IsValid("12345678Z"); // true
validator.IsValid("12345678B"); // false

// Require a specific type.
validator.IsValid("12345678Z", NIFType.NaturalPerson); // DNI
validator.IsValid("X1234567L", NIFType.Foreigner);     // NIE
validator.IsValid("N7685328B", NIFType.LegalPerson);   // Company NIF
```

From version 1.1.0, use `validator.IsValid("M1234567L", NIFType.SpecialPerson)` for K, L or M followed by seven digits and a control letter.

Validation checks the format and control character. It cannot confirm whether an identifier has been issued.

## Official NIF rules (BOE)

- [Individuals — Real Decreto 1065/2007, articles 19–20](https://www.boe.es/buscar/act.php?id=BOE-A-2007-15984#a19)
- [Companies and other entities — Orden EHA/451/2008, articles 2–5](https://www.boe.es/buscar/act.php?id=BOE-A-2008-3580#a2)
