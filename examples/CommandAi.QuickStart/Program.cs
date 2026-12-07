using TheSingularityWorkshop.CommandAi;

// Propose bounded intent. These application-owned IDs have no meaning to CommandAi.
var proposal = new CommandProposalBuilder()
    .AddCommand(1001, command => command
        .WithIdentifier(parameterId: 2001, valueId: 42)
        .WithText(parameterId: 2002, value: "resource"))
    .AddCommand(1002, command => command.WithText(parameterId: 2003, value: "Diagnostics"))
    .Build();

var proposalWire = CommandAiTextCodec.Encode(proposal);
Console.WriteLine(proposalWire);
Console.WriteLine($"Decoded {CommandAiTextCodec.Decode(proposalWire).Commands.Count} proposed command(s).");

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
