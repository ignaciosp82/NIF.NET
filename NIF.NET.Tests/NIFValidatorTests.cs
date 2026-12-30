using System.Globalization;

namespace NIF.NET.Tests
{
    public class NIFValidatorTests
    {
        private readonly INIFValidator nifValidator;

        public NIFValidatorTests()
            => nifValidator = new NIFValidator();

        [Fact]
        public void IsValid_LowercaseControlLetter_IsCultureIndependent()
        {
            var previousCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
                Assert.True(nifValidator.IsValid("n0000005i"));
                Assert.True(nifValidator.IsValid("n0000005i", NIFType.LegalPerson));
            }
            finally
            {
                CultureInfo.CurrentCulture = previousCulture;
            }
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("1234567-Z")]
        [InlineData("１２３４５６７８Z")]
        [InlineData("X123 567L")]
        [InlineData("A12345-74")]
        [InlineData("A0A000003")]
        [InlineData("A1234567L")]
        [InlineData("11234567L")]
        [InlineData("         ")]
        [InlineData("ABC12345678Z")]
        [InlineData("000000000T")]
        [InlineData("AX1234567L")]
        [InlineData("AA00000000")]
        [InlineData(" 12345678Z")]
        [InlineData("12345678Z ")]
        [InlineData("12345678Z\n")]
        public void IsValid_MalformedInput_ReturnsFalseForAllTypes(string? nif)
        {
            Assert.False(nifValidator.IsValid(nif));
            foreach (var type in Enum.GetValues<NIFType>())
                Assert.False(nifValidator.IsValid(nif, type));
        }

        [Theory]
        [InlineData("12345678Z", true)]
        [InlineData("54904865R", true)]
        [InlineData("44041799L", true)]
        [InlineData("25375691k", true)]
        [InlineData("A87692000", true)]
        [InlineData("W0236315H", true)]
        [InlineData("R8823632h", true)]
        [InlineData("Y8400821Q", true)]
        [InlineData("Z4476811G", true)]
        [InlineData("Y9255682J", true)]
        [InlineData("1234567A", false)]
        [InlineData("12345678I", false)]
        [InlineData("B1234567", false)]
        [InlineData("K12345678", false)]
        [InlineData("X12345678", false)]
        [InlineData("Y1234567@", false)]
        [InlineData("Z1234567O", false)]
        [InlineData("M1234567p", false)]
        [InlineData("N12345678", false)]
        [InlineData("W1234567X", false)]
        [InlineData(null, false)]
        public void IsValid_ShouldReturnExpectedResult(string nif, bool expectedResult)
            => Assert.Equal(expectedResult, nifValidator.IsValid(nif));

        [Theory]
        [InlineData("12345678Z", NIFType.NaturalPerson, true)]
        [InlineData("87654321X", NIFType.NaturalPerson, true)]
        [InlineData("00000000t", NIFType.NaturalPerson, true)]
        [InlineData("99999999R", NIFType.NaturalPerson, true)]
        [InlineData("N7685328B", NIFType.LegalPerson, true)]
        [InlineData("J16439358", NIFType.LegalPerson, true)]
        [InlineData("V01090885", NIFType.LegalPerson, true)]
        [InlineData("x1234567l", NIFType.Foreigner, true)]
        [InlineData("y1483305A", NIFType.Foreigner, true)]
        [InlineData("Z4586760J", NIFType.Foreigner, true)]
        [InlineData("12345678B", NIFType.NaturalPerson, false)]
        [InlineData("8765432X", NIFType.NaturalPerson, false)]
        [InlineData("00000000A", NIFType.NaturalPerson, false)]
        [InlineData("ABCDEFGHI", NIFType.NaturalPerson, false)]
        [InlineData(null, NIFType.NaturalPerson, false)]
        [InlineData("B12345", NIFType.LegalPerson, false)]
        [InlineData("12345678", NIFType.LegalPerson, false)]
        [InlineData("A8765432z", NIFType.LegalPerson, false)]
        [InlineData(null, NIFType.LegalPerson, false)]
        [InlineData("X1234567P", NIFType.Foreigner, false)]
        [InlineData("Y876543Z", NIFType.Foreigner, false)]
        [InlineData("W0000000T", NIFType.Foreigner, false)]
        [InlineData(null, NIFType.Foreigner, false)]
        public void IsValid_WithType_ShouldReturnExpectedResult(string nif, NIFType type, bool expectedResult)
            => Assert.Equal(expectedResult, nifValidator.IsValid(nif, type));
    }
}