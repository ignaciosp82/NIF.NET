namespace NIF.NET.Tests;

public class UtilityTests
{
    private readonly INIFValidator validator = new NIFValidator();

    [Theory]
    [InlineData("12345678z", NIFType.NaturalPerson)]
    [InlineData("x1234567l", NIFType.Foreigner)]
    [InlineData("m1234567l", NIFType.SpecialPerson)]
    [InlineData("c1234567d", NIFType.LegalPerson)]
    [InlineData("C12345674", NIFType.LegalPerson)]
    [InlineData("12345678B", null)]
    [InlineData("A1234567D", null)]
    [InlineData("!1234567L", null)]
    [InlineData("12.345.678-Z", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void DetectType(string? input, NIFType? expected)
        => Assert.Equal(expected, validator.GetNIFType(input));

    [Theory]
    [InlineData("00000000", 'T', 'T')]
    [InlineData("99999999", 'R', 'R')]
    [InlineData("12345678", 'Z', 'Z')]
    [InlineData("x1234567", 'L', 'L')]
    [InlineData("Y1234567", 'X', 'X')]
    [InlineData("Z1234567", 'R', 'R')]
    [InlineData("K1234567", 'L', 'L')]
    [InlineData("L1234567", 'L', 'L')]
    [InlineData("m1234567", 'L', 'L')]
    [InlineData("A1234567", '4', '4')]
    [InlineData("n1234567", 'D', 'D')]
    [InlineData("c1234567", '4', 'D')]
    [InlineData("V0000000", '0', 'J')]
    public void CalculateControl(string body, char expected, char preferred)
    {
        Assert.Equal(expected, validator.CalculateControlCharacter(body));
        Assert.Equal(preferred, validator.CalculateControlCharacter(body, preferLetter: true));
        Assert.True(validator.IsValid(body + expected));
        Assert.True(validator.IsValid(body + preferred));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1234567")]
    [InlineData("12345678Z")]
    [InlineData("I1234567")]
    [InlineData("A123456/")]
    [InlineData("X:234567")]
    [InlineData("K123456A")]
    [InlineData("１2345678")]
    public void CalculateControlRejectsInvalidBodies(string? input)
        => Assert.Null(validator.CalculateControlCharacter(input));

    [Theory]
    [InlineData(" 12.345.678-z ", "12345678Z", true)]
    [InlineData("x-123 4567-l", "X1234567L", true)]
    [InlineData("a.1234567-4", "A12345674", true)]
    [InlineData("12.345.678-b", "12345678B", false)]
    [InlineData("1234/5678Z", "1234/5678Z", false)]
    [InlineData("12345678Z\n", "12345678Z\n", false)]
    [InlineData(".....", "", false)]
    [InlineData(null, null, false)]
    public void NormalizeExplicitly(string? input, string? expected, bool valid)
    {
        Assert.False(validator.IsValid(input));
        var compact = validator.Normalize(input);
        Assert.Equal(expected, compact);
        Assert.Equal(compact, validator.Normalize(compact));
        Assert.Equal(valid, validator.IsValid(compact));
    }

    [Fact]
    public void MissingValidator()
    {
        INIFValidator missing = null!;
        Assert.Throws<ArgumentNullException>("validator", () => missing.GetNIFType("12345678Z"));
        Assert.Throws<ArgumentNullException>("validator", () => missing.CalculateControlCharacter("12345678"));
        Assert.Throws<ArgumentNullException>("validator", () => missing.Normalize("12345678z"));
    }
}
