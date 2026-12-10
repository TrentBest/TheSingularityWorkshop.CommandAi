<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAddressDescriptor

## 01 — What it is

An immutable declaration of one application-owned address slot in a CommandAi exchange.

## 02 — Why it exists

The descriptor lets an application disclose a narrow, typed contract instead of exposing a memory location. An address ID is a local contract identifier—not a pointer, handle, or capability.

## 03 — How it works

The descriptor carries a positive `AddressId`, name, access direction, value kind, required-input/output flags, optional description, and optional paired GrammarAi definition/schema identifiers. Grammar metadata remains opaque to CommandAi. Read/write permissions constrain the shape of exchange values; they do not grant access to host memory.

Source: [CommandExchange.cs](../../CommandExchange.cs). Related: [CommandAddressSpace](CommandAddressSpace.md), [CommandAddressValue](CommandAddressValue.md), [CommandValue](CommandValue.md).

## 04 — See it in a minute

The [address-space quickstart](../../examples/CommandAi.QuickStart/Program.cs) declares descriptors, supplies readable values, and validates a correlated response. The executable quickstart and exact-head CI are the verification path; this page is a source-level contract guide.

## 05 — Choose your next step

See [address-space UML and use cases](../UML/CommandAddressDescriptorUML.md), [architecture](../ARCHITECTURE.md), and [domain completeness](../DOMAIN_COMPLETENESS.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
