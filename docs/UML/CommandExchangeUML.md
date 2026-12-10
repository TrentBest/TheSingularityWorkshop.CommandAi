<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandExchange — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandExchange.cs`; not a runtime trace.

```mermaid
classDiagram
  class ApplicationHost
  class CommandExchange {
    +Guid ExchangeId
    +CommandAddressSpace AddressSpace
    +IReadOnlyList~CommandAddressValue~ Inputs
    +int MaxValues = 1024
  }
  class CommandAddressSpace
  class CommandAddressValue
  class CommandResponse
  ApplicationHost ..> CommandExchange : declares/discloses context
  CommandExchange --> CommandAddressSpace : owns schema snapshot
  CommandExchange o-- CommandAddressValue : ordered inputs
  CommandResponse ..> CommandExchange : correlated by ExchangeId
```

## Source-supported relationships

- Target: `CommandExchange` in [CommandExchange.cs](../../CommandExchange.cs).
- Users: consuming application/host constructs the exchange; `CommandExchangeTextCodec` serializes it.
- Dependencies: [CommandAddressSpace](../types/CommandAddressSpace.md) and [CommandAddressValue](../types/CommandAddressValue.md).
- Package boundary: CommandAi has no host-memory, provider, grammar, or execution dependency.

## Use cases

- Disclose a bounded set of required and optional readable values.
- Encode/decode a request without changing its descriptor/value shape.
- Correlate a later response by exchange ID and descriptor snapshot.

## Limits

A valid exchange is not a memory map, provider call, permission grant, or execution context. See [type guide](../types/CommandExchange.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
