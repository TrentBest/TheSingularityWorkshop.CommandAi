<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Sequence — correlated address-space exchange

> Provenance: human-authored, source-checked. The external model/transport participant is a consumer context, not a CommandAi provider integration.

~~~mermaid
sequenceDiagram
  participant App as Application / host
  participant Model as Model-facing layer (external)
  participant Codec as CommandExchangeTextCodec
  participant Contract as CommandExchange / CommandResponse
  App->>Contract: Declare descriptors and input values
  Contract->>Contract: Validate readable slots and required inputs
  App->>Codec: Encode(exchange)
  Codec-->>App: Bounded CommandAi/1 JSON
  App->>Model: Supply serialized context (outside CommandAi)
  Model-->>App: Proposed response envelope (outside CommandAi)
  App->>Codec: DecodeResponse(text)
  Codec->>Contract: Construct response and validate writable outputs
  Codec-->>App: Immutable CommandResponse
  App->>Contract: response.ValidateFor(exchange)
  alt Exchange ID or descriptor order differs
    Contract-->>App: ArgumentException
  else Correlated response
    Contract-->>App: Structural pairing accepted
    Note over App: Host validates meaning, current state, policy, and authorization before applying any output.
  end
~~~

## Source and evidence

- [CommandExchange.cs](../../../../CommandExchange.cs)
- [CommandExchangeTextCodec.cs](../../../../CommandExchangeTextCodec.cs)
- [CommandExchangeTextCodecTests.cs](../../../../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs)
- [Architecture](../../../ARCHITECTURE.md)

## Limits

CommandAi does not perform the external model/transport steps shown as host-owned handoff. Correlation proves request pairing, not semantic correctness or permission to write application state.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
