using TheSingularityWorkshop.CommandAi;

namespace CommandAi.Tests;

public sealed class CommandExchangeTextCodecTests
{
    private static CommandAddressSpace Space() => new([
        new CommandAddressDescriptor(1, "context", CommandAddressAccess.Read, CommandValueKind.LiteralText, requiredInput: true),
        new CommandAddressDescriptor(2, "result", CommandAddressAccess.Write, CommandValueKind.IntegerIdentifier, requiredOutput: true,
            grammarDefinitionId: 42, grammarSchemaVersion: 3)
    ]);

    [Fact]
    public void Exchange_EncodesAndDecodesCanonicalBoundedJson()
    {
        var exchange = new CommandExchange(Guid.Parse("6e54ec9e-7d38-4f40-b2a1-4b1770d15c02"), Space(), [
            new CommandAddressValue(1, CommandValue.FromText("hello"))
        ]);
        var encoded = CommandExchangeTextCodec.Encode(exchange);
        var decoded = CommandExchangeTextCodec.DecodeExchange(encoded);
        Assert.Equal(encoded, CommandExchangeTextCodec.Encode(decoded));
        Assert.Equal(exchange.ExchangeId, decoded.ExchangeId);
        Assert.Equal("hello", Assert.Single(decoded.Inputs).Value.Text);
        Assert.Equal(42UL, decoded.AddressSpace.Addresses[1].GrammarDefinitionId);
        Assert.Equal(3U, decoded.AddressSpace.Addresses[1].GrammarSchemaVersion);
    }

    [Fact]
    public void Response_EncodesAndDecodesAndCorrelates()
    {
        var id = Guid.NewGuid();
        var space = Space();
        var request = new CommandExchange(id, space, [new CommandAddressValue(1, CommandValue.FromText("input"))]);
        var response = new CommandResponse(id, space, [new CommandAddressValue(2, CommandValue.FromIdentifier(99))]);
        var decoded = CommandExchangeTextCodec.DecodeResponse(CommandExchangeTextCodec.Encode(response));
        decoded.ValidateFor(request);
        Assert.Equal(99UL, Assert.Single(decoded.Outputs).Value.Identifier);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{\"protocol\":\"CommandAi/1\",\"protocol\":\"CommandAi/1\"}")]
    [InlineData("{\"protocol\":\"CommandAi/1\",\"kind\":\"exchange\",\"exchangeId\":\"00000000-0000-0000-0000-000000000000\",\"addresses\":[],\"inputs\":[],\"extra\":1}")]
    public void Decode_RejectsMalformedDuplicateOrUnknownProperties(string json) =>
        Assert.Throws<FormatException>(() => CommandExchangeTextCodec.DecodeExchange(json));

    [Fact]
    public void Decode_RejectsUnknownAddressDescriptorFields()
    {
        var json = "{\"protocol\":\"CommandAi/1\",\"kind\":\"exchange\",\"exchangeId\":\"6e54ec9e-7d38-4f40-b2a1-4b1770d15c02\",\"addresses\":[{\"addressId\":1,\"name\":\"x\",\"access\":\"read\",\"valueKind\":\"literalText\",\"requiredInput\":false,\"requiredOutput\":false,\"surprise\":true}],\"inputs\":[]}";
        Assert.Throws<FormatException>(() => CommandExchangeTextCodec.DecodeExchange(json));
    }

    [Fact]
    public void Decode_RejectsWrongEnvelopeKind()
    {
        var response = CommandExchangeTextCodec.Encode(new CommandResponse(Guid.NewGuid(), Space(), [
            new CommandAddressValue(2, CommandValue.FromIdentifier(1))
        ]));
        Assert.Throws<FormatException>(() => CommandExchangeTextCodec.DecodeExchange(response));
    }

    [Fact]
    public void Decode_RejectsEnvelopeAboveConfiguredLimit() =>
        Assert.Throws<FormatException>(() => CommandExchangeTextCodec.DecodeExchange(new string(' ', CommandExchangeTextCodec.MaxEnvelopeCharacters + 1)));

