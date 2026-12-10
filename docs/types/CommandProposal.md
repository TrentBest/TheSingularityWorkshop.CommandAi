<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandProposal

## 01 — What it is

An immutable, non-empty, ordered collection of compact or enriched `CommandInstruction` values under the `CommandAi/1` protocol identity.

## 02 — Why it exists

A proposal packages one or more candidate actions into a bounded representation that a consuming host can inspect. It does not imply that the actions form a transaction, workflow, dependency chain, or authorized batch.

## 03 — How it works

Construction snapshots the command sequence, requires at least one command, enforces `CommandLimits.MaxCommands`, and rejects null entries. It also enforces aggregate literal and opaque GrammarAi body-byte limits and rejects duplicate enriched command IDs or idempotency identities within one proposal. Compact and enriched instructions may coexist in order.

Source: [CommandProposal.cs](../../CommandProposal.cs). Related: [CommandInstruction](CommandInstruction.md), [CommandLimits](CommandLimits.md), [CommandAiTextCodec](CommandAiTextCodec.md).

## 04 — See it in a minute

Run [CommandAi.QuickStart](../../examples/CommandAi.QuickStart/Program.cs) to construct, encode, decode, and inspect a mixed compact/enriched proposal.

## 05 — Choose your next step

See [proposal UML and use cases](../UML/CommandProposalUML.md), [theory](../THEORY.md), and [wire usage](../USAGE.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
