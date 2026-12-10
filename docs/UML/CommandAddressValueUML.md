<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAddressValue — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandExchange.cs`.

```mermaid
classDiagram
  class CommandExchange
  class CommandResponse
  class CommandAddressValue {
    +ulong AddressId
    +CommandValue Value
  }
  class CommandValue
  class CommandAddressSpace
  CommandExchange ..> CommandAddressValue : input values
  CommandResponse ..> CommandAddressValue : output values
  CommandAddressValue --> CommandValue : contains
  CommandAddressValue ..> CommandAddressSpace : checked against
```

## Source-supported relationships

- Target: `CommandAddressValue` in [CommandExchange.cs](../../CommandExchange.cs).
- Users: `CommandExchange.Inputs` and `CommandResponse.Outputs`.
- Dependency: [CommandValue](../types/CommandValue.md).
- Package: CommandAi.

## Use cases

- Bind one declared address ID to an integer-identifier or literal-text value.
- Validate the value against the descriptor's access and declared value kind.

## Limits

The value object itself does not resolve the ID or access host memory. See [type guide](../types/CommandAddressValue.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
