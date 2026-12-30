# VeriTrellis report: NIF.NET

- Revision: af8b5c3e22b16e2e83b230f5e1947794c9d4188c
- Requirements: 24 (FAILED 0, NEEDS_REVIEW 0, PARTIALLY_VERIFIED 0, VERIFIED 24)
- Criteria: FAILED 0, PENDING 0, VERIFIED 28
- Automated criteria with mapped tests: 28 of 28
- Manual criteria: 0
- Current test outcomes: ERROR 0, FAILED 0, PASSED 28, SKIPPED 0, TIMEOUT 0
- Evidence records: 28 automated, 0 manual
- Latest evidence: 2026-12-30T15:42:38.892Z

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
| <a id="evidence-automated-1"></a>1 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | validation | validation | 2026-12-30T15:41:25.429Z | 3428 | 0 |

#### NIF-001-02 Restrict validation to the requested type

VERIFIED · openspec/specs/nif/spec.md:17

- &#42;&#42;WHEN&#42;&#42; the same inputs are checked against each NIFType - &#42;&#42;THEN&#42;&#42; only NaturalPerson, Foreigner and LegalPerson respectively return true - &#42;&#42;AND&#42;&#42; an undefined type such as 999 returns false

- VERIFIED TypeSelection

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-2"></a>2 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | TypeSelection | TypeSelection | 2026-12-30T15:41:26.468Z | 1023 | 0 |

### NIF-002 Package the library

VERIFIED · openspec/specs/nif/spec.md:22

The Release package SHALL provide the declared library and documentation.

#### NIF-002-01 Inspect the package

VERIFIED · openspec/specs/nif/spec.md:26

- &#42;&#42;WHEN&#42;&#42; CI opens artifacts/NIF.NET.{PackageVersion}.nupkg - &#42;&#42;THEN&#42;&#42; lib/netstandard2.1/NIF.NET.dll, README.md and LICENSE exist and are nonempty

- VERIFIED package

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-3"></a>3 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | package | package | 2026-12-30T15:41:26.516Z | 26 | 0 |

### NIF-003 Handle untrusted text

VERIFIED · openspec/specs/nif/spec.md:30

Both overloads SHALL require exactly nine characters and use invariant uppercase.

#### NIF-003-01 Reject malformed input without exceptions

VERIFIED · openspec/specs/nif/spec.md:34

- &#42;&#42;WHEN&#42;&#42; input is null, empty, padded, truncated or contains separators, a newline or non-ASCII digits - &#42;&#42;THEN&#42;&#42; validation returns false without trimming or extracting a valid suffix

- VERIFIED IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-4"></a>4 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes | IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes | 2026-12-30T15:41:27.608Z | 1076 | 0 |

#### NIF-003-02 Preserve results across cultures

VERIFIED · openspec/specs/nif/spec.md:38

- &#42;&#42;WHEN&#42;&#42; the current culture is tr-TR and the input is n0000005i - &#42;&#42;THEN&#42;&#42; both automatic and LegalPerson validation accept the lowercase control letter

- VERIFIED IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-5"></a>5 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent | IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent | 2026-12-30T15:41:28.860Z | 1053 | 0 |

### NIF-004 Check DNI letters

VERIFIED · openspec/specs/nif/spec.md:42

A DNI SHALL contain eight ASCII digits followed by the letter at the zero-based index given by the number modulo 23 in TRWAGMYFPDXBNJZSQVHLCKE.

#### NIF-004-01 Cover every remainder and boundary

VERIFIED · openspec/specs/nif/spec.md:47

- &#42;&#42;WHEN&#42;&#42; numbers 0 through 22 are padded to eight digits - &#42;&#42;THEN&#42;&#42; the matching letter passes and the next letter cyclically fails - &#42;&#42;AND&#42;&#42; 00000023T and 99999999R pass

- VERIFIED DniRemainders

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-6"></a>6 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | DniRemainders | DniRemainders | 2026-12-30T15:41:30.120Z | 1045 | 0 |

### NIF-005 Check NIE prefixes

VERIFIED · openspec/specs/nif/spec.md:52

A NIE SHALL use X, Y or Z followed by seven ASCII digits and a DNI control letter. The numeric equivalents of the prefixes are 0, 1 and 2 respectively.

