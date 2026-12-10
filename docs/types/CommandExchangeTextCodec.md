<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandExchangeTextCodec

## 01 — What it is

The bounded JSON encoder/decoder for [CommandExchange](CommandExchange.md) and [CommandResponse](CommandResponse.md) under the `CommandAi/1` protocol identity.

## 02 — Why it exists

The typed object model needs a transportable representation that is deterministic in field order, bounded in size, and strict about malformed or ambiguous input.

## 03 — How it works

The codec emits compact JSON envelopes with protocol, kind, exchange ID, descriptor array, and input/output values. It rejects unknown or duplicate properties, malformed identifiers, unsupported values, invalid descriptor/value combinations, over-limit collections, and oversized envelopes. Decoding reconstructs immutable objects and translates invalid payload shapes into format errors. It never resolves addresses or authorizes values.

Source: [CommandExchangeTextCodec.cs](../../CommandExchangeTextCodec.cs). Tests: [CommandExchangeTextCodecTests.cs](../../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs). The codec's deterministic property order is not a cryptographic canonicalization or signing guarantee.

## 04 — See it in a minute

Run [CommandAi.QuickStart](../../examples/CommandAi.QuickStart/Program.cs) for exchange and response JSON round trips.

## 05 — Choose your next step

See [codec UML and use cases](../UML/CommandExchangeTextCodecUML.md), [wire architecture](../ARCHITECTURE.md), and [resource bounds](../DOMAIN_COMPLETENESS.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
