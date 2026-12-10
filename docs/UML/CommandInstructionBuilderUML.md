<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandInstructionBuilder — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandInstructionBuilder.cs`; mutable builder state is not immutable proposal state.

~~~mermaid
classDiagram
  class CommandProposalBuilder
  class CommandInstructionBuilder {
    +WithIdentifier(ulong, ulong)
    +WithText(ulong, string)
    +WithValue(ulong, CommandValue)
    +WithPrecondition(string, string)
    +WithGrammarBody(CommandGrammarBody)
    +Build() CommandInstruction
  }
  class CommandInstruction
  class CommandArgument
  class CommandPrecondition
  class CommandGrammarBody
  CommandProposalBuilder ..> CommandInstructionBuilder : configures
  CommandInstructionBuilder ..> CommandArgument : accumulates
  CommandInstructionBuilder ..> CommandPrecondition : enriched-only
  CommandInstructionBuilder --> CommandGrammarBody : optional enriched body
  CommandInstructionBuilder --> CommandInstruction : immutable snapshot
~~~

## Source-supported relationships

- Target: [CommandInstructionBuilder.cs](../../CommandInstructionBuilder.cs).
- User: [CommandProposalBuilder](../types/CommandProposalBuilder.md).
- Output: [CommandInstruction](../types/CommandInstruction.md).
- Package: CommandAi.

## Use cases

- Build a compact instruction using action ID and typed arguments.
- Build an enriched instruction using command ID, target, scope, idempotency identity, and expected-outcome contract.
- Add preconditions or an opaque GrammarAi body only to an enriched builder.

## Limits

The builder is mutable and not thread-safe. It does not validate domain semantics or grant authority. See [type guide](../types/CommandInstructionBuilder.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