#### NIF-005-01 Distinguish identical numeric bodies

VERIFIED · openspec/specs/nif/spec.md:57

- &#42;&#42;WHEN&#42;&#42; the seven digits are 1234567 - &#42;&#42;THEN&#42;&#42; X1234567L, Y1234567X and Z1234567R pass - &#42;&#42;AND&#42;&#42; X1234567X, Y1234567R and Z1234567L fail

- VERIFIED NiePrefixes

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-7"></a>7 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | NiePrefixes | NiePrefixes | 2026-12-30T15:41:31.169Z | 1033 | 0 |

### NIF-006 Check entity controls

VERIFIED · openspec/specs/nif/spec.md:62

An entity identifier SHALL contain a supported prefix, seven ASCII digits and a control character. Double digits in positions 1, 3, 5 and 7 of the numeric body and sum the decimal digits of the products with the unchanged even positions. The control is the distance to the next multiple of ten, zero for an exact multiple. Its letter is indexed from zero in JABCDEFGHI.

#### NIF-006-01 Enforce the control representation for every prefix

VERIFIED · openspec/specs/nif/spec.md:70

- &#42;&#42;WHEN&#42;&#42; the numeric body is 1234567 (control 4 or D) or 0000000 (0 or J) - &#42;&#42;THEN&#42;&#42; ABEH accept only the digit, PQRSWN only the letter and CDFGJUV either - &#42;&#42;AND&#42;&#42; 5 and E fail for body 1234567 regardless of prefix

- VERIFIED EntityControls

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-8"></a>8 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | EntityControls | EntityControls | 2026-12-30T15:41:32.198Z | 1014 | 0 |

### NIF-009 Reject mutated identifiers

VERIFIED · openspec/specs/nif/spec.md:75

The validator SHALL distinguish generated DNI values from corrupted inputs.

#### NIF-009-01 Reject mutated identifiers

VERIFIED · openspec/specs/nif/spec.md:79

- &#42;&#42;WHEN&#42;&#42; 1,000 eight-digit bodies are generated with seed 102 - &#42;&#42;THEN&#42;&#42; the correct letter passes, while a shifted letter and a non-ASCII substitution fail

- VERIFIED GeneratedIdentifiers

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-9"></a>9 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | GeneratedIdentifiers | GeneratedIdentifiers | 2026-12-30T15:41:33.237Z | 1023 | 0 |

### NIF-012 Share one validator

VERIFIED · openspec/specs/nif/spec.md:83

A validator instance SHALL produce consistent results across callers.

#### NIF-012-01 Share one validator

VERIFIED · openspec/specs/nif/spec.md:87

- &#42;&#42;WHEN&#42;&#42; 6,000 parallel iterations mix valid and invalid DNI, NIE and entity identifiers - &#42;&#42;THEN&#42;&#42; both overloads return the expected result for every iteration

- VERIFIED ConcurrentCalls

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-10"></a>10 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | ConcurrentCalls | ConcurrentCalls | 2026-12-30T15:41:34.288Z | 1035 | 0 |

### NIF-013 Preserve the public interface

VERIFIED · openspec/specs/nif/spec.md:91

INIFValidator SHALL retain both Boolean overloads and stable type values.

#### NIF-013-01 Preserve the public interface

VERIFIED · openspec/specs/nif/spec.md:95

- &#42;&#42;WHEN&#42;&#42; a caller binds both overloads to delegates - &#42;&#42;THEN&#42;&#42; both accept a valid DNI and NaturalPerson, LegalPerson and Foreigner retain values 0, 1 and 2

- VERIFIED PublicContract

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-11"></a>11 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | PublicContract | PublicContract | 2026-12-30T15:41:35.327Z | 1023 | 0 |

### NIF-014 Install the Release artifact

VERIFIED · openspec/specs/nif/spec.md:99

A .NET 8 application SHALL consume the exact package version using only the local feed.

#### NIF-014-01 Install the Release artifact

VERIFIED · openspec/specs/nif/spec.md:103

- &#42;&#42;WHEN&#42;&#42; a consumer restores with an empty package cache and no project reference - &#42;&#42;THEN&#42;&#42; it builds and runs, accepts one example per type and rejects an overlong DNI

