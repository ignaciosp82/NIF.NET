#nullable enable
using System;

namespace NIF.NET
{
    public static class NIFValidatorExtensions
    {
        /// <summary>Diagnoses a compact identifier without changing or retaining the input.</summary>
        public static NIFValidationResult Validate(this INIFValidator validator, string? nif,
            NIFType? requiredType = null)
        {
            if (validator == null)
                throw new ArgumentNullException(nameof(validator));
            if (string.IsNullOrEmpty(nif))
                return new NIFValidationResult(NIFValidationError.MissingInput);
            if (nif.Length != 9)
                return new NIFValidationResult(NIFValidationError.InvalidLength);

            var body = nif.AsSpan(0, 8);
            var type = NIFValidator.ClassifyBody(body);
            if (!type.HasValue)
                return new NIFValidationResult(NIFValidationError.InvalidBody);
            if (requiredType.HasValue && type != requiredType)
                return new NIFValidationResult(NIFValidationError.TypeMismatch, type);

            var actual = char.ToUpperInvariant(nif[8]);
            var expected = NIFValidator.Control(body, type.Value, char.IsLetter(actual));
            if (actual != expected)
                return new NIFValidationResult(NIFValidationError.InvalidControlCharacter, type, expected);

            bool accepted = requiredType.HasValue
                ? validator.IsValid(nif, type.Value)
                : validator.IsValid(nif);
            return new NIFValidationResult(accepted ? NIFValidationError.None
                : NIFValidationError.RejectedByValidator, type);
        }

        /// <summary>Returns the type of a valid compact identifier, or null.</summary>
        public static NIFType? GetNIFType(this INIFValidator validator, string? nif)
        {
            if (validator == null)
                throw new ArgumentNullException(nameof(validator));
            if (nif == null || nif.Length != 9)
                return null;

            var type = NIFValidator.ClassifyBody(nif.AsSpan(0, 8));
            return type.HasValue && validator.IsValid(nif, type.Value) ? type : null;
        }

        /// <summary>Returns the control for an eight-character body, or null for unsupported input.</summary>
        /// <param name="validator">The validator instance.</param>
        /// <param name="body">The identifier without its final character.</param>
        /// <param name="preferLetter">Prefer a letter when both entity controls are allowed.</param>
        public static char? CalculateControlCharacter(this INIFValidator validator, string? body,
            bool preferLetter = false)
        {
            if (validator == null)
                throw new ArgumentNullException(nameof(validator));
            if (body == null || body.Length != 8)
                return null;

            var type = NIFValidator.ClassifyBody(body.AsSpan());
            return type.HasValue ? NIFValidator.Control(body.AsSpan(), type.Value, preferLetter) : (char?)null;
        }

        /// <summary>Removes ASCII spaces, periods and hyphens, then uppercases without validating.</summary>
        public static string? Normalize(this INIFValidator validator, string? nif)
        {
            if (validator == null)
                throw new ArgumentNullException(nameof(validator));
            return nif?.Replace(" ", "").Replace(".", "").Replace("-", "").ToUpperInvariant();
        }
    }
}
