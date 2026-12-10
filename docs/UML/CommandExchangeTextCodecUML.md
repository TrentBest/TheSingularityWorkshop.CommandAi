<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandExchangeTextCodec — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandExchangeTextCodec.cs`; not a generated parser AST or runtime trace.

```mermaid
flowchart TD
  Host[Consuming host] -->|constructs| Exchange[CommandExchange]
  Exchange -->|encode| Codec[CommandExchangeTextCodec]
  Codec -->|bounded JSON| Wire[Untrusted CommandAi/1 envelope]
  Wire -->|decode| Codec
  Codec -->|reconstructs| Response[CommandResponse]
  Response -->|structural validation only| Host
  Host -.->|meaning, policy, authorization, execution| Runtime[Trusted host runtime]
```

## Source-supported relationships

- Target: [CommandExchangeTextCodec.cs](../../CommandExchangeTextCodec.cs).
- Inputs/outputs: [CommandExchange](../types/CommandExchange.md), [CommandResponse](../types/CommandResponse.md).
- Tests: [CommandExchangeTextCodecTests.cs](../../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs).
- Wire properties: protocol, kind, exchange ID, ordered address descriptors, and inputs or outputs.

## Use cases

- Encode an immutable exchange or response as bounded compact JSON.
- Decode an untrusted envelope, rejecting unknown/duplicate properties, malformed identifiers, unsupported shapes, and resource-limit violations.
- Reconstruct typed immutable data without dereferencing addresses or granting authority.

## Limits

Deterministic property order is not a cryptographic canonicalization/signature contract. Decoding is not authorization or execution. See [type guide](../types/CommandExchangeTextCodec.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
