# VeriTrellis report: nif-report-main

- Revision: 366db0b43b27120a1a6980974896f6721d6c0df4
- Requirements: 10 (FAILED 0, NEEDS_REVIEW 0, PARTIALLY_VERIFIED 0, VERIFIED 10)
- Criteria: FAILED 0, PENDING 0, VERIFIED 12
- Automated criteria with mapped tests: 12 of 12
- Manual criteria: 0
- Current test outcomes: ERROR 0, FAILED 0, PASSED 12, SKIPPED 0, TIMEOUT 0
- Evidence records: 12 automated, 0 manual
- Latest evidence: 2026-12-30T10:42:32.906Z

## Verification evolution

Base: 7cd7153eb776eb84b92216559c07561c340b4e44 · Head: 366db0b43b27120a1a6980974896f6721d6c0df4

MISSING_EVIDENCE 12

### NIF-001 Select the identifier type

| Criterion | Kind | Check | Profile | Change | Base evidence | Head evidence | Reason |
|---|---|---|---|---|---|---|---|
| NIF-001-01 | automated | validation | validation | MISSING_EVIDENCE | — | [PASSED #1](#evidence-automated-1) | The base revision has no evidence. |
| NIF-001-02 | automated | TypeSelection | TypeSelection | MISSING_EVIDENCE | — | [PASSED #2](#evidence-automated-2) | The base revision has no evidence. |

### NIF-002 Package the library

| Criterion | Kind | Check | Profile | Change | Base evidence | Head evidence | Reason |
|---|---|---|---|---|---|---|---|
| NIF-002-01 | automated | package | package | MISSING_EVIDENCE | — | [PASSED #3](#evidence-automated-3) | The base revision has no evidence. |

### NIF-003 Handle untrusted text

| Criterion | Kind | Check | Profile | Change | Base evidence | Head evidence | Reason |
|---|---|---|---|---|---|---|---|
| NIF-003-01 | automated | IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes | IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes | MISSING_EVIDENCE | — | [PASSED #4](#evidence-automated-4) | The base revision has no evidence. |
| NIF-003-02 | automated | IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent | IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent | MISSING_EVIDENCE | — | [PASSED #5](#evidence-automated-5) | The base revision has no evidence. |

### NIF-004 Check DNI letters

| Criterion | Kind | Check | Profile | Change | Base evidence | Head evidence | Reason |
|---|---|---|---|---|---|---|---|
| NIF-004-01 | automated | DniRemainders | DniRemainders | MISSING_EVIDENCE | — | [PASSED #6](#evidence-automated-6) | The base revision has no evidence. |

### NIF-005 Check NIE prefixes

| Criterion | Kind | Check | Profile | Change | Base evidence | Head evidence | Reason |
|---|---|---|---|---|---|---|---|
| NIF-005-01 | automated | NiePrefixes | NiePrefixes | MISSING_EVIDENCE | — | [PASSED #7](#evidence-automated-7) | The base revision has no evidence. |

### NIF-006 Check entity controls

| Criterion | Kind | Check | Profile | Change | Base evidence | Head evidence | Reason |
|---|---|---|---|---|---|---|---|
| NIF-006-01 | automated | EntityControls | EntityControls | MISSING_EVIDENCE | — | [PASSED #8](#evidence-automated-8) | The base revision has no evidence. |

### NIF-009 Reject mutated identifiers

| Criterion | Kind | Check | Profile | Change | Base evidence | Head evidence | Reason |
|---|---|---|---|---|---|---|---|
| NIF-009-01 | automated | GeneratedIdentifiers | GeneratedIdentifiers | MISSING_EVIDENCE | — | [PASSED #9](#evidence-automated-9) | The base revision has no evidence. |

### NIF-012 Share one validator

| Criterion | Kind | Check | Profile | Change | Base evidence | Head evidence | Reason |
|---|---|---|---|---|---|---|---|
| NIF-012-01 | automated | ConcurrentCalls | ConcurrentCalls | MISSING_EVIDENCE | — | [PASSED #10](#evidence-automated-10) | The base revision has no evidence. |

### NIF-013 Preserve the public interface

| Criterion | Kind | Check | Profile | Change | Base evidence | Head evidence | Reason |
|---|---|---|---|---|---|---|---|
| NIF-013-01 | automated | PublicContract | PublicContract | MISSING_EVIDENCE | — | [PASSED #11](#evidence-automated-11) | The base revision has no evidence. |

### NIF-014 Install the Release artifact

| Criterion | Kind | Check | Profile | Change | Base evidence | Head evidence | Reason |
|---|---|---|---|---|---|---|---|
| NIF-014-01 | automated | consumer | consumer | MISSING_EVIDENCE | — | [PASSED #12](#evidence-automated-12) | The base revision has no evidence. |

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
| <a id="evidence-automated-1"></a>1 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | validation | validation | 2026-12-30T10:42:19.715Z | 1326 | 0 |

#### NIF-001-02 Restrict validation to the requested type

VERIFIED · openspec/specs/nif/spec.md:17

- &#42;&#42;WHEN&#42;&#42; the same inputs are checked against each NIFType - &#42;&#42;THEN&#42;&#42; only NaturalPerson, Foreigner and LegalPerson respectively return true - &#42;&#42;AND&#42;&#42; an undefined type such as 999 returns false

- VERIFIED TypeSelection

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-2"></a>2 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | TypeSelection | TypeSelection | 2026-12-30T10:42:21.012Z | 1272 | 0 |

### NIF-002 Package the library

VERIFIED · openspec/specs/nif/spec.md:22

The Release package SHALL provide the declared library and documentation.

#### NIF-002-01 Inspect the package

VERIFIED · openspec/specs/nif/spec.md:26

- &#42;&#42;WHEN&#42;&#42; CI opens artifacts/NIF.NET.{PackageVersion}.nupkg - &#42;&#42;THEN&#42;&#42; lib/netstandard2.1/NIF.NET.dll, README.md and LICENSE exist and are nonempty

- VERIFIED package

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-3"></a>3 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | package | package | 2026-12-30T10:42:21.084Z | 26 | 0 |

### NIF-003 Handle untrusted text

VERIFIED · openspec/specs/nif/spec.md:30

Both overloads SHALL require exactly nine characters and use invariant uppercase.

#### NIF-003-01 Reject malformed input without exceptions

VERIFIED · openspec/specs/nif/spec.md:34

- &#42;&#42;WHEN&#42;&#42; input is null, empty, padded, truncated or contains separators, a newline or non-ASCII digits - &#42;&#42;THEN&#42;&#42; validation returns false without trimming or extracting a valid suffix

- VERIFIED IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-4"></a>4 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes | IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes | 2026-12-30T10:42:22.268Z | 1161 | 0 |

#### NIF-003-02 Preserve results across cultures

VERIFIED · openspec/specs/nif/spec.md:38

- &#42;&#42;WHEN&#42;&#42; the current culture is tr-TR and the input is n0000005i - &#42;&#42;THEN&#42;&#42; both automatic and LegalPerson validation accept the lowercase control letter

- VERIFIED IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-5"></a>5 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent | IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent | 2026-12-30T10:42:23.482Z | 1190 | 0 |

### NIF-004 Check DNI letters

VERIFIED · openspec/specs/nif/spec.md:42

A DNI SHALL contain eight ASCII digits followed by the letter at the zero-based index given by the number modulo 23 in TRWAGMYFPDXBNJZSQVHLCKE.

#### NIF-004-01 Cover every remainder and boundary

VERIFIED · openspec/specs/nif/spec.md:47

- &#42;&#42;WHEN&#42;&#42; numbers 0 through 22 are padded to eight digits - &#42;&#42;THEN&#42;&#42; the matching letter passes and the next letter cyclically fails - &#42;&#42;AND&#42;&#42; 00000023T and 99999999R pass

- VERIFIED DniRemainders

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-6"></a>6 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | DniRemainders | DniRemainders | 2026-12-30T10:42:24.758Z | 1255 | 0 |

### NIF-005 Check NIE prefixes

VERIFIED · openspec/specs/nif/spec.md:52

A NIE SHALL use X, Y or Z followed by seven ASCII digits and a DNI control letter. The numeric equivalents of the prefixes are 0, 1 and 2 respectively.

#### NIF-005-01 Distinguish identical numeric bodies

VERIFIED · openspec/specs/nif/spec.md:57

- &#42;&#42;WHEN&#42;&#42; the seven digits are 1234567 - &#42;&#42;THEN&#42;&#42; X1234567L, Y1234567X and Z1234567R pass - &#42;&#42;AND&#42;&#42; X1234567X, Y1234567R and Z1234567L fail

- VERIFIED NiePrefixes

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-7"></a>7 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | NiePrefixes | NiePrefixes | 2026-12-30T10:42:25.975Z | 1193 | 0 |

### NIF-006 Check entity controls

VERIFIED · openspec/specs/nif/spec.md:62

An entity identifier SHALL contain a supported prefix, seven ASCII digits and a control character. Double digits in positions 1, 3, 5 and 7 of the numeric body and sum the decimal digits of the products with the unchanged even positions. The control is the distance to the next multiple of ten, zero for an exact multiple. Its letter is indexed from zero in JABCDEFGHI.

#### NIF-006-01 Enforce the control representation for every prefix

VERIFIED · openspec/specs/nif/spec.md:70

- &#42;&#42;WHEN&#42;&#42; the numeric body is 1234567 (control 4 or D) or 0000000 (0 or J) - &#42;&#42;THEN&#42;&#42; ABEH accept only the digit, PQRSWN only the letter and CDFGJUV either - &#42;&#42;AND&#42;&#42; 5 and E fail for body 1234567 regardless of prefix

- VERIFIED EntityControls

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-8"></a>8 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | EntityControls | EntityControls | 2026-12-30T10:42:27.186Z | 1190 | 0 |

### NIF-009 Reject mutated identifiers

VERIFIED · openspec/specs/nif/spec.md:75

The validator SHALL distinguish generated DNI values from corrupted inputs.

#### NIF-009-01 Reject mutated identifiers

VERIFIED · openspec/specs/nif/spec.md:79

- &#42;&#42;WHEN&#42;&#42; 1,000 eight-digit bodies are generated with seed 102 - &#42;&#42;THEN&#42;&#42; the correct letter passes, while a shifted letter and a non-ASCII substitution fail

- VERIFIED GeneratedIdentifiers

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-9"></a>9 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | GeneratedIdentifiers | GeneratedIdentifiers | 2026-12-30T10:42:28.474Z | 1267 | 0 |

### NIF-012 Share one validator

VERIFIED · openspec/specs/nif/spec.md:83

A validator instance SHALL produce consistent results across callers.

#### NIF-012-01 Share one validator

VERIFIED · openspec/specs/nif/spec.md:87

- &#42;&#42;WHEN&#42;&#42; 6,000 parallel iterations mix valid and invalid DNI, NIE and entity identifiers - &#42;&#42;THEN&#42;&#42; both overloads return the expected result for every iteration

- VERIFIED ConcurrentCalls

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-10"></a>10 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | ConcurrentCalls | ConcurrentCalls | 2026-12-30T10:42:29.746Z | 1249 | 0 |

### NIF-013 Preserve the public interface

VERIFIED · openspec/specs/nif/spec.md:91

INIFValidator SHALL retain both Boolean overloads and stable type values.

#### NIF-013-01 Preserve the public interface

VERIFIED · openspec/specs/nif/spec.md:95

- &#42;&#42;WHEN&#42;&#42; a caller binds both overloads to delegates - &#42;&#42;THEN&#42;&#42; both accept a valid DNI and NaturalPerson, LegalPerson and Foreigner retain values 0, 1 and 2

- VERIFIED PublicContract

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-11"></a>11 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | PublicContract | PublicContract | 2026-12-30T10:42:30.923Z | 1155 | 0 |

### NIF-014 Install the Release artifact

VERIFIED · openspec/specs/nif/spec.md:99

A .NET 8 application SHALL consume the exact package version using only the local feed.

#### NIF-014-01 Install the Release artifact

VERIFIED · openspec/specs/nif/spec.md:103

- &#42;&#42;WHEN&#42;&#42; a consumer restores with an empty package cache and no project reference - &#42;&#42;THEN&#42;&#42; it builds and runs, accepts one example per type and rejects an overlong DNI

- VERIFIED consumer

| Evidence | Context | Result | Revision | Selector | Profile | Recorded | Duration (ms) | Exit code |
|---|---|---|---|---|---|---|---|---|
| <a id="evidence-automated-12"></a>12 | Current | PASSED | 366db0b43b27120a1a6980974896f6721d6c0df4 | consumer | consumer | 2026-12-30T10:42:32.906Z | 1937 | 0 |

## Regression comparison

Base: 7cd7153eb776eb84b92216559c07561c340b4e44 · Head: 366db0b43b27120a1a6980974896f6721d6c0df4

- Confirmed regressions: 0
- Blocked checks: 0
- Changed file: M README.md
- Unknown impact: README.md

| Requirement | Criterion | Check | Profile | State | Base evidence | Head evidence | Reason |
|---|---|---|---|---|---|---|---|
| NIF-001 | NIF-001-01 | validation | validation | PASSED | — | 1 |  |
| NIF-001 | NIF-001-02 | TypeSelection | TypeSelection | PASSED | — | 2 |  |
| NIF-002 | NIF-002-01 | package | package | PASSED | — | 3 |  |
| NIF-003 | NIF-003-01 | IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes | IsValid&#95;MalformedInput&#95;ReturnsFalseForAllTypes | PASSED | — | 4 |  |
| NIF-003 | NIF-003-02 | IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent | IsValid&#95;LowercaseControlLetter&#95;IsCultureIndependent | PASSED | — | 5 |  |
| NIF-004 | NIF-004-01 | DniRemainders | DniRemainders | PASSED | — | 6 |  |
| NIF-005 | NIF-005-01 | NiePrefixes | NiePrefixes | PASSED | — | 7 |  |
| NIF-006 | NIF-006-01 | EntityControls | EntityControls | PASSED | — | 8 |  |
| NIF-009 | NIF-009-01 | GeneratedIdentifiers | GeneratedIdentifiers | PASSED | — | 9 |  |
| NIF-012 | NIF-012-01 | ConcurrentCalls | ConcurrentCalls | PASSED | — | 10 |  |
| NIF-013 | NIF-013-01 | PublicContract | PublicContract | PASSED | — | 11 |  |
| NIF-014 | NIF-014-01 | consumer | consumer | PASSED | — | 12 |  |
