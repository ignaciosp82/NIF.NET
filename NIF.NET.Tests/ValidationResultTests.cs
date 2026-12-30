using static NIF.NET.NIFValidationError;

namespace NIF.NET.Tests;

public class ValidationResultTests
{
    private readonly INIFValidator validator = new NIFValidator();

    [Theory]
    [InlineData(null, MissingInput)]
    [InlineData("", MissingInput)]
    [InlineData("12345678", InvalidLength)]
    [InlineData("12.345.678-Z", InvalidLength)]
    [InlineData("I1234567L", InvalidBody)]
    [InlineData("1234567-Z", InvalidBody)]
    [InlineData("MA234567L", InvalidBody)]
    public void DiagnoseInput(string? input, NIFValidationError error)
    {
        var result = validator.Validate(input);
        Assert.False(result.IsValid);
        Assert.Equal(error, result.Error);
        Assert.Null(result.Type);
        Assert.Null(result.ExpectedControlCharacter);
    }

    [Theory]
    [InlineData("12345678A", NIFType.NaturalPerson, 'Z')]
    [InlineData("x1234567p", NIFType.Foreigner, 'L')]
    [InlineData("m1234567?", NIFType.SpecialPerson, 'L')]
    [InlineData("A1234567D", NIFType.LegalPerson, '4')]
    [InlineData("P12345674", NIFType.LegalPerson, 'D')]
    [InlineData("c1234567e", NIFType.LegalPerson, 'D')]
    [InlineData("C12345675", NIFType.LegalPerson, '4')]
    public void DiagnoseControl(string input, NIFType type, char expected)
    {
        var result = validator.Validate(input, type);
        Assert.False(result.IsValid);
        Assert.Equal(InvalidControlCharacter, result.Error);
        Assert.Equal(type, result.Type);
        Assert.Equal(expected, result.ExpectedControlCharacter);
        Assert.True(validator.IsValid(input[..8] + expected, type));
    }

    [Theory]
    [InlineData("12345678z", NIFType.NaturalPerson)]
    [InlineData("X1234567L", NIFType.Foreigner)]
    [InlineData("K1234567L", NIFType.SpecialPerson)]
    [InlineData("C1234567D", NIFType.LegalPerson)]
    [InlineData("C12345674", NIFType.LegalPerson)]
    public void DiagnoseType(string input, NIFType type)
    {
        Assert.True(new NIFValidator().Validate(input).IsValid);
        foreach (var requested in Enum.GetValues<NIFType>().Append((NIFType)999))
        {
            var result = validator.Validate(input, requested);
            Assert.Equal(type, result.Type);
            Assert.Equal(validator.IsValid(input, requested), result.IsValid);
            Assert.Equal(type == requested ? None : TypeMismatch, result.Error);
            Assert.Null(result.ExpectedControlCharacter);
        }
    }

    [Fact]
    public void DiagnoseTypeBeforeControl()
    {
        var result = validator.Validate("12345678B", NIFType.Foreigner);
        Assert.Equal(TypeMismatch, result.Error);
        Assert.Null(result.ExpectedControlCharacter);
    }

    [Fact]
    public void DiagnoseCustomRejection()
    {
        INIFValidator custom = new TypedOnly();
        Assert.Equal(RejectedByValidator, custom.Validate("12345678Z").Error);
        Assert.True(custom.Validate("12345678Z", NIFType.NaturalPerson).IsValid);
        Assert.Throws<ArgumentNullException>("validator", () =>
            NIFValidatorExtensions.Validate(null!, "12345678Z"));
    }

    private sealed class TypedOnly : INIFValidator
    {
        public bool IsValid(string nif) => false;
        public bool IsValid(string nif, NIFType type) => type == NIFType.NaturalPerson;
    }
}
