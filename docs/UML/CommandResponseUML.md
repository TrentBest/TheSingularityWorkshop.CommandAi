<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandResponse — UML neighborhood and use cases

> Provenance: human-authored, source-checked; no runtime behavior is implied by the static diagram.

```mermaid
classDiagram
  class CommandExchange
  class CommandResponse {
    +Guid ExchangeId
    +CommandAddressSpace AddressSpace
    +IReadOnlyList~CommandAddressValue~ Outputs
    +ValidateFor(CommandExchange)
  }
  class CommandAddressSpace
  class CommandAddressValue
  class CommandExchangeTextCodec
  CommandResponse --> CommandAddressSpace : descriptor snapshot
  CommandResponse o-- CommandAddressValue : ordered outputs
  CommandResponse ..> CommandExchange : validates correlation/schema
  CommandExchangeTextCodec ..> CommandResponse : encodes/decodes
```

## Source-supported relationships

- Target: `CommandResponse` in [CommandExchange.cs](../../CommandExchange.cs).
- Users: consuming host validates the response against the originating exchange.
- Dependencies: address-space descriptors and typed address values.
- Package: CommandAi.

## Use cases

- Represent proposed output values for writable slots.
- Reject missing required outputs, duplicate/unknown addresses, access violations, and value-kind mismatches.
- Call `ValidateFor` to require the same exchange ID and exact ordered descriptor snapshot.

## Limits

Validation establishes structural pairing only; it does not authorize or apply outputs. See [type guide](../types/CommandResponse.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
