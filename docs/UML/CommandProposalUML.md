<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandProposal — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandProposal.cs` and `CommandInstruction.cs`; not generated AST or runtime trace.

~~~mermaid
classDiagram
  class CommandProposal {
    +string ProtocolVersion
    +IReadOnlyList~CommandInstruction~ Commands
    +CurrentProtocolVersion = CommandAi/1
  }
  class CommandInstruction {
    +Guid? CommandId
    +ulong ActionId
    +CommandValue? Target
    +CommandValue? Scope
    +string? IdempotencyKey
    +CommandOutcomeContract? OutcomeContract
    +bool HasAtomicContract
  }
  class CommandLimits
  CommandProposal o-- CommandInstruction : ordered immutable snapshot
  CommandProposal ..> CommandLimits : bounded by
~~~

## Source-supported relationships

- Target: [CommandProposal.cs](../../CommandProposal.cs).
- Dependencies: [CommandInstruction](../types/CommandInstruction.md), [CommandLimits](../types/CommandLimits.md).
- Consumers: proposal builders and [CommandAiTextCodec](../types/CommandAiTextCodec.md).
- Package: CommandAi; no runtime dependency on GrammarAi, ProtocolAi, provider transport, or host execution.

## Invariants

- Protocol identity is exactly `CommandAi/1`.
- Proposals are non-empty, ordered, and capped at 256 commands.
- Aggregate literal data and decoded GrammarAi body bytes have independent bounds.
- Enriched command IDs and idempotency identities are unique within one proposal.
- Compact and enriched instructions can coexist; no transaction/dependency semantics are implied by order.

## Use cases

- Decode a bounded untrusted proposal for host-owned semantic checks.
- Compose compact and enriched atomic intents while preserving order.
- Reject duplicates and resource-limit violations before the proposal crosses the package boundary.

## Limits

The diagram is a static relationship model. It does not imply execution order or authorization. See [type guide](../types/CommandProposal.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
