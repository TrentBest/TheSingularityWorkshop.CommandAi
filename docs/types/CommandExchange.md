<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandExchange

## 01 — What it is

An immutable request/context message containing a non-empty exchange identity, one [CommandAddressSpace](CommandAddressSpace.md), and supplied input [CommandAddressValue](CommandAddressValue.md) entries.

## 02 — Why it exists

A model-facing application boundary should expose only the values the application elects to disclose. The exchange gives the receiver a typed, bounded snapshot without granting direct memory access.

## 03 — How it works

The constructor rejects an empty GUID, null inputs, more than 1,024 values, null or duplicate values, undeclared addresses, non-readable slots, value-kind mismatches, and missing required inputs. The address space and input list are immutable snapshots. The exchange ID is local request/response correlation, not ProtocolAi's broader event provenance.

Source: [CommandExchange.cs](../../CommandExchange.cs). Tests: [CommandExchangeTextCodecTests.cs](../../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs). Related: [CommandResponse](CommandResponse.md), [CommandExchangeTextCodec](CommandExchangeTextCodec.md).

## 04 — See it in a minute

Run [CommandAi.QuickStart](../../examples/CommandAi.QuickStart/Program.cs). It creates a typed address space, encodes/decodes an exchange, and checks a response against the originating request. This proves representation and local correlation only.

## 05 — Choose your next step

See [exchange UML and use cases](../UML/CommandExchangeUML.md), [architecture](../ARCHITECTURE.md), and [domain completeness](../DOMAIN_COMPLETENESS.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
