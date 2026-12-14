namespace TheSingularityWorkshop.CommandAi;

/// <summary>A command parameter paired with an integer value identity or literal text.</summary>
public sealed record CommandArgument
{
    /// <summary>Creates an argument bound to one positive parameter identifier.</summary>
    /// <param name="parameterId">Application-defined parameter identity.</param>
    /// <param name="value">The immutable typed value supplied for the parameter.</param>
    public CommandArgument(ulong parameterId, CommandValue value)
    {
        if (parameterId <= 0) throw new ArgumentOutOfRangeException(nameof(parameterId), "Parameter identifiers must be positive.");
        ParameterId = parameterId;
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }
    /// <summary>Gets the application-defined parameter identity.</summary>
    public ulong ParameterId { get; }
    /// <summary>Gets the typed identifier or literal value.</summary>
    public CommandValue Value { get; }
}