- VERIFIED consumer

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-12"></a>12 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | consumer | consumer | 2026-12-30T15:41:42.080Z | 6732 | 0 |

### NIF-010 Support .NET 10 consumers

VERIFIED · openspec/specs/nif/spec.md:107

The same package SHALL work on .NET 8 (NIF-014) and .NET 10.

#### NIF-010-01 Support .NET 10 consumers

VERIFIED · openspec/specs/nif/spec.md:111

- &#42;&#42;WHEN&#42;&#42; the isolated consumer targets net10.0 - &#42;&#42;THEN&#42;&#42; the sample validates DNI, NIE and entity identifiers and rejects malformed input

- VERIFIED net10

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-13"></a>13 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | net10 | net10 | 2026-12-30T15:41:52.256Z | 10154 | 0 |

### NIF-011 Measure validation costs

VERIFIED · openspec/specs/nif/spec.md:115

Release verification SHALL record elapsed time and managed allocations per call.

#### NIF-011-01 Measure validation costs

VERIFIED · openspec/specs/nif/spec.md:119

- &#42;&#42;WHEN&#42;&#42; the .NET 8 consumer measures 100,000 calls after 10,000 warm-up calls per input - &#42;&#42;THEN&#42;&#42; the CSV contains eight measurements and all calls give consistent results. Timings are diagnostic and have no pass threshold

- VERIFIED benchmark

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-14"></a>14 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | benchmark | benchmark | 2026-12-30T15:41:53.822Z | 1544 | 0 |

### NIF-015 Compare published behavior

VERIFIED · openspec/specs/nif/spec.md:123

The candidate SHALL preserve results for the fixed 1.0.2 consumer corpus.

#### NIF-015-01 Compare published behavior

VERIFIED · openspec/specs/nif/spec.md:127

- &#42;&#42;WHEN&#42;&#42; the same application runs against NuGet.org version 1.0.2 and the local package with independent caches - &#42;&#42;THEN&#42;&#42; all eight inputs yield identical results for automatic validation and each original type

- VERIFIED regression

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-15"></a>15 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | regression | regression | 2026-12-30T15:41:56.846Z | 3004 | 0 |

### NIF-007 Recognize numeric K, L and M identifiers

VERIFIED · openspec/specs/nif/spec.md:131

SpecialPerson SHALL use the seven ASCII digits after K, L or M for the DNI checksum.

#### NIF-007-01 Recognize numeric K, L and M identifiers

VERIFIED · openspec/specs/nif/spec.md:135

- &#42;&#42;WHEN&#42;&#42; the body is 1234567 - &#42;&#42;THEN&#42;&#42; all three prefixes accept L, reject an incorrect letter and remain distinct from DNI, NIE and entity types

- VERIFIED SpecialIdentifiers

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-16"></a>16 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | SpecialIdentifiers | SpecialIdentifiers | 2026-12-30T15:41:57.875Z | 1013 | 0 |

### NIF-008 Enforce the supported identifier structures

VERIFIED · openspec/specs/nif/spec.md:139

The validator SHALL distinguish the entity prefix set from the numeric subset of special personal identifiers. The sources below describe structure. They do not establish the checksum algorithms or confirm issuance.  &#124; Reference &#124; Rule and implementation scope &#124; &#124; --- &#124; --- &#124; &#124; &#91;Orden EHA/451/2008, articles 2–5&#93;(https://www.boe.es/buscar/act.php?id=BOE-A-2008-3580) · &#91;reviewed copy&#93;(https://github.com/leyabierta/leyes/blob/797f8a6889954ad3902acf0f6b41bc91c2b228ac/es/BOE-A-2008-3580.md) &#124; One prefix, seven digits and one control character. Article 3 lists Spanish entities, article 4 assigns N to foreign entities and article 5 assigns W to permanent establishments. &#124; &#124; &#91;RD 1065/2007, articles 19–20&#93;(https://www.boe.es/buscar/act.php?id=BOE-A-2007-15984) · &#91;reviewed copy&#93;(https://github.com/leyabierta/leyes/blob/797f8a6889954ad3902acf0f6b41bc91c2b228ac/es/BOE-A-2007-15984.md) &#124; K and L under article 19 and M under article 20 allow seven alphanumeric characters and an alphabetic check character. Only numeric bodies have checksum support here. &#124;

