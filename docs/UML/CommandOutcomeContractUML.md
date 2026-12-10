<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandOutcomeContract — UML neighborhood and use cases

> Provenance: human-authored, source-checked against the current public records; not a runtime outcome trace.

~~~mermaid
classDiagram
  class CommandInstruction
  class CommandOutcomeContract {
    +ulong OutcomeId
    +IReadOnlyList~CommandOutcomeField~ Fields
  }
  class CommandOutcomeField
  class CommandLimits
  class ProtocolAi
  CommandInstruction --> CommandOutcomeContract : declares expected shape
  CommandOutcomeContract o-- CommandOutcomeField : ordered fields
  CommandOutcomeContract ..> CommandLimits : bounded by
  CommandOutcomeField ..> ProtocolAi : actual outcomes are represented elsewhere
~~~

## Source-supported relationships

- Target: [CommandOutcomeContract.cs](../../CommandOutcomeContract.cs).
- Consumers: [CommandInstruction](../types/CommandInstruction.md) and the proposal codec.
- Dependency: [CommandOutcomeField](../types/CommandOutcomeField.md).
- External boundary: ProtocolAi/runtime owns correlated actual outcomes; CommandAi does not report them.

## Use cases

- Declare an application-owned expected outcome identity and its field shape.
- Require or permit individual fields with typed value kinds.
- Preserve expected shape without claiming success or actual results.

## Limits

The contract is not a result, verdict, or proof that execution occurred. See [type guide](../types/CommandOutcomeContract.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
