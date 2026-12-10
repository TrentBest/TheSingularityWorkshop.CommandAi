<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandPrecondition — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandPrecondition.cs`; GrammarAi is an external semantic owner, not a CommandAi dependency.

~~~mermaid
classDiagram
  class CommandInstruction
  class CommandPrecondition {
    +string GrammarVersion
    +string Expression
  }
  class CommandLimits
  class GrammarAi
  CommandInstruction o-- CommandPrecondition : ordered opaque conditions
  CommandPrecondition ..> CommandLimits : bounded by
  CommandPrecondition ..> GrammarAi : interpreted/validated externally
~~~

## Source-supported relationships

- Target: [CommandPrecondition.cs](../../CommandPrecondition.cs).
- Consumer: [CommandInstruction](../types/CommandInstruction.md).
- External owner: GrammarAi resolves the exact definition/schema identity and validates structure; the trusted host evaluates against current state.
- Package: CommandAi core has no GrammarAi runtime reference.

## Use cases

- Carry a bounded grammar-versioned precondition without parsing it in CommandAi.
- Preserve the exact definition identity and schema version for downstream resolution.
- Reject missing or oversized identity/expression data at construction.

## Limits

A well-formed expression is not proof that the condition is true or that the action is authorized. See [type guide](../types/CommandPrecondition.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
