using System;
using System.Diagnostics;
using NIF.NET;

INIFValidator validator = new NIFValidator();
#if CANDIDATE
// Compile against the package through the original interface on both runtimes.
if (validator.GetNIFType(validator.Normalize("12.345.678-z")) != NIFType.NaturalPerson
    || validator.CalculateControlCharacter("C1234567", preferLetter: true) != 'D')
    return 1;
var result = validator.Validate("12345678A");
if (result.IsValid || result.Error != NIFValidationError.InvalidControlCharacter
    || result.Type != NIFType.NaturalPerson || result.ExpectedControlCharacter != 'Z')
    return 1;
#endif

string[] inputs = { "12345678Z", "X1234567L", "A87692000", "n7685328b",
    "12345678B", "Y1234567R", "A1234567D", "ABC12345678Z" };

if (args.Length == 0)
{
    foreach (string input in inputs)
        Console.WriteLine($"{input} {validator.IsValid(input)} " +
            $"{validator.IsValid(input, NIFType.NaturalPerson)} " +
            $"{validator.IsValid(input, NIFType.Foreigner)} " +
            $"{validator.IsValid(input, NIFType.LegalPerson)}");

    return validator.IsValid(inputs[0]) && validator.IsValid(inputs[1], NIFType.Foreigner)
        && validator.IsValid(inputs[2], NIFType.LegalPerson) && !validator.IsValid(inputs[7]) ? 0 : 1;
}

const int iterations = 100_000;
foreach (var input in inputs)
{
    bool expected = validator.IsValid(input);
    for (int i = 0; i < 10_000; i++)
        validator.IsValid(input);

    long startBytes = GC.GetAllocatedBytesForCurrentThread();
    long start = Stopwatch.GetTimestamp();
    for (int i = 0; i < iterations; i++)
        if (validator.IsValid(input) != expected)
            return 1;

    double ns = Stopwatch.GetElapsedTime(start).TotalNanoseconds / iterations;
    double bytes = (GC.GetAllocatedBytesForCurrentThread() - startBytes) / (double)iterations;
    Console.WriteLine(FormattableString.Invariant($"{input},{ns:F2},{bytes:F2}"));
}
return 0;
