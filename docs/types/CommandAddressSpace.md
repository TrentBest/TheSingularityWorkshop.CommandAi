<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAddressSpace

## 01 — What it is

An immutable, non-empty collection of application-owned [CommandAddressDescriptor](CommandAddressDescriptor.md) values, indexed by positive address identity.

## 02 — Why it exists

The exchange needs one explicit schema against which both request inputs and response outputs can be checked. A single descriptor set prevents a response from silently changing the contract it is answering.

## 03 — How it works

Construction snapshots the descriptors, rejects null/duplicate IDs, and enforces a maximum of 1,024 addresses. Lookup is local to the contract. The address space does not resolve real memory or provide a host accessor.

Source: [CommandExchange.cs](../../CommandExchange.cs). Related: [CommandExchange](CommandExchange.md), [CommandResponse](CommandResponse.md).

## 04 — See it in a minute

The [quickstart](../../examples/CommandAi.QuickStart/Program.cs) creates one address space and uses it for both sides of a correlated exchange. The source and test suite establish the actual invariants; the diagram is human-authored.

## 05 — Choose your next step

See [address-space UML and use cases](../UML/CommandAddressSpaceUML.md), [CommandExchangeTextCodec](CommandExchangeTextCodec.md), and [architecture](../ARCHITECTURE.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
