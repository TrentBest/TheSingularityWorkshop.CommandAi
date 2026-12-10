<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi data flow and trust boundaries

> Provenance: human-authored, source-checked against the public model and codecs; no runtime trace or persistent lineage system is implied.

~~~mermaid
flowchart TD
  subgraph Proposal["Proposal representation path"]
    Source["Host-owned vocabulary and intent"] --> Builder["CommandProposalBuilder"]
    Builder --> Model["Immutable CommandProposal"]
    Model <--> Codec["CommandAiTextCodec · bounded CommandAi/1 text"]
    Codec <--> Untrusted["Untrusted transport / model-facing layer"]
  end
  subgraph Exchange["Address-space exchange path"]
    Descriptors["Application-owned descriptors"] --> Space["CommandAddressSpace"]
    Inputs["Selected readable values"] --> Request["CommandExchange"]
    Space --> Request
    Request <--> JsonCodec["CommandExchangeTextCodec · bounded JSON"]
    JsonCodec <--> External["External model-facing transport"]
    External --> Response["CommandResponse"]
    Response --> Correlation["ValidateFor(originating exchange)"]
    Request --> Correlation
  end
  Correlation --> Host["Host semantic checks · live state · policy · authorization"]
  Host --> Execute["Host-controlled application of accepted work"]
  Codec -. "does not authorize/execute" .-> Host
~~~

## Data ownership and lineage

- Source vocabulary, live state, and application memory remain host-owned.
- CommandAi snapshots only supplied typed values and descriptor contracts; it does not dereference address IDs.
- The proposal codec and exchange codec are separate wire formats within CommandAi/1.
- Decoded values remain untrusted until the host performs semantic and policy checks.
- Actual outcomes and broader causal provenance belong to ProtocolAi/runtime, not the expected-outcome declaration in a proposal.

## Source and evidence

- Proposal model and codec: [CommandProposal.cs](../../CommandProposal.cs), [CommandInstruction.cs](../../CommandInstruction.cs), [CommandAiTextCodec.cs](../../CommandAiTextCodec.cs).
- Address-space model and codec: [CommandExchange.cs](../../CommandExchange.cs), [CommandExchangeTextCodec.cs](../../CommandExchangeTextCodec.cs).
- Trust and ownership: [domain completeness](../DOMAIN_COMPLETENESS.md), [architecture](../ARCHITECTURE.md).

## Limits

The external transport is shown as an integration boundary, not a CommandAi implementation. No database, event store, provider call, memory access, or runtime trace is represented.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
