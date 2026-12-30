using System.Globalization;

namespace NIF.NET.Tests;

public class ContractTests
{
    private readonly INIFValidator validator = new NIFValidator();

    [Fact]
    public void GeneratedIdentifiers()
    {
        const string letters = "TRWAGMYFPDXBNJZSQVHLCKE";
        var random = new Random(102);
        for (int i = 0; i < 1000; i++)
        {
            int number = random.Next(100_000_000);
            string body = number.ToString("D8", CultureInfo.InvariantCulture);
            string dni = body + letters[number % 23];
            Assert.True(validator.IsValid(dni));
            Assert.False(validator.IsValid(body + letters[(number + 1) % 23]));
            var malformed = dni.ToCharArray();
            malformed[random.Next(9)] = (char)random.Next(128, 65536);
            Assert.False(validator.IsValid(new string(malformed)));
        }
    }

    [Fact]
    public void ConcurrentCalls()
    {
        var cases = new[]
        {
            ("12345678z", NIFType.NaturalPerson, true),
            ("X1234567L", NIFType.Foreigner, true),
            ("A87692000", NIFType.LegalPerson, true),
            ("000000000T", NIFType.NaturalPerson, false),
            ("Y1234567R", NIFType.Foreigner, false),
            ("A1234567D", NIFType.LegalPerson, false)
        };
        Parallel.For(0, 6000, i =>
        {
            var (input, type, expected) = cases[i % cases.Length];
            Assert.Equal(expected, validator.IsValid(input));
            Assert.Equal(expected, validator.IsValid(input, type));
        });
    }

    [Fact]
    public void PublicContract()
    {
        Assert.Equal(0, (int)NIFType.NaturalPerson);
        Assert.Equal(1, (int)NIFType.LegalPerson);
        Assert.Equal(2, (int)NIFType.Foreigner);
        Func<string, bool> automatic = validator.IsValid;
        Func<string, NIFType, bool> typed = validator.IsValid;
        Assert.True(automatic("12345678Z"));
        Assert.True(typed("12345678Z", NIFType.NaturalPerson));
    }
}