#### NIF-008-01 Classify every entity prefix

VERIFIED · openspec/specs/nif/spec.md:150

- &#42;&#42;WHEN&#42;&#42; each letter A through Z precedes 1234567 with control 4 or D - &#42;&#42;THEN&#42;&#42; only ABCDEFGHJPQRSUV, N and W accept at least one representation as LegalPerson - &#42;&#42;AND&#42;&#42; replacing any body digit with A fails for both representations

- VERIFIED EntityPrefixSet

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-17"></a>17 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | EntityPrefixSet | EntityPrefixSet | 2026-12-30T15:41:58.882Z | 991 | 0 |

#### NIF-008-02 Limit special identifiers to supported checksums

VERIFIED · openspec/specs/nif/spec.md:155

- &#42;&#42;WHEN&#42;&#42; K, L or M precedes 1234567 - &#42;&#42;THEN&#42;&#42; L is accepted as the control and a numeric control is rejected - &#42;&#42;AND&#42;&#42; replacing any body digit with A returns false because that format is unsupported

- VERIFIED SpecialNumericScope

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-18"></a>18 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | SpecialNumericScope | SpecialNumericScope | 2026-12-30T15:41:59.891Z | 994 | 0 |

### NIF-016 Check external reference examples

VERIFIED · openspec/specs/nif/spec.md:160

The validator SHALL reproduce the compact examples in the &#91;python-stdnum NIF documentation&#93;(https://github.com/arthurdejong/python-stdnum/blob/master/stdnum/es/nif.py). This is an interoperability check.

#### NIF-016-01 Check external reference examples

VERIFIED · openspec/specs/nif/spec.md:164

- &#42;&#42;WHEN&#42;&#42; the documented DNI, NIE, entity and M identifiers are supplied without separators - &#42;&#42;THEN&#42;&#42; 54362315K, X5253868R, B64717838 and M1234567L pass while B64717839 fails

- VERIFIED ReferenceExamples

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-19"></a>19 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | ReferenceExamples | ReferenceExamples | 2026-12-30T15:42:00.900Z | 993 | 0 |

### NIF-017 Measure test effectiveness

VERIFIED · openspec/specs/nif/spec.md:168

The Release pipeline SHALL measure structural coverage and test sensitivity to mutations. Restore the pinned tool with &#96;dotnet tool restore&#96; before verification.

#### NIF-017-01 Cover lines and branches

VERIFIED · openspec/specs/nif/spec.md:173

- &#42;&#42;WHEN&#42;&#42; Coverlet collects coverage from the Release suite - &#42;&#42;THEN&#42;&#42; all instrumented lines and branches are covered, with nonzero totals

- VERIFIED coverage

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-20"></a>20 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | coverage | coverage | 2026-12-30T15:42:02.480Z | 1559 | 0 |

#### NIF-017-02 Detect mutations

VERIFIED · openspec/specs/nif/spec.md:177

- &#42;&#42;WHEN&#42;&#42; Stryker.NET mutates the library - &#42;&#42;THEN&#42;&#42; at least one mutant is evaluated and tests kill at least 95% of eligible mutants - &#42;&#42;AND&#42;&#42; ignored and uncompilable mutants are excluded while timeouts receive no credit

- VERIFIED mutations

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-21"></a>21 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | mutations | mutations | 2026-12-30T15:42:31.773Z | 29273 | 0 |

### NIF-018 Detect valid compact identifiers

VERIFIED · openspec/specs/nif/spec.md:182

GetNIFType SHALL return the matching type only after validation.

#### NIF-018-01 Detect valid compact identifiers

VERIFIED · openspec/specs/nif/spec.md:186

- &#42;&#42;WHEN&#42;&#42; the input is null, malformed or has an invalid control - &#42;&#42;THEN&#42;&#42; the result is null. Valid DNI, NIE, entity and special identifiers return their specific types

- VERIFIED DetectType

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-22"></a>22 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | DetectType | DetectType | 2026-12-30T15:42:32.806Z | 1016 | 0 |

### NIF-019 Calculate control characters

VERIFIED · openspec/specs/nif/spec.md:190

CalculateControlCharacter SHALL accept exactly eight supported body characters, preserving leading zeros. Invalid bodies return null.

