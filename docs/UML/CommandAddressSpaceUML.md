<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAddressSpace — UML neighborhood and use cases

> Provenance: human-authored, source-checked; static structure is not execution order.

```mermaid
classDiagram
  class CommandExchange
  class CommandResponse
  class CommandAddressSpace {
    +IReadOnlyList~CommandAddressDescriptor~ Addresses
    +int MaxAddresses = 1024
  }
  class CommandAddressDescriptor
  class CommandAddressValue
  CommandExchange --> CommandAddressSpace : request schema
  CommandResponse --> CommandAddressSpace : response schema
  CommandAddressSpace "1" o-- "1..1024" CommandAddressDescriptor : immutable snapshot
  CommandExchange ..> CommandAddressValue : inputs
  CommandResponse ..> CommandAddressValue : outputs
```

## Source-supported relationships

- Target: `CommandAddressSpace` in [CommandExchange.cs](../../CommandExchange.cs).
- Users: `CommandExchange` and `CommandResponse`.
- Dependency: ordered descriptor snapshot with local lookup by positive address ID.
- Package: CommandAi only.

## Use cases

- Build one schema for a request and its response.
- Reject empty spaces, null descriptors, duplicate IDs, and more than 1,024 descriptors.
- Preserve descriptor order for exact response validation.

## Limits

The address space indexes contract identifiers; it does not map or dereference process memory. See [type guide](../types/CommandAddressSpace.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
