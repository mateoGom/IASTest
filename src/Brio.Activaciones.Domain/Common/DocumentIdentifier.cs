using System.Text.RegularExpressions;

namespace Brio.Activaciones.Domain.Common;

public sealed record DocumentIdentifier
{
    private static readonly Regex DigitsOnly = new("^[0-9]+$", RegexOptions.Compiled);
    private static readonly Regex PassportCharacters = new("^[A-Za-z0-9]+$", RegexOptions.Compiled);

    private DocumentIdentifier(DocumentType type, string number)
    {
        Type = type;
        Number = number;
    }

    public DocumentType Type { get; }

    public string Number { get; }

    public static DocumentIdentifier Create(DocumentType type, string number)
    {
        var normalizedNumber = number?.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(normalizedNumber))
        {
            throw new DomainException("Document number is required.");
        }

        var isValid = type switch
        {
            DocumentType.Cc => HasLengthAndDigits(normalizedNumber, 6, 10),
            DocumentType.Ce => HasLengthAndDigits(normalizedNumber, 6, 7),
            DocumentType.Ppt => HasLengthAndDigits(normalizedNumber, 6, 8),
            DocumentType.Pa => normalizedNumber.Length is >= 5 and <= 12
                && PassportCharacters.IsMatch(normalizedNumber),
            _ => false
        };

        if (!isValid)
        {
            throw new DomainException($"Document number is invalid for document type '{type}'.");
        }

        return new DocumentIdentifier(type, normalizedNumber);
    }

    public override string ToString() => $"{Type}:{Number}";

    private static bool HasLengthAndDigits(string value, int minimum, int maximum) =>
        value.Length >= minimum && value.Length <= maximum && DigitsOnly.IsMatch(value);
}
