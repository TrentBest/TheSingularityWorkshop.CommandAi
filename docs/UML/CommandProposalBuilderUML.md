<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandProposalBuilder — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandProposalBuilder.cs`; not generated AST or runtime trace.

~~~mermaid
classDiagram
  class ConsumerApplication
  class CommandProposalBuilder {
    +AddCommand(ulong, Action)
    +AddCommand(Guid, ulong, CommandValue, CommandValue, string, CommandOutcomeContract, Action)
    +Build() CommandProposal
  }
  class CommandInstructionBuilder
  class CommandProposal
  ConsumerApplication ..> CommandProposalBuilder : composes intent
  CommandProposalBuilder ..> CommandInstructionBuilder : configures each command
  CommandProposalBuilder --> CommandProposal : immutable snapshot
~~~

## Source-supported relationships

- Target: [CommandProposalBuilder.cs](../../CommandProposalBuilder.cs).
- Builder: [CommandInstructionBuilder](../types/CommandInstructionBuilder.md).
- Output: [CommandProposal](../types/CommandProposal.md).
- Package: CommandAi.

## Use cases

- Add a compact command with action ID and optional builder callback.
- Add an enriched atomic command with explicit command ID, target, scope, idempotency key, and outcome contract.
- Build an immutable proposal snapshot.

## Limits

The builder does not supply application-specific action names or semantic validation. It is mutable and not thread-safe. See [type guide](../types/CommandProposalBuilder.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
