<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Activity — address value validation

> Provenance: human-authored control-flow summary checked against `CommandExchange.ValidateValues`; not a generated control-flow graph.

~~~mermaid
flowchart TD
  A([Start with address space and values]) --> B{Value count ≤ 1,024?}
  B -- No --> X1[Reject]
  B -- Yes --> C[Create seen-address set]
  C --> D[Read next value]
  D --> E{Null or duplicate?}
  E -- Yes --> X2[Reject]
  E -- No --> F[Look up descriptor]
  F --> G{Declared address exists?}
  G -- No --> X3[Reject]
  G -- Yes --> H{Required access direction present?}
  H -- No --> X4[Reject]
  H -- Yes --> I{Value kind matches descriptor?}
  I -- No --> X5[Reject]
  I -- Yes --> J{More values?}
  J -- Yes --> D
  J -- No --> K[Scan descriptors for required slots]
  K --> L{All required inputs/outputs supplied?}
  L -- No --> X6[Reject]
  L -- Yes --> M([Accept immutable value snapshot])
~~~

## Source and evidence

- [CommandExchange.cs](../../../../CommandExchange.cs)
- [CommandExchangeTextCodecTests.cs](../../../../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs)

## Limits

The flow validates representation against a declared schema. It does not read or write host memory, resolve address semantics, authorize the caller, or apply response values.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
