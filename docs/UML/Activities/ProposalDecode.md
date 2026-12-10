<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Activity — proposal decode and validation

> Provenance: human-authored control-flow summary checked against `CommandAiTextCodec.Decode`; not a generated Roslyn control-flow graph.

~~~mermaid
flowchart TD
  A([Start: untrusted text]) --> B{Empty or whitespace?}
  B -- Yes --> E1[ArgumentException]
  B -- No --> C{Envelope over character limit?}
  C -- Yes --> E2[FormatException]
  C -- No --> D[Split and trim bounded lines]
  D --> F{Line count within guard?}
  F -- No --> E3[FormatException]
  F -- Yes --> G[Validate opening/closing markers and protocol]
  G --> H{Protocol valid and unique?}
  H -- No --> E4[FormatException]
  H -- Yes --> I[Read next entry]
  I --> J{Compact or enriched command?}
  J -- Compact --> K[Parse action and typed argument tokens]
  J -- Enriched --> L[Parse strict bounded JSON record]
  J -- Unknown --> E5[FormatException]
  K --> M[Append immutable instruction]
  L --> M
  M --> N{More command entries?}
  N -- Yes --> I
  N -- No --> O[Construct bounded CommandProposal]
  O --> P{Aggregate limits and unique IDs pass?}
  P -- No --> E6[FormatException]
  P -- Yes --> Q([Return immutable proposal])
~~~

## Source and evidence

- [CommandAiTextCodec.cs](../../../../CommandAiTextCodec.cs)
- [CommandProposal.cs](../../../../CommandProposal.cs)
- [CommandLimits.cs](../../../../CommandLimits.cs)
- [CommandAiTextCodecTests.cs](../../../../tests/CommandAi.Tests/CommandAiTextCodecTests.cs)

## Limits

The diagram omits implementation details of JSON parsing and tokenization. It describes validation order at the domain level, not a guarantee that every low-level exception is emitted in the pictured order.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
