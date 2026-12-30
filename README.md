# NIF.NET

[![NuGet](https://img.shields.io/nuget/v/NIF.NET.svg?cacheSeconds=300)](https://www.nuget.org/packages/NIF.NET)
[![VeriTrellis quality gate](https://raw.githubusercontent.com/ignaciosp82/NIF.NET/veritrellis/badges/gate.svg)](https://ignaciosp82.github.io/NIF.NET/)
[![VeriTrellis requirements](https://raw.githubusercontent.com/ignaciosp82/NIF.NET/veritrellis/badges/requirements.svg)](https://ignaciosp82.github.io/NIF.NET/)
[![VeriTrellis acceptance criteria](https://raw.githubusercontent.com/ignaciosp82/NIF.NET/veritrellis/badges/criteria.svg)](https://ignaciosp82.github.io/NIF.NET/)

[Interactive VeriTrellis report](https://ignaciosp82.github.io/NIF.NET/)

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

## Type, control character and formatting (1.2.0+)

```csharp
var compact = validator.Normalize("12.345.678-z"); // "12345678Z"
validator.GetNIFType(compact);                    // NIFType.NaturalPerson
validator.GetNIFType("12345678B");                // null (invalid control)

validator.CalculateControlCharacter("12345678"); // 'Z'
validator.CalculateControlCharacter("C1234567"); // '4'
validator.CalculateControlCharacter("C1234567", preferLetter: true); // 'D'
```

`Normalize` removes spaces, periods and hyphens and converts letters to uppercase.
It preserves other characters and returns null for null input. Call `IsValid` to check the result.

Pass exactly eight characters without the control to `CalculateControlCharacter`.
Unsupported bodies return null. The letter preference applies only when both controls are valid.

## Detailed validation (2.0.0+)

```csharp
var result = validator.Validate("12345678A");
// IsValid = false, Type = NIFType.NaturalPerson
// Error = NIFValidationError.InvalidControlCharacter
// ExpectedControlCharacter = 'Z'

var typed = validator.Validate("X1234567L", NIFType.NaturalPerson);
// Error = NIFValidationError.TypeMismatch, Type = NIFType.Foreigner
```

`Validate` checks compact input. Call `Normalize` first to accept formatting.
`Type` describes the eight-character body even when the final character is wrong.
For entities with two controls, the suggestion follows the input's letter or digit form.

## Official NIF rules (BOE)

- [Individuals — Real Decreto 1065/2007, articles 19–20](https://www.boe.es/buscar/act.php?id=BOE-A-2007-15984#a19)
- [Companies and other entities — Orden EHA/451/2008, articles 2–5](https://www.boe.es/buscar/act.php?id=BOE-A-2008-3580#a2)
