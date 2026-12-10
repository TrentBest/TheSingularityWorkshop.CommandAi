<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandResponse

## 01 — What it is

An immutable correlated response containing the originating exchange GUID, the address-space descriptor snapshot, and proposed output values.

## 02 — Why it exists

The response must be checked against the exact request contract before a host interprets any returned value. Correlation and descriptor equality prevent accidental pairing with a different request schema.

## 03 — How it works

Construction validates that outputs refer only to declared writable addresses, contain no duplicate or null values, match each descriptor's value kind, and satisfy required outputs. `ValidateFor(exchange)` requires the same non-empty exchange GUID and an exact ordered descriptor match. It does not verify application meaning, authorize, write host memory, or execute.

Source: [CommandExchange.cs](../../CommandExchange.cs). Tests: [CommandExchangeTextCodecTests.cs](../../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs). Related: [CommandExchange](CommandExchange.md), [CommandAddressSpace](CommandAddressSpace.md).

## 04 — See it in a minute

Run [CommandAi.QuickStart](../../examples/CommandAi.QuickStart/Program.cs) to round-trip an exchange and response and call `ValidateFor` against the originating exchange.

## 05 — Choose your next step

See [response UML and use cases](../UML/CommandResponseUML.md) and [the trust boundary](../DOMAIN_COMPLETENESS.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
