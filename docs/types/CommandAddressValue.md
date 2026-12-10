<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAddressValue

## 01 — What it is

A pair containing one positive address ID and one non-null typed [CommandValue](CommandValue.md).

## 02 — Why it exists

The descriptor defines what a slot permits; the value supplies a candidate datum for that slot. Keeping the two separate allows CommandAi to validate value kind and access direction without interpreting application semantics.

## 03 — How it works

Construction rejects address ID zero and null values. The enclosing [CommandExchange](CommandExchange.md) or [CommandResponse](CommandResponse.md) checks that the ID exists, is unique in the value set, has the required access direction, and carries the declared value kind.

Source: [CommandExchange.cs](../../CommandExchange.cs). Related: [CommandAddressDescriptor](CommandAddressDescriptor.md), [CommandAddressSpace](CommandAddressSpace.md).

## 04 — See it in a minute

The [quickstart](../../examples/CommandAi.QuickStart/Program.cs) supplies address values to the exchange and response constructors. This page is source-checked; the quickstart is executable evidence.

## 05 — Choose your next step

See [address-value UML and use cases](../UML/CommandAddressValueUML.md) and [exchange codec](CommandExchangeTextCodec.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
