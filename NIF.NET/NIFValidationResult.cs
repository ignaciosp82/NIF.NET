#nullable enable
namespace NIF.NET
{
    public enum NIFValidationError
    {
        None,
        MissingInput,
        InvalidLength,
        InvalidBody,
        TypeMismatch,
        InvalidControlCharacter,
        RejectedByValidator
    }

    /// <summary>A validation outcome that does not retain the supplied identifier.</summary>
    public sealed class NIFValidationResult
    {
        internal NIFValidationResult(NIFValidationError error, NIFType? type = null,
            char? expectedControlCharacter = null)
        {
            Error = error;
            Type = type;
            ExpectedControlCharacter = expectedControlCharacter;
        }

        public bool IsValid => Error == NIFValidationError.None;
        public NIFValidationError Error { get; }

        /// <summary>The type inferred from the body, even if the control is incorrect.</summary>
        public NIFType? Type { get; }

        /// <summary>A suggested replacement only for an incorrect control.</summary>
        public char? ExpectedControlCharacter { get; }
    }
}
