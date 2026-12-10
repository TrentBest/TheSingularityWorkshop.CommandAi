<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandLimits — UML neighborhood and use cases

> Provenance: human-authored, source-checked against the limit constants and their consumers; not generated complexity or runtime analysis.

~~~mermaid
classDiagram
  class CommandProposal
  class CommandInstruction
  class CommandExchange
  class CommandExchangeTextCodec
  class CommandLimits {
    <<static>>
    +MaxEnvelopeCharacters
    +MaxCommands
    +MaxArgumentsPerCommand
    +MaxPreconditionsPerCommand
    +MaxOutcomeFields
    +MaxTotalLiteralCharacters
    +MaxLiteralCharacters
    +MaxGrammarVersionCharacters
    +MaxPreconditionCharacters
    +MaxGrammarBodyBytesPerCommand
    +MaxGrammarBodyBytesPerProposal
    +MaxIdempotencyKeyCharacters
  }
  CommandProposal ..> CommandLimits : proposal-wide bounds
  CommandInstruction ..> CommandLimits : command/field bounds
  CommandExchange ..> CommandLimits : shared envelope/value bounds
  CommandExchangeTextCodec ..> CommandLimits : encoded envelope bounds
~~~

## Source-supported relationships

- Target: [CommandLimits.cs](../../CommandLimits.cs).
- Consumers: proposal, instruction, and codecs.
- Address-space family also enforces a 1,024 descriptor/value cap in [CommandExchange.cs](../../CommandExchange.cs).

## Use cases

- Reject over-limit input before retaining or serializing it.
- Keep limits centralized and independently testable.
- Explain the difference between model aggregate bounds and encoded envelope bounds.

## Limits

Resource bounds do not establish semantic safety, authorization, or a wall-clock execution bound. See [type guide](../types/CommandLimits.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
