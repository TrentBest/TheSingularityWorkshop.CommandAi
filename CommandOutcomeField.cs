namespace TheSingularityWorkshop.CommandAi;

/// <summary>Declares one field in an expected command outcome contract.</summary>
/// <remarks>The field identity and value kind are opaque declarations, not an execution result.</remarks>
public sealed record CommandOutcomeField
{
    /// <summary>Declares one typed field in an expected-outcome shape.</summary>
    /// <param name="fieldId">A positive application-defined field identity.</param>
    /// <param name="valueKind">The required representation kind.</param>
    /// <param name="required">Whether the field must be present in a conforming outcome.</param>
    public CommandOutcomeField(ulong fieldId, CommandValueKind valueKind, bool required = true)
    {
        if (fieldId == 0)
            throw new ArgumentOutOfRangeException(nameof(fieldId), "Outcome field identifiers must be positive.");
        if (!Enum.IsDefined(valueKind))
            throw new ArgumentOutOfRangeException(nameof(valueKind), "The outcome field value kind is not supported.");

        FieldId = fieldId;
        ValueKind = valueKind;
        Required = required;
    }

    /// <summary>Application-owned outcome field identity.</summary>
    public ulong FieldId { get; }

    /// <summary>Expected representation kind for the field value.</summary>
    public CommandValueKind ValueKind { get; }

    /// <summary>Whether the field must be present in a conforming outcome.</summary>
    public bool Required { get; }
}
