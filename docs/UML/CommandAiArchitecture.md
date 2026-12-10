<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi component and package architecture

> Provenance: human-authored, source-checked against current project/package references and ownership documentation; not a runtime deployment diagram.

~~~mermaid
flowchart LR
  subgraph Host["Consuming application / trusted host"]
    Vocabulary["Application-owned action, target, scope, address vocabulary"]
    Policy["Live state · policy · authorization · approval"]
    Dispatch["Dispatch · execution · persistence"]
  end
  subgraph Core["CommandAi core · dependency-free"]
    Proposal["CommandProposal / CommandInstruction"]
    Exchange["CommandExchange / CommandResponse"]
    ProposalCodec["CommandAiTextCodec"]
    ExchangeCodec["CommandExchangeTextCodec"]
  end
  subgraph Adapter["Optional MicroBundle adapter package"]
    Bundle["CommandAiMicroBundle"]
  end
  Grammar["GrammarAi · grammar definitions and structural validation"]
  Protocol["ProtocolAi · shared event/outcome provenance"]
  Headless["HeadlessAi · configured provider transport"]
  Vocabulary --> Proposal
  Vocabulary --> Exchange
  Proposal <--> ProposalCodec
  Exchange <--> ExchangeCodec
  Bundle --> ProposalCodec
  Proposal --> Policy
  Exchange --> Policy
  Grammar -. "opaque grammar identity/body is interpreted externally" .-> Policy
  Protocol -. "broader causal/outcome events" .-> Policy
  Headless -. "external transport may carry envelopes" .-> Host
  Policy --> Dispatch
~~~

## Ownership and dependency direction

- CommandAi core owns only typed proposal/exchange representation, structural validation, bounds, and codecs. It has no runtime reference to GrammarAi, ProtocolAi, HeadlessAi, FSM_COS, or a host application.
- The optional adapter depends on the core package and MicroBundleDomain. It does not introduce FSM_COS or MicroBundleRepository dependencies.
- GrammarAi owns grammar definitions and structural validation; it is not a CommandAi dependency.
- ProtocolAi owns shared event/outcome vocabulary and broader provenance; local exchange GUIDs do not replace it.
- HeadlessAi owns configured provider communication; no endpoint is called by CommandAi.
- The consuming host owns trusted vocabulary resolution, live-state checks, policy, authorization, approval, dispatch, execution, and persistence.

## Source and evidence

- Core project boundary: [TheSingularityWorkshop.CommandAi.csproj](../../TheSingularityWorkshop.CommandAi.csproj).
- Core proposal codec: [CommandAiTextCodec.cs](../../CommandAiTextCodec.cs).
- Address-space codec: [CommandExchangeTextCodec.cs](../../CommandExchangeTextCodec.cs).
- Optional adapter: [adapter project](../../microbundle/TheSingularityWorkshop.CommandAi.MicroBundle.csproj) and [implementation](../../microbundle/CommandAiMicroBundle.cs).
- Ownership rationale: [architecture](../ARCHITECTURE.md) and [decision register](../DECISIONS.md).

## Limits

The dashed relationships are ownership/integration context, not direct project references or implemented calls. This diagram is not a deployment topology.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
