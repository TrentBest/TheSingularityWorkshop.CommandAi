namespace TheSingularityWorkshop.CommandAi;

/// <summary>Identifies the representation used by a command argument value.</summary>
public enum CommandValueKind
{
    /// <summary>An opaque positive integer identity whose meaning is defined by the consuming application.</summary>
    IntegerIdentifier = 0,
    /// <summary>A bounded literal string carried without application-specific interpretation.</summary>
    LiteralText = 1
}

/// <summary>A typed argument value. Integer identifiers are opaque; this package does not resolve their meaning.</summary>
public sealed record CommandValue
{
    private CommandValue(CommandValueKind kind, ulong? identifier, string? text) { Kind = kind; Identifier = identifier; Text = text; }
    /// <summary>Gets the active representation kind.</summary>
    public CommandValueKind Kind { get; }
    /// <summary>Gets the positive identifier when <see cref="Kind"/> is <see cref="CommandValueKind.IntegerIdentifier"/>.</summary>
    public ulong? Identifier { get; }
    /// <summary>Gets the literal text when <see cref="Kind"/> is <see cref="CommandValueKind.LiteralText"/>.</summary>
    public string? Text { get; }
    /// <summary>Creates a value containing an opaque positive integer identifier.</summary>
    /// <param name="identifier">The application-defined identity; it is not resolved by CommandAi.</param>
    /// <returns>An immutable identifier value.</returns>
    public static CommandValue FromIdentifier(ulong identifier)
    {
        if (identifier <= 0) throw new ArgumentOutOfRangeException(nameof(identifier), "Identifiers must be positive.");
        return new(CommandValueKind.IntegerIdentifier, identifier, null);
    }
    /// <summary>Creates a value containing bounded, non-empty literal text.</summary>
    /// <param name="text">The literal text to preserve.</param>
    /// <returns>An immutable text value.</returns>
    public static CommandValue FromText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Literal text cannot be empty or whitespace.", nameof(text));
        if (text.Length > CommandLimits.MaxLiteralCharacters)
            throw new ArgumentException($"Literal text cannot exceed {CommandLimits.MaxLiteralCharacters} characters.", nameof(text));
        return new(CommandValueKind.LiteralText, null, text);
    }
}