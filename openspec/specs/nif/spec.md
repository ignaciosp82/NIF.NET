# NIF.NET acceptance contract

Validation covers syntax and checksum only. It cannot establish assignment,
ownership or registration with the Spanish tax authority. Support for K, L and M
is limited to the seven-digit body. Alphanumeric bodies are outside this scope.

## Requirements

### Requirement: NIF-001 Select the identifier type

IsValid SHALL accept a supported identifier automatically or when its type matches.

#### Scenario: NIF-001-01 Automatic detection
- **WHEN** callers omit the type for 12345678Z, X1234567L or A87692000
- **THEN** all three return true

#### Scenario: NIF-001-02 Restrict validation to the requested type
- **WHEN** the same inputs are checked against each NIFType
- **THEN** only NaturalPerson, Foreigner and LegalPerson respectively return true
- **AND** an undefined type such as 999 returns false

### Requirement: NIF-002 Package the library

The Release package SHALL provide the declared library and documentation.

#### Scenario: NIF-002-01 Inspect the package
- **WHEN** CI opens artifacts/NIF.NET.{PackageVersion}.nupkg
- **THEN** lib/netstandard2.1/NIF.NET.dll, README.md and LICENSE exist and are nonempty

### Requirement: NIF-003 Handle untrusted text

Both overloads SHALL require exactly nine characters and use invariant uppercase.

#### Scenario: NIF-003-01 Reject malformed input without exceptions
- **WHEN** input is null, empty, padded, truncated or contains separators, a newline or non-ASCII digits
- **THEN** validation returns false without trimming or extracting a valid suffix

#### Scenario: NIF-003-02 Preserve results across cultures
- **WHEN** the current culture is tr-TR and the input is n0000005i
- **THEN** both automatic and LegalPerson validation accept the lowercase control letter

### Requirement: NIF-004 Check DNI letters

A DNI SHALL contain eight ASCII digits followed by the letter at the zero-based
index given by the number modulo 23 in TRWAGMYFPDXBNJZSQVHLCKE.

#### Scenario: NIF-004-01 Cover every remainder and boundary
- **WHEN** numbers 0 through 22 are padded to eight digits
- **THEN** the matching letter passes and the next letter cyclically fails
- **AND** 00000023T and 99999999R pass

### Requirement: NIF-005 Check NIE prefixes

A NIE SHALL use X, Y or Z followed by seven ASCII digits and a DNI control letter.
The numeric equivalents of the prefixes are 0, 1 and 2 respectively.

#### Scenario: NIF-005-01 Distinguish identical numeric bodies
- **WHEN** the seven digits are 1234567
- **THEN** X1234567L, Y1234567X and Z1234567R pass
- **AND** X1234567X, Y1234567R and Z1234567L fail

### Requirement: NIF-006 Check entity controls

An entity identifier SHALL contain a supported prefix, seven ASCII digits and
a control character. Double digits in positions 1, 3, 5 and 7 of the numeric
body and sum the decimal digits of the products with the unchanged even positions.
The control is the distance to the next multiple of ten, zero for an exact
multiple. Its letter is indexed from zero in JABCDEFGHI.

#### Scenario: NIF-006-01 Enforce the control representation for every prefix
- **WHEN** the numeric body is 1234567 (control 4 or D) or 0000000 (0 or J)
- **THEN** ABEH accept only the digit, PQRSWN only the letter and CDFGJUV either
- **AND** 5 and E fail for body 1234567 regardless of prefix

### Requirement: NIF-009 Reject mutated identifiers

The validator SHALL distinguish generated DNI values from corrupted inputs.

#### Scenario: NIF-009-01 Reject mutated identifiers
- **WHEN** 1,000 eight-digit bodies are generated with seed 102
- **THEN** the correct letter passes, while a shifted letter and a non-ASCII substitution fail

### Requirement: NIF-012 Share one validator

A validator instance SHALL produce consistent results across callers.

#### Scenario: NIF-012-01 Share one validator
- **WHEN** 6,000 parallel iterations mix valid and invalid DNI, NIE and entity identifiers
- **THEN** both overloads return the expected result for every iteration

### Requirement: NIF-013 Preserve the public interface

INIFValidator SHALL retain both Boolean overloads and stable type values.

#### Scenario: NIF-013-01 Preserve the public interface
- **WHEN** a caller binds both overloads to delegates
- **THEN** both accept a valid DNI and NaturalPerson, LegalPerson and Foreigner retain values 0, 1 and 2

### Requirement: NIF-014 Install the Release artifact

A .NET 8 application SHALL consume the exact package version using only the local feed.

#### Scenario: NIF-014-01 Install the Release artifact
- **WHEN** a consumer restores with an empty package cache and no project reference
- **THEN** it builds and runs, accepts one example per type and rejects an overlong DNI

### Requirement: NIF-010 Support .NET 10 consumers

The same package SHALL work on .NET 8 (NIF-014) and .NET 10.

#### Scenario: NIF-010-01 Support .NET 10 consumers
- **WHEN** the isolated consumer targets net10.0
- **THEN** the sample validates DNI, NIE and entity identifiers and rejects malformed input

### Requirement: NIF-011 Measure validation costs

Release verification SHALL record elapsed time and managed allocations per call.

#### Scenario: NIF-011-01 Measure validation costs
- **WHEN** the .NET 8 consumer measures 100,000 calls after 10,000 warm-up calls per input
- **THEN** the CSV contains eight measurements and all calls give consistent results. Timings are diagnostic and have no pass threshold

### Requirement: NIF-015 Compare published behavior

The candidate SHALL preserve results for the fixed 1.0.2 consumer corpus.

#### Scenario: NIF-015-01 Compare published behavior
- **WHEN** the same application runs against NuGet.org version 1.0.2 and the local package with independent caches
- **THEN** all eight inputs yield identical results for automatic validation and each original type

