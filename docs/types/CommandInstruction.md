<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandInstruction

## 01 — What it is

An immutable representation of one proposed capability invocation. CommandAi/1 supports both the original compact capability-identity-plus-arguments form and an enriched atomic form.

## 02 — Why it exists

A consumer needs a bounded representation of intent without letting the representation itself become an execution capability. Compact instructions preserve the original small contract; enriched instructions carry the additional identity and context needed by consumers that have adopted that form.

## 03 — How it works

Both forms carry a positive opaque `ActionId` (the retained API/wire name for a consuming-application capability identity) and ordered typed arguments with positive, unique parameter IDs. The enriched constructor additionally requires a non-empty `CommandId`, typed opaque `Target` and `Scope`, bounded `IdempotencyKey`, and `OutcomeContract`; it may carry bounded preconditions and an opaque GrammarAi body. `HasAtomicContract` distinguishes the enriched form. Compact fields remain absent rather than receiving inferred defaults.

CommandAi preserves representation and bounds only. The consuming application owns the capability vocabulary and its meaning. GrammarAi owns grammar validation when a consumer chooses that optional composition; the trusted host resolves capability/target/scope meaning, evaluates live preconditions, enforces replay policy, authorizes, and executes.

Source: [CommandInstruction.cs](../../CommandInstruction.cs). Builder: [CommandInstructionBuilder.cs](../../CommandInstructionBuilder.cs). Tests: [CommandAiTextCodecTests.cs](../../tests/CommandAi.Tests/CommandAiTextCodecTests.cs) and [CommandGrammarBodyTests.cs](../../tests/CommandAi.Tests/CommandGrammarBodyTests.cs).

## 04 — See it in a minute

Run [CommandAi.QuickStart](../../examples/CommandAi.QuickStart/Program.cs) to construct compact and enriched instructions in one ordered proposal and round-trip the wire representation.

## 05 — Choose your next step

See [CommandInstruction UML and use cases](../UML/CommandInstructionUML.md), [proposal theory](../THEORY.md), and [domain completeness](../DOMAIN_COMPLETENESS.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