    [Fact]
    public void Encode_RejectsEnvelopeAboveConfiguredLimit()
    {
        var addresses = Enumerable.Range(1, 16)
            .Select(i => new CommandAddressDescriptor((ulong)i, $"a{i}", CommandAddressAccess.Read, CommandValueKind.LiteralText));
        var space = new CommandAddressSpace(addresses);
        var exchange = new CommandExchange(Guid.NewGuid(), space,
            Enumerable.Range(1, 16).Select(i => new CommandAddressValue((ulong)i,
                CommandValue.FromText(new string('x', CommandLimits.MaxLiteralCharacters)))));
        Assert.Throws<ArgumentException>(() => CommandExchangeTextCodec.Encode(exchange));
    }

    [Fact]
    public void Encode_RejectsHeavilyEscapedEnvelopeWithinBoundedSerializationBuffer()
    {
        var addresses = Enumerable.Range(1, 16)
            .Select(i => new CommandAddressDescriptor((ulong)i, $"a{i}", CommandAddressAccess.Read, CommandValueKind.LiteralText));
        var space = new CommandAddressSpace(addresses);
        var exchange = new CommandExchange(Guid.NewGuid(), space,
            Enumerable.Range(1, 16).Select(i => new CommandAddressValue((ulong)i,
                CommandValue.FromText(new string('\0', CommandLimits.MaxLiteralCharacters)))));

        Assert.Throws<ArgumentException>(() => CommandExchangeTextCodec.Encode(exchange));
    }

    private static string Envelope(string kind, string valueName, string addresses, string values) =>
        "{\"protocol\":\"CommandAi/1\",\"kind\":\"" + kind +
        "\",\"exchangeId\":\"6e54ec9e-7d38-4f40-b2a1-4b1770d15c02\",\"addresses\":[" +
        addresses + "],\"" + valueName + "\":[" + values + "]}";

    [Fact]
    public void DecodeExchange_RejectsInvalidAddressValueSetsAtTheWireBoundary()
    {
        const string requiredRead = """{"addressId":1,"name":"context","access":"read","valueKind":"literalText","requiredInput":true,"requiredOutput":false}""";
        const string optionalRead = """{"addressId":1,"name":"context","access":"read","valueKind":"literalText","requiredInput":false,"requiredOutput":false}""";
        const string writeOnly = """{"addressId":1,"name":"result","access":"write","valueKind":"literalText","requiredInput":false,"requiredOutput":false}""";
        const string validText = """{"addressId":1,"kind":"literalText","text":"value"}""";

        var invalid = new[]
        {
            Envelope("exchange", "inputs", requiredRead, ""),
            Envelope("exchange", "inputs", optionalRead, validText + "," + validText),
            Envelope("exchange", "inputs", optionalRead, """{"addressId":99,"kind":"literalText","text":"unknown"}"""),
            Envelope("exchange", "inputs", writeOnly, validText),
            Envelope("exchange", "inputs", optionalRead, """{"addressId":1,"kind":"integerIdentifier","identifier":7}"""),
            Envelope("exchange", "inputs", optionalRead, """{"addressId":1,"kind":"literalText","text":"value","extra":true}""")
        };

        foreach (var json in invalid)
            Assert.Throws<FormatException>(() => CommandExchangeTextCodec.DecodeExchange(json));
    }

    [Fact]
    public void DecodeResponse_RejectsInvalidAddressValueSetsAtTheWireBoundary()
    {
        const string requiredWrite = """{"addressId":1,"name":"result","access":"write","valueKind":"integerIdentifier","requiredInput":false,"requiredOutput":true}""";
        const string optionalWrite = """{"addressId":1,"name":"result","access":"write","valueKind":"integerIdentifier","requiredInput":false,"requiredOutput":false}""";
        const string readOnly = """{"addressId":1,"name":"context","access":"read","valueKind":"integerIdentifier","requiredInput":false,"requiredOutput":false}""";
        const string validIdentifier = """{"addressId":1,"kind":"integerIdentifier","identifier":7}""";

        var invalid = new[]
        {
            Envelope("response", "outputs", requiredWrite, ""),
            Envelope("response", "outputs", optionalWrite, validIdentifier + "," + validIdentifier),
            Envelope("response", "outputs", optionalWrite, """{"addressId":99,"kind":"integerIdentifier","identifier":7}"""),
            Envelope("response", "outputs", readOnly, validIdentifier),
            Envelope("response", "outputs", optionalWrite, """{"addressId":1,"kind":"literalText","text":"wrong-kind"}""")
        };

        foreach (var json in invalid)
            Assert.Throws<FormatException>(() => CommandExchangeTextCodec.DecodeResponse(json));
    }

}
