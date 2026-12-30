# VeriTrellis report: NIF.NET

- Revision: 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f
- Requirements: 15 (FAILED 0, NEEDS_REVIEW 0, PARTIALLY_VERIFIED 0, VERIFIED 15)
- Criteria: FAILED 0, PENDING 0, VERIFIED 17
- Automated criteria with mapped tests: 17 of 17
- Manual criteria: 0
- Current test outcomes: ERROR 0, FAILED 0, PASSED 17, SKIPPED 0, TIMEOUT 0
- Evidence records: 17 automated, 0 manual
- Latest evidence: 2026-12-30T10:52:09.438Z

## Requirements and evidence

### NIF-001 Select the identifier type

VERIFIED · openspec/specs/nif/spec.md:9

IsValid SHALL accept a supported identifier automatically or when its type matches.

#### NIF-001-01 Automatic detection

VERIFIED · openspec/specs/nif/spec.md:13

- &#42;&#42;WHEN&#42;&#42; callers omit the type for 12345678Z, X1234567L or A87692000 - &#42;&#42;THEN&#42;&#42; all three return true

- VERIFIED validation

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-1"></a>1 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | validation | validation | 2026-12-30T10:51:28.625Z | 2916 | 0 |

#### NIF-001-02 Restrict validation to the requested type

VERIFIED · openspec/specs/nif/spec.md:17

- &#42;&#42;WHEN&#42;&#42; the same inputs are checked against each NIFType - &#42;&#42;THEN&#42;&#42; only NaturalPerson, Foreigner and LegalPerson respectively return true - &#42;&#42;AND&#42;&#42; an undefined type such as 999 returns false

- VERIFIED TypeSelection

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-2"></a>2 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | TypeSelection | TypeSelection | 2026-12-30T10:51:30.184Z | 1534 | 0 |

### NIF-002 Package the library

VERIFIED · openspec/specs/nif/spec.md:22

The Release package SHALL provide the declared library and documentation.

#### NIF-002-01 Inspect the package

VERIFIED · openspec/specs/nif/spec.md:26

- &#42;&#42;WHEN&#42;&#42; CI opens artifacts/NIF.NET.{PackageVersion}.nupkg - &#42;&#42;THEN&#42;&#42; lib/netstandard2.1/NIF.NET.dll, README.md and LICENSE exist and are nonempty

- VERIFIED package

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-3"></a>3 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | package | package | 2026-12-30T10:51:30.250Z | 34 | 0 |

### NIF-003 Handle untrusted text

VERIFIED · openspec/specs/nif/spec.md:30

Both overloads SHALL require exactly nine characters and use invariant uppercase.

#### NIF-003-01 Reject malformed input without exceptions

VERIFIED · openspec/specs/nif/spec.md:34

- &#42;&#42;WHEN&#42;&#42; input is null, empty, padded, truncated or contains separators, a newline or non-ASCII digits - &#42;&#42;THEN&#42;&#42; validation returns false without trimming or extracting a valid suffix

- VERIFIED IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-4"></a>4 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes | IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes | 2026-12-30T10:51:31.790Z | 1516 | 0 |

#### NIF-003-02 Preserve results across cultures

VERIFIED · openspec/specs/nif/spec.md:38

- &#42;&#42;WHEN&#42;&#42; the current culture is tr-TR and the input is n0000005i - &#42;&#42;THEN&#42;&#42; both automatic and LegalPerson validation accept the lowercase control letter

- VERIFIED IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-5"></a>5 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent | IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent | 2026-12-30T10:51:33.313Z | 1497 | 0 |

### NIF-004 Check DNI letters

VERIFIED · openspec/specs/nif/spec.md:42

A DNI SHALL contain eight ASCII digits followed by the letter at the zero-based index given by the number modulo 23 in TRWAGMYFPDXBNJZSQVHLCKE.

#### NIF-004-01 Cover every remainder and boundary

VERIFIED · openspec/specs/nif/spec.md:47

- &#42;&#42;WHEN&#42;&#42; numbers 0 through 22 are padded to eight digits - &#42;&#42;THEN&#42;&#42; the matching letter passes and the next letter cyclically fails - &#42;&#42;AND&#42;&#42; 00000023T and 99999999R pass

- VERIFIED DniRemainders

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-6"></a>6 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | DniRemainders | DniRemainders | 2026-12-30T10:51:34.857Z | 1520 | 0 |

