<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Sequence — decode an untrusted proposal

> Provenance: human-authored, source-checked against `CommandAiTextCodec.Decode` and `CommandProposal`; not a captured runtime trace.

~~~mermaid
sequenceDiagram
  participant Host as Consuming host
  participant Codec as CommandAiTextCodec
  participant Model as Immutable model
  Host->>Codec: Decode(untrusted text)
  Codec->>Codec: Check null/empty and envelope length
  Codec->>Codec: Split lines, validate markers and protocol
  loop Each Command= or AtomicCommand= entry
    Codec->>Codec: Parse bounded compact or enriched entry
    alt Invalid entry / duplicate / unsupported shape
      Codec-->>Host: FormatException
    else Structurally valid entry
      Codec->>Model: Construct immutable CommandInstruction
    end
  end
  Codec->>Model: Construct bounded CommandProposal
  alt Proposal invariants fail
    Codec-->>Host: FormatException
  else Proposal valid
    Codec-->>Host: Immutable CommandProposal
    Note over Host,Model: Host still resolves meaning, checks live state and policy, authorizes, and decides whether to execute.
  end
~~~

## Source and evidence

- [CommandAiTextCodec.cs](../../../../CommandAiTextCodec.cs)
- [CommandProposal.cs](../../../../CommandProposal.cs)
- [CommandInstruction.cs](../../../../CommandInstruction.cs)
- [CommandAiTextCodecTests.cs](../../../../tests/CommandAi.Tests/CommandAiTextCodecTests.cs)
- [CommandGrammarBodyTests.cs](../../../../tests/CommandAi.Tests/CommandGrammarBodyTests.cs)

## Limits

This sequence shows the codec's structural path only. It does not show a provider call, grammar validation, host authorization, dispatch, or command execution.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
