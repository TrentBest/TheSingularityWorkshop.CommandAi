<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandInstructionBuilder

## 01 — What it is

A mutable, fluent authoring helper that builds an immutable compact or enriched `CommandInstruction`.

## 02 — Why it exists

Callers can assemble ordered typed arguments and, when needed, the complete enriched atomic-command contract without constructing a second semantic model.

## 03 — How it works

The compact constructor takes a positive action ID. The enriched constructor requires command GUID, action ID, target, scope, idempotency key, and outcome contract. Both forms support `WithIdentifier`, `WithText`, and `WithValue`. Enriched builders additionally support `WithPrecondition` and `WithGrammarBody`; those methods reject compact builders. `Build()` snapshots the accumulated values into an immutable instruction.

The builder is mutable and not thread-safe. It performs structural validation only; it does not resolve application vocabulary, evaluate preconditions, authorize, or execute.

Source: [CommandInstructionBuilder.cs](../../CommandInstructionBuilder.cs). Tests: [CommandAiTextCodecTests.cs](../../tests/CommandAi.Tests/CommandAiTextCodecTests.cs).

## 04 — See it in a minute

The [quickstart](../../examples/CommandAi.QuickStart/Program.cs) demonstrates compact and enriched builder paths.

## 05 — Choose your next step

See [CommandInstruction](CommandInstruction.md), [builder integration](../BUILDER_INTEGRATION.md), and [CommandInstruction UML](../UML/CommandInstructionUML.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