### NIF-005 Check NIE prefixes

VERIFIED · openspec/specs/nif/spec.md:52

A NIE SHALL use X, Y or Z followed by seven ASCII digits and a DNI control letter. The numeric equivalents of the prefixes are 0, 1 and 2 respectively.

#### NIF-005-01 Distinguish identical numeric bodies

VERIFIED · openspec/specs/nif/spec.md:57

- &#42;&#42;WHEN&#42;&#42; the seven digits are 1234567 - &#42;&#42;THEN&#42;&#42; X1234567L, Y1234567X and Z1234567R pass - &#42;&#42;AND&#42;&#42; X1234567X, Y1234567R and Z1234567L fail

- VERIFIED NiePrefixes

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-7"></a>7 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | NiePrefixes | NiePrefixes | 2026-12-30T10:51:36.403Z | 1522 | 0 |

### NIF-006 Check entity controls

VERIFIED · openspec/specs/nif/spec.md:62

An entity identifier SHALL contain a supported prefix, seven ASCII digits and a control character. Double digits in positions 1, 3, 5 and 7 of the numeric body and sum the decimal digits of the products with the unchanged even positions. The control is the distance to the next multiple of ten, zero for an exact multiple. Its letter is indexed from zero in JABCDEFGHI.

#### NIF-006-01 Enforce the control representation for every prefix

VERIFIED · openspec/specs/nif/spec.md:70

- &#42;&#42;WHEN&#42;&#42; the numeric body is 1234567 (control 4 or D) or 0000000 (0 or J) - &#42;&#42;THEN&#42;&#42; ABEH accept only the digit, PQRSWN only the letter and CDFGJUV either - &#42;&#42;AND&#42;&#42; 5 and E fail for body 1234567 regardless of prefix

- VERIFIED EntityControls

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-8"></a>8 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | EntityControls | EntityControls | 2026-12-30T10:51:38.363Z | 1524 | 0 |

### NIF-009 Reject mutated identifiers

VERIFIED · openspec/specs/nif/spec.md:75

The validator SHALL distinguish generated DNI values from corrupted inputs.

#### NIF-009-01 Reject mutated identifiers

VERIFIED · openspec/specs/nif/spec.md:79

- &#42;&#42;WHEN&#42;&#42; 1,000 eight-digit bodies are generated with seed 102 - &#42;&#42;THEN&#42;&#42; the correct letter passes, while a shifted letter and a non-ASCII substitution fail

- VERIFIED GeneratedIdentifiers

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-9"></a>9 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | GeneratedIdentifiers | GeneratedIdentifiers | 2026-12-30T10:51:39.921Z | 1534 | 0 |

### NIF-012 Share one validator

VERIFIED · openspec/specs/nif/spec.md:83

A validator instance SHALL produce consistent results across callers.

#### NIF-012-01 Share one validator

VERIFIED · openspec/specs/nif/spec.md:87

- &#42;&#42;WHEN&#42;&#42; 6,000 parallel iterations mix valid and invalid DNI, NIE and entity identifiers - &#42;&#42;THEN&#42;&#42; both overloads return the expected result for every iteration

- VERIFIED ConcurrentCalls

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-10"></a>10 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | ConcurrentCalls | ConcurrentCalls | 2026-12-30T10:51:41.443Z | 1496 | 0 |

### NIF-013 Preserve the public interface

VERIFIED · openspec/specs/nif/spec.md:91

INIFValidator SHALL retain both Boolean overloads and stable type values.

#### NIF-013-01 Preserve the public interface

VERIFIED · openspec/specs/nif/spec.md:95

- &#42;&#42;WHEN&#42;&#42; a caller binds both overloads to delegates - &#42;&#42;THEN&#42;&#42; both accept a valid DNI and NaturalPerson, LegalPerson and Foreigner retain values 0, 1 and 2

- VERIFIED PublicContract

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-11"></a>11 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | PublicContract | PublicContract | 2026-12-30T10:51:42.965Z | 1498 | 0 |

### NIF-014 Install the Release artifact

VERIFIED · openspec/specs/nif/spec.md:99

A .NET 8 application SHALL consume the exact package version using only the local feed.

#### NIF-014-01 Install the Release artifact

VERIFIED · openspec/specs/nif/spec.md:103

