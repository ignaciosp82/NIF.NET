using System.Text.RegularExpressions;

namespace NIF.NET
{
    public class NIFValidator
        : INIFValidator
    {
        public const string naturalPersonControlChars = "TRWAGMYFPDXBNJZSQVHLCKE";
        public const string legalPersonMustLetter = "PQRSWN";
        public const string legalPersonMustNumber = "ABEH";
        public const string legalPersonMustAny = "CDFGJUV";
        public const string legalPersonControlChars = "JABCDEFGHI";

        private static readonly Regex naturalPersonRegex = new Regex(@$"\A[0-9]{{8}}[{naturalPersonControlChars}]\z");
        private static readonly Regex foreignerRegex = new Regex(@$"\A[XYZ][0-9]{{7}}[{naturalPersonControlChars}]\z");
        private static readonly Regex legalPersonRegex = new Regex(@$"\A[{legalPersonMustLetter + legalPersonMustNumber + legalPersonMustAny}][0-9]{{7}}[0-9{legalPersonControlChars}]\z");

        private static readonly Regex specialPersonRegex = new Regex(@$"\A[KLM][0-9]{{7}}[{naturalPersonControlChars}]\z");

        public bool IsValid(string nif)
        {
            if (nif?.Length != 9)
                return false;

            nif = nif.ToUpperInvariant();
            return IsValidNaturalPerson(nif) || IsValidLegalPerson(nif) || IsValidForeigner(nif) || IsValidSpecialPerson(nif);
        }

        public bool IsValid(string nif, NIFType type)
        {
            if (nif?.Length != 9)
                return false;

            nif = nif.ToUpperInvariant();
            return type switch
            {
                NIFType.NaturalPerson => IsValidNaturalPerson(nif),
                NIFType.Foreigner => IsValidForeigner(nif),
                NIFType.LegalPerson => IsValidLegalPerson(nif),
                NIFType.SpecialPerson => IsValidSpecialPerson(nif),
                _ => false
            };
        }

        private static bool IsValidNaturalPerson(string nif)
            => naturalPersonRegex.IsMatch(nif)
                && HasPersonalControl(nif, 0, 0);

        private static bool IsValidForeigner(string nif)
            => foreignerRegex.IsMatch(nif)
                && HasPersonalControl(nif, 1, nif[0] - 'X');

        private static bool IsValidSpecialPerson(string nif)
            => specialPersonRegex.IsMatch(nif) && HasPersonalControl(nif, 1, 0);

        private static bool HasPersonalControl(string nif, int start, int prefix)
        {
            int number = prefix;
            for (int i = start; i < 8; i++)
                number = number * 10 + CharToInt(nif[i]);

            return naturalPersonControlChars[number % 23] == nif[^1];
        }

        private static bool IsValidLegalPerson(string nif)
        {
            if (!legalPersonRegex.IsMatch(nif))
            {
                return false;
            }

            var firstChar = nif[0];
            var controlChar = nif[^1];

            int sum = 0;
            for (int i = 1; i <= 7; i++)
            {
                int digit = CharToInt(nif[i]);
                if (i % 2 == 1)
                {
                    digit *= 2;
                    if (digit > 9)
                        digit -= 9;
                }
                sum += digit;
            }
            int controlNumber = (10 - sum % 10) % 10;

            return
                ((legalPersonMustLetter + legalPersonMustAny).Contains(firstChar) && legalPersonControlChars[controlNumber] == controlChar)
                || ((legalPersonMustNumber + legalPersonMustAny).Contains(firstChar) && CharToInt(controlChar) == controlNumber);
        }

        private static int CharToInt(char c)
            => c - '0';
    }
}