#### NIF-019-01 Calculate control characters

VERIFIED · openspec/specs/nif/spec.md:194

- &#42;&#42;WHEN&#42;&#42; C1234567 is supplied - &#42;&#42;THEN&#42;&#42; the default result is 4 and preferLetter selects D. Mandatory controls are unchanged by this option

- VERIFIED CalculateControl

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-23"></a>23 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | CalculateControl | CalculateControl | 2026-12-30T15:42:33.815Z | 994 | 0 |

### NIF-020 Normalize only on request

VERIFIED · openspec/specs/nif/spec.md:198

Normalize SHALL remove ASCII spaces, periods and hyphens, uppercase invariantly and preserve null.

#### NIF-020-01 Normalize only on request

VERIFIED · openspec/specs/nif/spec.md:202

- &#42;&#42;WHEN&#42;&#42; the user enters 12.345.678-z - &#42;&#42;THEN&#42;&#42; the compact result is 12345678Z, normalization is idempotent and strict validation still rejects the original input

- VERIFIED NormalizeExplicitly

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-24"></a>24 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | NormalizeExplicitly | NormalizeExplicitly | 2026-12-30T15:42:34.812Z | 981 | 0 |

### NIF-021 Explain missing and malformed inputs

VERIFIED · openspec/specs/nif/spec.md:206

Validate SHALL distinguish missing input, incorrect length and unsupported bodies in that order.

#### NIF-021-01 Explain missing and malformed inputs

VERIFIED · openspec/specs/nif/spec.md:210

- &#42;&#42;WHEN&#42;&#42; the input is null, empty, not nine characters long or has an invalid body - &#42;&#42;THEN&#42;&#42; the corresponding error is returned without a type or suggested control

- VERIFIED DiagnoseInput

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-25"></a>25 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | DiagnoseInput | DiagnoseInput | 2026-12-30T15:42:35.821Z | 994 | 0 |

### NIF-022 Suggest control corrections

VERIFIED · openspec/specs/nif/spec.md:214

An incorrect control SHALL preserve the detected type and offer a valid replacement.

#### NIF-022-01 Suggest control corrections

VERIFIED · openspec/specs/nif/spec.md:218

- &#42;&#42;WHEN&#42;&#42; the body accepts both digit and letter controls - &#42;&#42;THEN&#42;&#42; a letter input receives a letter suggestion and a digit input receives a digit suggestion

- VERIFIED DiagnoseControl

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-26"></a>26 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | DiagnoseControl | DiagnoseControl | 2026-12-30T15:42:36.845Z | 1008 | 0 |

### NIF-023 Respect the requested type

VERIFIED · openspec/specs/nif/spec.md:222

A type mismatch SHALL take precedence over a wrong control.

#### NIF-023-01 Respect the requested type

VERIFIED · openspec/specs/nif/spec.md:226

- &#42;&#42;WHEN&#42;&#42; the caller supplies an incompatible or undefined type - &#42;&#42;THEN&#42;&#42; the result reports TypeMismatch with the actual type and no suggested control

- VERIFIED DiagnoseType

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-27"></a>27 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | DiagnoseType | DiagnoseType | 2026-12-30T15:42:37.871Z | 1011 | 0 |

### NIF-024 Respect custom validation policy

VERIFIED · openspec/specs/nif/spec.md:230

Validate SHALL honor additional restrictions from INIFValidator implementations after structural and checksum validation.

#### NIF-024-01 Respect custom validation policy

VERIFIED · openspec/specs/nif/spec.md:234

- &#42;&#42;WHEN&#42;&#42; the corresponding IsValid overload rejects an otherwise valid identifier - &#42;&#42;THEN&#42;&#42; the error is RejectedByValidator

- VERIFIED DiagnoseCustomRejection

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-28"></a>28 | Current | PASSED | af8b5c3e22b16e2e83b230f5e1947794c9d4188c | DiagnoseCustomRejection | DiagnoseCustomRejection | 2026-12-30T15:42:38.892Z | 1005 | 0 |

## Regression comparison

Comparison unavailable: cannot resolve base revision "HEAD^": exit status 128: Needed a single revision; this is a shallow clone, so fetch the full history first (fetch-depth: 0 in actions/checkout, or git fetch --unshallow)
