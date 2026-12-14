namespace TheSingularityWorkshop.CommandAi;

/// <summary>Declares whether an address may be supplied to or returned from an exchange.</summary>
[Flags]
public enum CommandAddressAccess
{
    /// <summary>The descriptor grants neither input nor output participation.</summary>
    None = 0,
    /// <summary>The address may be supplied as an exchange input.</summary>
    Read = 1,
    /// <summary>The address may be populated as an exchange response output.</summary>
    Write = 2,
    /// <summary>The address may be used for both inputs and outputs.</summary>
    ReadWrite = Read | Write
}

/// <summary>
/// Describes an application-owned value slot. The address is a contract identifier, never a
/// pointer or permission to access application memory.
/// </summary>
public sealed record CommandAddressDescriptor
{
    /// <summary>Creates a validated descriptor for one application-owned value slot.</summary>
    /// <param name="addressId">A positive, stable identity within the address space.</param>
    /// <param name="name">A human-readable slot name.</param>
    /// <param name="access">Whether the slot accepts inputs, outputs, or both.</param>
    /// <param name="valueKind">The only value representation accepted for this slot.</param>
    /// <param name="requiredInput">Whether every exchange must supply this readable slot.</param>
    /// <param name="requiredOutput">Whether every response must supply this writable slot.</param>
    /// <param name="description">Optional descriptive text for observers.</param>
    /// <param name="grammarDefinitionId">Optional opaque GrammarAi definition identity.</param>
    /// <param name="grammarSchemaVersion">Optional opaque GrammarAi schema version paired with the definition identity.</param>
    public CommandAddressDescriptor(
        ulong addressId,
        string name,
        CommandAddressAccess access,
        CommandValueKind valueKind,
        bool requiredInput = false,
        bool requiredOutput = false,
        string? description = null,
        ulong? grammarDefinitionId = null,
        uint? grammarSchemaVersion = null)
    {
        if (addressId == 0) throw new ArgumentOutOfRangeException(nameof(addressId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Address name is required.", nameof(name));
        if (name.Length > 256) throw new ArgumentException("Address name cannot exceed 256 characters.", nameof(name));
        if (description?.Length > 4096) throw new ArgumentException("Description cannot exceed 4096 characters.", nameof(description));
        if (access is CommandAddressAccess.None || (access & ~CommandAddressAccess.ReadWrite) != 0)
            throw new ArgumentOutOfRangeException(nameof(access));
        if (valueKind is not (CommandValueKind.IntegerIdentifier or CommandValueKind.LiteralText))
            throw new ArgumentOutOfRangeException(nameof(valueKind));
        if (requiredInput && (access & CommandAddressAccess.Read) == 0)
            throw new ArgumentException("A required input address must be readable.", nameof(requiredInput));
        if (requiredOutput && (access & CommandAddressAccess.Write) == 0)
            throw new ArgumentException("A required output address must be writable.", nameof(requiredOutput));
        if (grammarDefinitionId.HasValue != grammarSchemaVersion.HasValue)
            throw new ArgumentException("Grammar definition ID and schema version must be supplied together.");
        if (grammarDefinitionId == 0 || grammarSchemaVersion == 0)
            throw new ArgumentOutOfRangeException(nameof(grammarDefinitionId), "Grammar identifiers and schema versions must be positive.");

        AddressId = addressId;
        Name = name;
        Access = access;
        ValueKind = valueKind;
        RequiredInput = requiredInput;
        RequiredOutput = requiredOutput;
        Description = description;
        GrammarDefinitionId = grammarDefinitionId;
        GrammarSchemaVersion = grammarSchemaVersion;
    }

    /// <summary>Gets the positive address identity; it is not a memory pointer.</summary>
    /// <summary>Gets the address identity associated with the value.</summary>
    public ulong AddressId { get; }
    /// <summary>Gets the display name of the application-owned slot.</summary>
    public string Name { get; }
    /// <summary>Gets the permitted input/output participation.</summary>
    public CommandAddressAccess Access { get; }
    /// <summary>Gets the required typed value representation.</summary>
    public CommandValueKind ValueKind { get; }
    /// <summary>Gets whether an exchange must include this readable slot.</summary>
    public bool RequiredInput { get; }
    /// <summary>Gets whether a response must include this writable slot.</summary>
    public bool RequiredOutput { get; }
    /// <summary>Gets optional observer-facing descriptive text.</summary>
    public string? Description { get; }
    /// <summary>Opaque GrammarAi definition identity; CommandAi does not resolve or validate it.</summary>
    public ulong? GrammarDefinitionId { get; }
    /// <summary>Opaque GrammarAi schema version paired with <see cref="GrammarDefinitionId"/>.</summary>
    public uint? GrammarSchemaVersion { get; }
}

/// <summary>An immutable, application-defined collection of address descriptors.</summary>
public sealed class CommandAddressSpace
{
    /// <summary>Maximum number of descriptors accepted in one address space.</summary>
    public const int MaxAddresses = 1024;
    private readonly IReadOnlyDictionary<ulong, CommandAddressDescriptor> _byId;

    /// <summary>Creates an immutable snapshot of unique application-owned address descriptors.</summary>
    /// <param name="addresses">The non-empty descriptor sequence to snapshot.</param>
    public CommandAddressSpace(IEnumerable<CommandAddressDescriptor> addresses)
    {
        ArgumentNullException.ThrowIfNull(addresses);
        var snapshot = addresses.Take(MaxAddresses + 1).ToArray();
        if (snapshot.Length == 0) throw new ArgumentException("An address space cannot be empty.", nameof(addresses));
        if (snapshot.Length > MaxAddresses) throw new ArgumentException($"An address space cannot exceed {MaxAddresses} descriptors.", nameof(addresses));
        if (snapshot.Any(x => x is null)) throw new ArgumentException("Address descriptors cannot contain null.", nameof(addresses));
        var map = new Dictionary<ulong, CommandAddressDescriptor>();
        foreach (var address in snapshot)
            if (!map.TryAdd(address.AddressId, address))
                throw new ArgumentException($"Duplicate address ID {address.AddressId}.", nameof(addresses));
        Addresses = Array.AsReadOnly(snapshot);
        _byId = map;
    }

    /// <summary>Gets the immutable descriptors in their declared order.</summary>
    public IReadOnlyList<CommandAddressDescriptor> Addresses { get; }

    internal CommandAddressDescriptor Get(ulong addressId) =>
        _byId.TryGetValue(addressId, out var descriptor)
            ? descriptor
            : throw new ArgumentException($"Address {addressId} is not declared in this address space.");
}

/// <summary>Binds a declared address identifier to a typed value; it does not read or write host memory.</summary>
public sealed record CommandAddressValue
{
    /// <summary>Binds a typed value to a declared address identity without accessing host memory.</summary>
    /// <param name="addressId">The positive address identity.</param>
    /// <param name="value">The immutable typed value.</param>
    public CommandAddressValue(ulong addressId, CommandValue value)
    {
        if (addressId == 0) throw new ArgumentOutOfRangeException(nameof(addressId));
        ArgumentNullException.ThrowIfNull(value);
        AddressId = addressId;
        Value = value;
    }

    /// <summary>Gets the address identity associated with the value.</summary>
    public ulong AddressId { get; }
    /// <summary>Gets the typed value associated with the address.</summary>
    public CommandValue Value { get; }
}

/// <summary>A correlated request/context exchange against an application-defined address space.</summary>
public sealed class CommandExchange
{
    /// <summary>Maximum number of values accepted in one exchange or response.</summary>
    public const int MaxValues = 1024;

    /// <summary>Creates an immutable, correlated request snapshot and validates its readable inputs.</summary>
    /// <param name="exchangeId">A non-empty correlation identity shared with the response.</param>
    /// <param name="addressSpace">The application-defined descriptors governing the exchange.</param>
    /// <param name="inputs">Typed values supplied for readable addresses.</param>
    public CommandExchange(Guid exchangeId, CommandAddressSpace addressSpace, IEnumerable<CommandAddressValue> inputs)
    {
        if (exchangeId == Guid.Empty) throw new ArgumentException("Exchange ID cannot be empty.", nameof(exchangeId));
        ArgumentNullException.ThrowIfNull(addressSpace);
        ArgumentNullException.ThrowIfNull(inputs);
        var snapshot = inputs.Take(MaxValues + 1).ToArray();
        ValidateValues(addressSpace, snapshot, CommandAddressAccess.Read, true);
        ExchangeId = exchangeId;
        AddressSpace = addressSpace;
        Inputs = Array.AsReadOnly(snapshot);
    }

    /// <summary>Gets the non-empty request/response correlation identity.</summary>
    public Guid ExchangeId { get; }
    /// <summary>Gets the immutable address descriptor snapshot governing this exchange.</summary>
    public CommandAddressSpace AddressSpace { get; }
    /// <summary>Gets the immutable typed input values in supplied order.</summary>
    public IReadOnlyList<CommandAddressValue> Inputs { get; }

    internal static void ValidateValues(
        CommandAddressSpace addressSpace,
        CommandAddressValue[] values,
        CommandAddressAccess requiredAccess,
        bool validateRequired)
    {
        if (values.Length > MaxValues) throw new ArgumentException($"An exchange cannot contain more than {MaxValues} values.", nameof(values));
        if (values.Any(x => x is null)) throw new ArgumentException("Address values cannot contain null.", nameof(values));
        var seen = new HashSet<ulong>();
        foreach (var item in values)
        {
            if (!seen.Add(item.AddressId)) throw new ArgumentException($"Duplicate address value {item.AddressId}.", nameof(values));
            var descriptor = addressSpace.Get(item.AddressId);
            if ((descriptor.Access & requiredAccess) == 0)
                throw new ArgumentException($"Address {item.AddressId} is not declared for {requiredAccess.ToString().ToLowerInvariant()} access.", nameof(values));
            if (item.Value.Kind != descriptor.ValueKind)
                throw new ArgumentException($"Value kind does not match address {item.AddressId}.", nameof(values));
        }

        if (validateRequired)
        {
            foreach (var descriptor in addressSpace.Addresses)
            {
                var required = requiredAccess == CommandAddressAccess.Read ? descriptor.RequiredInput : descriptor.RequiredOutput;
                if (required && !seen.Contains(descriptor.AddressId))
                    throw new ArgumentException($"Required address {descriptor.AddressId} was not supplied.", nameof(values));
            }
        }
    }
}

/// <summary>A correlated response containing values for writable addresses in the originating exchange.</summary>
public sealed class CommandResponse
{
    /// <summary>Creates an immutable response snapshot and validates its writable outputs.</summary>
    /// <param name="exchangeId">The correlation identity of the originating exchange.</param>
    /// <param name="addressSpace">The descriptor snapshot against which outputs are validated.</param>
    /// <param name="outputs">Typed values supplied for writable addresses.</param>
    public CommandResponse(Guid exchangeId, CommandAddressSpace addressSpace, IEnumerable<CommandAddressValue> outputs)
    {
        if (exchangeId == Guid.Empty) throw new ArgumentException("Exchange ID cannot be empty.", nameof(exchangeId));
        ArgumentNullException.ThrowIfNull(addressSpace);
        ArgumentNullException.ThrowIfNull(outputs);
        var snapshot = outputs.Take(CommandExchange.MaxValues + 1).ToArray();
        CommandExchange.ValidateValues(addressSpace, snapshot, CommandAddressAccess.Write, true);
        ExchangeId = exchangeId;
        AddressSpace = addressSpace;
        Outputs = Array.AsReadOnly(snapshot);
    }

    /// <summary>Gets the non-empty request/response correlation identity.</summary>
    public Guid ExchangeId { get; }
    /// <summary>Gets the immutable address descriptor snapshot governing this response.</summary>
    public CommandAddressSpace AddressSpace { get; }
    /// <summary>Gets the immutable typed output values in supplied order.</summary>
    public IReadOnlyList<CommandAddressValue> Outputs { get; }

    /// <summary>Ensures a response belongs to the request it is being paired with.</summary>
    public void ValidateFor(CommandExchange exchange)
    {
        ArgumentNullException.ThrowIfNull(exchange);
        if (ExchangeId != exchange.ExchangeId)
            throw new ArgumentException("Response exchange ID does not match the request.", nameof(exchange));
        if (!AddressSpace.Addresses.SequenceEqual(exchange.AddressSpace.Addresses))
            throw new ArgumentException("Response address-space descriptors do not match the originating exchange.", nameof(exchange));
    }
}
