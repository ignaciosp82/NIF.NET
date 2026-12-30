using System;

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

        public bool IsValid(string nif)
            => ValidateCompact(nif, null);

        public bool IsValid(string nif, NIFType type)
            => ValidateCompact(nif, type);

        private static bool ValidateCompact(string nif, NIFType? requiredType)
        {
            if (nif?.Length != 9)
                return false;

            var body = nif.AsSpan(0, 8);
            var type = ClassifyBody(body);
            if (!type.HasValue || (requiredType.HasValue && type != requiredType))
                return false;

            char control = char.ToUpperInvariant(nif[8]);
            return Control(body, type.Value, char.IsLetter(control)) == control;
        }

        internal static NIFType? ClassifyBody(ReadOnlySpan<char> body)
        {
            for (int i = 1; i < body.Length; i++)
            {
                if (body[i] < '0' || body[i] > '9')
                    return null;
            }

            char prefix = char.ToUpperInvariant(body[0]);
            if (prefix >= '0' && prefix <= '9')
                return NIFType.NaturalPerson;
            if ("XYZ".Contains(prefix))
                return NIFType.Foreigner;
            if ("KLM".Contains(prefix))
                return NIFType.SpecialPerson;
            if ((legalPersonMustLetter + legalPersonMustNumber + legalPersonMustAny).Contains(prefix))
                return NIFType.LegalPerson;
            return null;
        }

        internal static char Control(ReadOnlySpan<char> body, NIFType type, bool preferLetter)
        {
            char prefix = char.ToUpperInvariant(body[0]);
            if (type == NIFType.LegalPerson)
            {
                int value = EntityControlNumber(body);
                bool letter = legalPersonMustLetter.Contains(prefix)
                    || (preferLetter && legalPersonMustAny.Contains(prefix));
                return letter ? legalPersonControlChars[value] : (char)('0' + value);
            }

            int number = type switch
            {
                NIFType.NaturalPerson => prefix - '0',
                NIFType.Foreigner => prefix - 'X',
                _ => 0
            };
            for (int i = 1; i < body.Length; i++)
                number = number * 10 + (body[i] - '0');

            return naturalPersonControlChars[number % 23];
        }

        private static int EntityControlNumber(ReadOnlySpan<char> body)
        {
            int sum = 0;
            for (int i = 1; i <= 7; i++)
            {
                int digit = body[i] - '0';
                if (i % 2 == 1)
                {
                    digit *= 2;
                    digit = digit / 10 + digit % 10;
                }
                sum += digit;
            }
            return (10 - sum % 10) % 10;
        }
    }
}
