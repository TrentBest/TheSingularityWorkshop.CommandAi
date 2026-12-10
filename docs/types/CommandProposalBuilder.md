<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandProposalBuilder

## 01 — What it is

A mutable fluent authoring helper that builds an immutable `CommandProposal` from compact and enriched atomic instructions.

## 02 — Why it exists

Consumers need a concise way to compose ordered proposals while keeping application-specific names and semantic meaning outside the generic package.

## 03 — How it works

- `AddCommand(actionId, configure)` appends a compact instruction.
- The enriched overload accepts command GUID, action ID, typed target and scope, idempotency key, expected-outcome contract, and an optional configuration callback.
- The callback receives a scoped [CommandInstructionBuilder](CommandInstructionBuilder.md), which can add typed arguments and, for enriched commands, grammar-versioned preconditions or an opaque GrammarAi body.
- `Build()` snapshots the commands into a non-empty bounded proposal and enforces proposal-wide duplicate identity and aggregate resource limits.

The builder is mutable and not thread-safe. It does not resolve identifiers, validate host-domain meaning, authorize, or execute.

Source: [CommandProposalBuilder.cs](../../CommandProposalBuilder.cs). Tests: [CommandAiTextCodecTests.cs](../../tests/CommandAi.Tests/CommandAiTextCodecTests.cs).

## 04 — See it in a minute

Run [CommandAi.QuickStart](../../examples/CommandAi.QuickStart/Program.cs) for compact and enriched construction in one proposal.

## 05 — Choose your next step

See [builder UML/use cases](../UML/CommandProposalBuilderUML.md), [CommandInstructionBuilder](CommandInstructionBuilder.md), and [builder integration](../BUILDER_INTEGRATION.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
