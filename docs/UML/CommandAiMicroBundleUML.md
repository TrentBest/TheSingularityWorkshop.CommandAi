<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAiMicroBundle — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `microbundle/CommandAiMicroBundle.cs`; not a generated AST or a trace of a host runtime.

~~~mermaid
classDiagram
  class MicroBundleHost
  class CommandAiMicroBundle {
    +StableId = 0x434F4D4D414E4441
    +CapabilityVersion = 1.0.0
    +ProposalProviderId = commandai.proposal
    +Dependencies
    +Encode(CommandProposal)
    +Decode(string)
    +Load(IMicroBundleLoadContext)
    +Arbitrate(IMicroBundleArbitrationContext, int)
  }
  class CommandProposal
  class CommandAiTextCodec
  class MicroBundleDomain
  MicroBundleHost ..> CommandAiMicroBundle : discovers/composes
  CommandAiMicroBundle ..> MicroBundleDomain : implements IMicroBundle
  CommandAiMicroBundle ..> CommandProposal : consumes/produces
  CommandAiMicroBundle ..> CommandAiTextCodec : delegates encode/decode
~~~

## Source-supported relationships

- Target: [CommandAiMicroBundle.cs](../../microbundle/CommandAiMicroBundle.cs).
- Contract: MicroBundleDomain 1.0.1 `IMicroBundle`.
- Core dependency: [CommandAiTextCodec](../types/CommandAiTextCodec.md).
- Package boundary: adapter depends on the core package and MicroBundleDomain; core has no dependency on FSM_COS or the adapter.

## Use cases

- Discover the `commandai.proposal` provider from the stable descriptor.
- Encode/decode a CommandAi/1 proposal through the bundle.
- Participate in the load lifecycle without installing state.
- Participate in arbitration without mutating composition.

## Limits

The adapter does not resolve external dependencies, retrieve remote content, authorize proposals, or execute commands. See [bundle guide](../microbundles/CommandAiMicroBundle.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
