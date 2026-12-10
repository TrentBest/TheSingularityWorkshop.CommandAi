<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAiTextCodec — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandAiTextCodec.cs`; not a parser AST or runtime trace.

~~~mermaid
flowchart TD
  Wire[Untrusted CommandAi/1 envelope] --> Codec[CommandAiTextCodec]
  Codec --> Proposal[CommandProposal]
  Proposal --> Compact[Compact Command entries]
  Proposal --> Enriched[Enriched AtomicCommand JSON entries]
  Enriched --> Body[Optional bounded opaque GrammarAi body]
  Codec --> Reject[Malformed, ambiguous, or over-limit input rejected]
  Proposal -.-> Host[Host owns meaning, policy, authorization, execution]
~~~

## Contract

The proposal codec reads and writes compact `Command=` entries and enriched `AtomicCommand=` JSON entries within `CommandAi/1`. Both forms preserve proposal order. The enriched form carries explicit command identity, target/scope, idempotency identity, expected-outcome shape, optional preconditions, and an optional bounded opaque GrammarAi body. Older compact-only readers must be upgraded before enriched entries are emitted to them.

## Use cases

- Decode untrusted proposal text into bounded immutable data.
- Encode compact, enriched, or mixed proposals.
- Reject malformed or over-limit content without making authorization decisions.

## Evidence and limits

Source: [CommandAiTextCodec.cs](../../CommandAiTextCodec.cs). Tests: [CommandAiTextCodecTests.cs](../../tests/CommandAi.Tests/CommandAiTextCodecTests.cs) and [CommandGrammarBodyTests.cs](../../tests/CommandAi.Tests/CommandGrammarBodyTests.cs). Decoding proves structural representability only; it does not resolve domain IDs, validate grammar bodies, authorize, or execute.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