- &#42;&#42;WHEN&#42;&#42; a consumer restores with an empty package cache and no project reference - &#42;&#42;THEN&#42;&#42; it builds and runs, accepts one example per type and rejects an overlong DNI

- VERIFIED consumer

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-12"></a>12 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | consumer | consumer | 2026-12-30T10:51:50.690Z | 7694 | 0 |

### NIF-010 Support .NET 10 consumers

VERIFIED · openspec/specs/nif/spec.md:107

The same package SHALL work on .NET 8 (NIF-014) and .NET 10.

#### NIF-010-01 Support .NET 10 consumers

VERIFIED · openspec/specs/nif/spec.md:111

- &#42;&#42;WHEN&#42;&#42; the isolated consumer targets net10.0 - &#42;&#42;THEN&#42;&#42; the sample validates DNI, NIE and entity identifiers and rejects malformed input

- VERIFIED net10

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-13"></a>13 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | net10 | net10 | 2026-12-30T10:51:59.301Z | 8578 | 0 |

### NIF-011 Measure validation costs

VERIFIED · openspec/specs/nif/spec.md:115

Release verification SHALL record elapsed time and managed allocations per call.

#### NIF-011-01 Measure validation costs

VERIFIED · openspec/specs/nif/spec.md:119

- &#42;&#42;WHEN&#42;&#42; the .NET 8 consumer measures 100,000 calls after 10,000 warm-up calls per input - &#42;&#42;THEN&#42;&#42; the CSV contains eight measurements and all calls give consistent results. Timings are diagnostic and have no pass threshold

- VERIFIED benchmark

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-14"></a>14 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | benchmark | benchmark | 2026-12-30T10:52:01.687Z | 2354 | 0 |

### NIF-015 Compare published behavior

VERIFIED · openspec/specs/nif/spec.md:123

The candidate SHALL preserve results for the fixed 1.0.2 consumer corpus.

#### NIF-015-01 Compare published behavior

VERIFIED · openspec/specs/nif/spec.md:127

- &#42;&#42;WHEN&#42;&#42; the same application runs against NuGet.org version 1.0.2 and the local package with independent caches - &#42;&#42;THEN&#42;&#42; all eight inputs yield identical results for automatic validation and each original type

- VERIFIED regression

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-15"></a>15 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | regression | regression | 2026-12-30T10:52:06.353Z | 4634 | 0 |

### NIF-007 Recognize numeric K, L and M identifiers

VERIFIED · openspec/specs/nif/spec.md:131

SpecialPerson SHALL use the seven ASCII digits after K, L or M for the DNI checksum.

#### NIF-007-01 Recognize numeric K, L and M identifiers

VERIFIED · openspec/specs/nif/spec.md:135

- &#42;&#42;WHEN&#42;&#42; the body is 1234567 - &#42;&#42;THEN&#42;&#42; all three prefixes accept L, reject an incorrect letter and remain distinct from DNI, NIE and entity types

- VERIFIED SpecialIdentifiers

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-16"></a>16 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | SpecialIdentifiers | SpecialIdentifiers | 2026-12-30T10:52:07.895Z | 1516 | 0 |

### NIF-016 Check external reference examples

VERIFIED · openspec/specs/nif/spec.md:139

The validator SHALL reproduce the compact examples in the &#91;python-stdnum NIF documentation&#93;(https://github.com/arthurdejong/python-stdnum/blob/master/stdnum/es/nif.py). This is an interoperability check. Regulatory review against RD 1065/2007 articles 19–20 and Orden EHA/451/2008 remains pending.

#### NIF-016-01 Check external reference examples

VERIFIED · openspec/specs/nif/spec.md:143

- &#42;&#42;WHEN&#42;&#42; the documented DNI, NIE, entity and M identifiers are supplied without separators - &#42;&#42;THEN&#42;&#42; 54362315K, X5253868R, B64717838 and M1234567L pass while B64717839 fails

- VERIFIED ReferenceExamples

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-17"></a>17 | Current | PASSED | 63be9ba69aebcc2f6648f585bcbd5f54cd018e3f | ReferenceExamples | ReferenceExamples | 2026-12-30T10:52:09.438Z | 1518 | 0 |

## Regression comparison

Comparison unavailable: cannot resolve base revision "HEAD^": exit status 128: Needed a single revision; this is a shallow clone, so fetch the full history first (fetch-depth: 0 in actions/checkout, or git fetch --unshallow)
