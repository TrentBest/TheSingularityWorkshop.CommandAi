<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandInstruction — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandInstruction.cs`; not generated AST or runtime trace.

~~~mermaid
classDiagram
  class CommandProposal
  class CommandInstruction {
    +Guid? CommandId
    +ulong ActionId
    +CommandValue? Target
    +CommandValue? Scope
    +string? IdempotencyKey
    +IReadOnlyList~CommandArgument~ Arguments
    +IReadOnlyList~CommandPrecondition~ Preconditions
    +CommandGrammarBody? GrammarBody
    +CommandOutcomeContract? OutcomeContract
    +bool HasAtomicContract
  }
  class CommandArgument
  class CommandValue
  class CommandPrecondition
  class CommandGrammarBody
  class CommandOutcomeContract
  CommandProposal o-- CommandInstruction : ordered commands
  CommandInstruction o-- CommandArgument : ordered arguments
  CommandArgument --> CommandValue : typed value
  CommandInstruction o-- CommandPrecondition : optional opaque conditions
  CommandInstruction --> CommandGrammarBody : optional opaque bytes
  CommandInstruction --> CommandOutcomeContract : expected shape
~~~

## Source-supported relationships

- Target: [CommandInstruction.cs](../../CommandInstruction.cs).
- Consumers: `CommandProposal`, `CommandProposalBuilder`, and `CommandAiTextCodec`.
- Dependencies: typed argument/value records, optional preconditions/body, and expected-outcome contract.
- Package boundary: CommandAi owns representation; GrammarAi owns grammar validation; the host owns semantic resolution and execution authority.

## Use cases

- Construct a compact action with ordered typed arguments.
- Construct an enriched atomic command with explicit identity, target, scope, idempotency identity, expected-outcome shape, and optional grammar-owned conditions/body.
- Inspect whether a decoded instruction carries the complete enriched contract.

## Limits

A command is proposed intent, not permission or an execution record. A caller-supplied idempotency key is not replay enforcement. See [type guide](../types/CommandInstruction.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