### Requirement: NIF-007 Recognize numeric K, L and M identifiers

SpecialPerson SHALL use the seven ASCII digits after K, L or M for the DNI checksum.

#### Scenario: NIF-007-01 Recognize numeric K, L and M identifiers
- **WHEN** the body is 1234567
- **THEN** all three prefixes accept L, reject an incorrect letter and remain distinct from DNI, NIE and entity types

### Requirement: NIF-008 Enforce the supported identifier structures

The validator SHALL distinguish the entity prefix set from the numeric subset
of special personal identifiers. The sources below describe structure. They
do not establish the checksum algorithms or confirm issuance.

| Reference | Rule and implementation scope |
| --- | --- |
| [Orden EHA/451/2008, articles 2–5](https://www.boe.es/buscar/act.php?id=BOE-A-2008-3580) · [reviewed copy](https://github.com/leyabierta/leyes/blob/797f8a6889954ad3902acf0f6b41bc91c2b228ac/es/BOE-A-2008-3580.md) | One prefix, seven digits and one control character. Article 3 lists Spanish entities, article 4 assigns N to foreign entities and article 5 assigns W to permanent establishments. |
| [RD 1065/2007, articles 19–20](https://www.boe.es/buscar/act.php?id=BOE-A-2007-15984) · [reviewed copy](https://github.com/leyabierta/leyes/blob/797f8a6889954ad3902acf0f6b41bc91c2b228ac/es/BOE-A-2007-15984.md) | K and L under article 19 and M under article 20 allow seven alphanumeric characters and an alphabetic check character. Only numeric bodies have checksum support here. |

#### Scenario: NIF-008-01 Classify every entity prefix
- **WHEN** each letter A through Z precedes 1234567 with control 4 or D
- **THEN** only ABCDEFGHJPQRSUV, N and W accept at least one representation as LegalPerson
- **AND** replacing any body digit with A fails for both representations

#### Scenario: NIF-008-02 Limit special identifiers to supported checksums
- **WHEN** K, L or M precedes 1234567
- **THEN** L is accepted as the control and a numeric control is rejected
- **AND** replacing any body digit with A returns false because that format is unsupported

### Requirement: NIF-016 Check external reference examples

The validator SHALL reproduce the compact examples in the [python-stdnum NIF documentation](https://github.com/arthurdejong/python-stdnum/blob/master/stdnum/es/nif.py). This is an interoperability check.

#### Scenario: NIF-016-01 Check external reference examples
- **WHEN** the documented DNI, NIE, entity and M identifiers are supplied without separators
- **THEN** 54362315K, X5253868R, B64717838 and M1234567L pass while B64717839 fails

### Requirement: NIF-017 Measure test effectiveness

The Release pipeline SHALL measure structural coverage and test sensitivity
to mutations. Restore the pinned tool with `dotnet tool restore` before verification.

#### Scenario: NIF-017-01 Cover lines and branches
- **WHEN** Coverlet collects coverage from the Release suite
- **THEN** all instrumented lines and branches are covered, with nonzero totals

#### Scenario: NIF-017-02 Detect mutations
- **WHEN** Stryker.NET mutates the library
- **THEN** at least one mutant is evaluated and tests kill at least 95% of eligible mutants
- **AND** ignored and uncompilable mutants are excluded while timeouts receive no credit

### Requirement: NIF-018 Detect valid compact identifiers

GetNIFType SHALL return the matching type only after validation.

#### Scenario: NIF-018-01 Detect valid compact identifiers
- **WHEN** the input is null, malformed or has an invalid control
- **THEN** the result is null. Valid DNI, NIE, entity and special identifiers return their specific types

### Requirement: NIF-019 Calculate control characters

CalculateControlCharacter SHALL accept exactly eight supported body characters, preserving leading zeros. Invalid bodies return null.

#### Scenario: NIF-019-01 Calculate control characters
- **WHEN** C1234567 is supplied
- **THEN** the default result is 4 and preferLetter selects D. Mandatory controls are unchanged by this option

### Requirement: NIF-020 Normalize only on request

Normalize SHALL remove ASCII spaces, periods and hyphens, uppercase invariantly and preserve null.

#### Scenario: NIF-020-01 Normalize only on request
- **WHEN** the user enters 12.345.678-z
- **THEN** the compact result is 12345678Z, normalization is idempotent and strict validation still rejects the original input

### Requirement: NIF-021 Explain missing and malformed inputs

Validate SHALL distinguish missing input, incorrect length and unsupported bodies in that order.

#### Scenario: NIF-021-01 Explain missing and malformed inputs
- **WHEN** the input is null, empty, not nine characters long or has an invalid body
- **THEN** the corresponding error is returned without a type or suggested control

### Requirement: NIF-022 Suggest control corrections

An incorrect control SHALL preserve the detected type and offer a valid replacement.

#### Scenario: NIF-022-01 Suggest control corrections
- **WHEN** the body accepts both digit and letter controls
- **THEN** a letter input receives a letter suggestion and a digit input receives a digit suggestion

### Requirement: NIF-023 Respect the requested type

A type mismatch SHALL take precedence over a wrong control.

#### Scenario: NIF-023-01 Respect the requested type
- **WHEN** the caller supplies an incompatible or undefined type
- **THEN** the result reports TypeMismatch with the actual type and no suggested control

### Requirement: NIF-024 Respect custom validation policy

Validate SHALL honor additional restrictions from INIFValidator implementations after structural and checksum validation.

#### Scenario: NIF-024-01 Respect custom validation policy
- **WHEN** the corresponding IsValid overload rejects an otherwise valid identifier
- **THEN** the error is RejectedByValidator
