<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandValueKind

## 01 — What it is

A discriminator for the two typed value representations currently supported by CommandAi.

## 02 — Why it exists

A consumer must be able to distinguish an opaque integer identity from literal text without guessing from the underlying JSON or string representation.

## 03 — How it works

The public enum defines `IntegerIdentifier` and `LiteralText`. [CommandValue](CommandValue.md) exposes the selected kind alongside its corresponding nullable payload. The codec uses the kind as part of its strict typed representation. Adding another value kind requires an explicit contract, codec, validation, and compatibility decision.

Source: [CommandValue.cs](../../CommandValue.cs). Tests: [CommandAiTextCodecTests.cs](../../tests/CommandAi.Tests/CommandAiTextCodecTests.cs).

## 04 — See it in a minute

The [quickstart](../../examples/CommandAi.QuickStart/Program.cs) constructs both identifier and literal-text values and round-trips them through the proposal codec.

## 05 — Choose your next step

See [CommandValue](CommandValue.md), [UML and use cases](../UML/CommandValueKindUML.md), and [wire architecture](../ARCHITECTURE.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
