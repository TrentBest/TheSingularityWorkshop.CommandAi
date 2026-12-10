<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandOutcomeField — UML neighborhood and use cases

> Provenance: human-authored, source-checked against [CommandOutcomeField.cs](../../CommandOutcomeField.cs).

~~~mermaid
classDiagram
  class CommandOutcomeContract
  class CommandOutcomeField {
    +ulong FieldId
    +CommandValueKind ValueKind
    +bool Required
  }
  class CommandValueKind
  CommandOutcomeContract o-- CommandOutcomeField : declares fields
  CommandOutcomeField --> CommandValueKind : declares expected kind
~~~

## Source-supported relationships

- Target: [CommandOutcomeField.cs](../../CommandOutcomeField.cs).
- Consumer: [CommandOutcomeContract](../types/CommandOutcomeContract.md).
- Dependency: [CommandValueKind](../types/CommandValueKind.md).
- Package: CommandAi.

## Use cases

- Declare one uniquely identified expected outcome field.
- Specify the value kind and whether a conforming actual outcome must include it.

## Limits

Field metadata describes an expected shape, not an observed value or execution success. See [type guide](../types/CommandOutcomeField.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
