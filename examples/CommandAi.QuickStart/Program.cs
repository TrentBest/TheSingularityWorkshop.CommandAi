using TheSingularityWorkshop.CommandAi;

// Propose bounded intent. These application-owned IDs have no meaning to CommandAi.
var proposal = new CommandProposalBuilder()
    .AddCommand(1001, command => command
        .WithIdentifier(parameterId: 2001, valueId: 42)
        .WithText(parameterId: 2002, value: "resource"))
    .AddCommand(1002, command => command.WithText(parameterId: 2003, value: "Diagnostics"))
    .AddCommand(
        commandId: Guid.Parse("2d2c4f5e-5e0c-4e8f-a57a-7d31e12d4b10"),
        actionId: 1003,
        target: CommandValue.FromText("repository-id"),
        scope: CommandValue.FromText("isolated-feature-branch"),
        idempotencyKey: "quickstart-operation-001",
        outcomeContract: new CommandOutcomeContract(700, [
            new CommandOutcomeField(701, CommandValueKind.LiteralText)
        ]),
        configure: command => command
            .WithText(parameterId: 2004, value: "src/Program.cs")
            .WithPrecondition("TheSingularityWorkshop.GrammarAi.Observer@1", "candidate.sha == expected.sha")
            // Opaque transport fixture only; this sample does not claim grammar validity.
            .WithGrammarBody(new CommandGrammarBody(1, [0x01, 0x02, 0x03, 0x04])))
    .Build();

var proposalWire = CommandAiTextCodec.Encode(proposal);
var decodedProposal = CommandAiTextCodec.Decode(proposalWire);
var decodedBody = decodedProposal.Commands[2].GrammarBody
    ?? throw new InvalidOperationException("Expected the enriched command's opaque body.");
if (!decodedBody.Payload.Span.SequenceEqual(new byte[] { 0x01, 0x02, 0x03, 0x04 }))
    throw new InvalidOperationException("The opaque GrammarAi body bytes did not round-trip.");

Console.WriteLine(proposalWire);
Console.WriteLine($"Decoded {decodedProposal.Commands.Count} proposed command(s), including {decodedProposal.Commands.Count(command => command.HasAtomicContract)} enriched atomic command(s).");
Console.WriteLine($"Opaque GrammarAi wire version {decodedBody.GrammarWireVersion} preserved {decodedBody.Payload.Length} bytes without parsing them.");

// Declare the context the application exposes and the typed response slot it accepts.
var addressSpace = new CommandAddressSpace([
    new CommandAddressDescriptor(1, "resource-context", CommandAddressAccess.Read, CommandValueKind.LiteralText, requiredInput: true),
    new CommandAddressDescriptor(2, "diagnostic-code", CommandAddressAccess.Write, CommandValueKind.IntegerIdentifier, requiredOutput: true)
]);
var exchangeId = Guid.Parse("6e54ec9e-7d38-4f40-b2a1-4b1770d15c02");
var exchange = new CommandExchange(exchangeId, addressSpace, [
    new CommandAddressValue(1, CommandValue.FromText("resource"))
]);
var exchangeWire = CommandExchangeTextCodec.Encode(exchange);
var decodedExchange = CommandExchangeTextCodec.DecodeExchange(exchangeWire);

// Round-trip a response and verify its local correlation to the originating request.
var response = new CommandResponse(exchangeId, addressSpace, [
    new CommandAddressValue(2, CommandValue.FromIdentifier(7001))
]);
var responseWire = CommandExchangeTextCodec.Encode(response);
var decodedResponse = CommandExchangeTextCodec.DecodeResponse(responseWire);
decodedResponse.ValidateFor(decodedExchange);

Console.WriteLine();
Console.WriteLine($"Exchange {decodedExchange.ExchangeId:D} supplied {decodedExchange.Inputs.Count} input value(s).");
Console.WriteLine($"Correlated response contains {decodedResponse.Outputs.Count} output value(s).");
Console.WriteLine("This demonstrates representation and correlation only: no provider call, host-memory access, authorization, or execution occurs.");
