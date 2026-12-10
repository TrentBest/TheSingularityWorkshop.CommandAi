<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAddressAccess

## 01 — What it is

A flags enum describing whether an application-owned address slot is readable, writable, or both.

## 02 — Why it exists

A request may disclose values from readable slots, while a response may propose values only for writable slots. Direction belongs to the contract, not to an implicit convention.

## 03 — How it works

The enum defines `None`, `Read`, `Write`, and `ReadWrite` (`Read | Write`). `CommandAddressDescriptor` rejects `None` and unsupported flag bits. Required-input descriptors must be readable; required-output descriptors must be writable. The flags validate representation only and do not grant host-memory access.

Source: [CommandExchange.cs](../../CommandExchange.cs). Related: [CommandAddressDescriptor](CommandAddressDescriptor.md), [CommandExchange](CommandExchange.md), [CommandResponse](CommandResponse.md).

## 04 — See it in a minute

The [quickstart](../../examples/CommandAi.QuickStart/Program.cs) declares input and output slots and demonstrates the direction checks through exchange/response construction.

## 05 — Choose your next step

See [CommandAddressAccess UML and use cases](../UML/CommandAddressAccessUML.md) and the [address-space family](CommandAddressSpace.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
