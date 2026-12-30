namespace NIF.NET.Tests;

public class AcceptanceTests
{
    private readonly INIFValidator validator = new NIFValidator();

    private void Check(string input, NIFType type, bool expected)
    {
        Assert.Equal(expected, validator.IsValid(input));
        Assert.Equal(expected, validator.IsValid(input, type));
    }

    [Theory]
    [InlineData("12345678Z", NIFType.NaturalPerson)]
    [InlineData("X1234567L", NIFType.Foreigner)]
    [InlineData("A87692000", NIFType.LegalPerson)]
    [InlineData("K1234567L", NIFType.SpecialPerson)]
    public void TypeSelection(string input, NIFType expected)
    {
        Assert.True(validator.IsValid(input));
        foreach (var type in Enum.GetValues<NIFType>())
            Assert.Equal(type == expected, validator.IsValid(input, type));
        Assert.False(validator.IsValid(input, (NIFType)999));
    }

    [Fact]
    public void DniRemainders()
    {
        const string letters = "TRWAGMYFPDXBNJZSQVHLCKE";
        for (int i = 0; i < letters.Length; i++)
        {
            var digits = i.ToString("D8", System.Globalization.CultureInfo.InvariantCulture);
            Check(digits + letters[i], NIFType.NaturalPerson, true);
            Check(digits + letters[(i + 1) % letters.Length], NIFType.NaturalPerson, false);
        }
        Check("00000023T", NIFType.NaturalPerson, true);
        Check("99999999R", NIFType.NaturalPerson, true);
    }

    [Theory]
    [InlineData("X1234567L", true)]
    [InlineData("Y1234567X", true)]
    [InlineData("Z1234567R", true)]
    [InlineData("X1234567X", false)]
    [InlineData("Y1234567R", false)]
    [InlineData("Z1234567L", false)]
    public void NiePrefixes(string input, bool expected)
        => Check(input, NIFType.Foreigner, expected);

    [Theory]
    [InlineData("ABEH", true, false)]
    [InlineData("PQRSWN", false, true)]
    [InlineData("CDFGJUV", true, true)]
    public void EntityControls(string prefixes, bool digit, bool letter)
    {
        foreach (char prefix in prefixes)
        {
            var body = prefix + "1234567";
            Check(body + "4", NIFType.LegalPerson, digit);
            Check(body + "D", NIFType.LegalPerson, letter);
            Check(body + "5", NIFType.LegalPerson, false);
            Check(body + "E", NIFType.LegalPerson, false);
            Check(prefix + "00000000", NIFType.LegalPerson, digit);
            Check(prefix + "0000000J", NIFType.LegalPerson, letter);
        }
    }

    [Theory]
    [InlineData("K1234567L", true)]
    [InlineData("l1234567l", true)]
    [InlineData("M1234567L", true)]
    [InlineData("K0000000T", true)]
    [InlineData("K1234567X", false)]
    [InlineData("L1234567X", false)]
    [InlineData("M1234567P", false)]
    [InlineData("MA234567L", false)]
    [InlineData("K12345678", false)]
    public void SpecialIdentifiers(string input, bool expected)
        => Check(input, NIFType.SpecialPerson, expected);

    [Theory]
    [InlineData("54362315K", true)]
    [InlineData("X5253868R", true)]
    [InlineData("B64717838", true)]
    [InlineData("B64717839", false)]
    [InlineData("M1234567L", true)]
    public void ReferenceExamples(string input, bool expected)
        => Assert.Equal(expected, validator.IsValid(input));
}
