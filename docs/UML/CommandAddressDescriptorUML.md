<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAddressDescriptor — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandExchange.cs`; not generated AST, a runtime trace, or a complete repository call graph.

```mermaid
classDiagram
  class CommandExchange
  class CommandResponse
  class CommandAddressDescriptor {
    +ulong AddressId
    +string Name
    +CommandAddressAccess Access
    +CommandValueKind ValueKind
    +bool RequiredInput
    +bool RequiredOutput
    +string? Description
    +ulong? GrammarDefinitionId
    +uint? GrammarSchemaVersion
  }
  class CommandAddressSpace
  class CommandAddressValue
  CommandExchange --> CommandAddressSpace : uses
  CommandResponse --> CommandAddressSpace : uses
  CommandAddressSpace --> CommandAddressDescriptor : snapshots
  CommandAddressValue --> CommandAddressDescriptor : validated against
```

## Source-supported relationships

- Target: [CommandExchange.cs](../../CommandExchange.cs), declaration `CommandAddressDescriptor`.
- Users: `CommandAddressSpace`, `CommandExchange`, and `CommandResponse` validate descriptor fields.
- Dependencies: `CommandAddressAccess` and `CommandValueKind` are local enums.
- Package boundary: CommandAi; GrammarAi identity fields are opaque values, not a package dependency.

## Use cases

- Declare a readable context slot, writable response slot, or read/write slot.
- Mark an input or output as required and bind its supported value kind.
- Carry optional GrammarAi identity/version metadata without resolving it.

## Limits

A descriptor does not expose a pointer, memory accessor, authorization token, or grammar validator. See [type guide](../types/CommandAddressDescriptor.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
