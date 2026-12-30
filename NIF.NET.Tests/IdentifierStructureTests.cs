namespace NIF.NET.Tests;

public class IdentifierStructureTests
{
    private readonly INIFValidator validator = new NIFValidator();

    [Fact]
    public void EntityPrefixSet()
    {
        // Orden EHA/451/2008, articles 3, 4 and 5 respectively.
        const string prefixes = "ABCDEFGHJPQRSUV" + "N" + "W";
        for (char prefix = 'A'; prefix <= 'Z'; prefix++)
        {
            // 1234567 has control 4 or D. Check the prefix independently
            // of which control representation the implementation accepts.
            bool accepted = validator.IsValid($"{prefix}12345674", NIFType.LegalPerson)
                || validator.IsValid($"{prefix}1234567D", NIFType.LegalPerson);
            Assert.Equal(prefixes.Contains(prefix), accepted);

            for (int position = 1; position <= 7; position++)
            {
                var body = $"{prefix}1234567".ToCharArray();
                body[position] = 'A';
                Assert.False(validator.IsValid(new string(body) + "4", NIFType.LegalPerson));
                Assert.False(validator.IsValid(new string(body) + "D", NIFType.LegalPerson));
            }
        }
    }

    [Theory]
    [InlineData('K')]
    [InlineData('L')]
    [InlineData('M')]
    public void SpecialNumericScope(char prefix)
    {
        Assert.True(validator.IsValid($"{prefix}1234567L", NIFType.SpecialPerson));
        Assert.False(validator.IsValid($"{prefix}12345674", NIFType.SpecialPerson));
        for (int position = 1; position <= 7; position++)
        {
            var input = $"{prefix}1234567L".ToCharArray();
            input[position] = 'A';
            Assert.False(validator.IsValid(new string(input)));
            Assert.False(validator.IsValid(new string(input), NIFType.SpecialPerson));
        }
    }
}
