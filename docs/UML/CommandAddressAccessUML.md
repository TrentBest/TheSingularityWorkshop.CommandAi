<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAddressAccess — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandExchange.cs`; no runtime trace or generated relationship inventory is implied.

~~~mermaid
classDiagram
  class CommandAddressDescriptor
  class CommandExchange
  class CommandResponse
  class CommandAddressAccess {
    <<enumeration>>
    None
    Read
    Write
    ReadWrite
  }
  CommandExchange ..> CommandAddressAccess : requires Read
  CommandResponse ..> CommandAddressAccess : requires Write
  CommandAddressDescriptor --> CommandAddressAccess : declares direction
~~~

## Source-supported relationships

- Target: `CommandAddressAccess` enum in [CommandExchange.cs](../../CommandExchange.cs).
- Users: `CommandAddressDescriptor` validates the declared flags; exchange/response validation checks required direction.
- Package: CommandAi. No host-memory API or runtime permission system is implied.

## Use cases

- Mark a descriptor as readable, writable, or read/write.
- Reject required inputs that are not readable and required outputs that are not writable.
- Reject empty or unknown flag combinations.

## Limits

This is a structural access declaration, not an authorization grant or a memory capability. See [type guide](../types/CommandAddressAccess.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
