<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi MicroBundle inventory

## 01 — What is included?

The repository defines one optional code-defined MicroBundle in a separate companion package: `TheSingularityWorkshop.CommandAi.MicroBundle`. The dependency-free core package does not reference MicroBundleDomain.

## 02 — Why is it separate?

The core proposal model and codecs are useful without a MicroBundle host. The adapter lets a consumer that already composes MicroBundles discover CommandAi as a provider capability without coupling the core library to FSM_COS or MicroBundleRepository.

## 03 — Locally defined bundle

| Field | Current contract |
|---|---|
| Type | `TheSingularityWorkshop.CommandAi.MicroBundle.CommandAiMicroBundle` |
| Stable ID | `0x434F4D4D414E4441` (ASCII bytes spell `COMMANDA`) |
| Capability version | `1.0.0` |
| Provider | `commandai.proposal` |
| Dependencies | None (`Dependencies` returns an empty immutable list) |
| Inputs | `CommandProposal` for Encode; CommandAi/1 text envelope for Decode |
| Outputs | CommandAi/1 text envelope for Encode; immutable `CommandProposal` for Decode |
| Configuration | None; the capability is stateless |
| Load lifecycle | Null-checks the host-supplied load context; installs no host state |
| Arbitration | Null-checks the arbitration context and returns `false`; no composition mutation |
| Failure behavior | Encode/Decode propagate core codec validation failures; no host dispatch or execution path exists |
| Security boundary | Proposal data remains untrusted intent; no identifier resolution, authorization, approval, dispatch, or execution |
| Package dependencies | Core CommandAi and MicroBundleDomain 1.0.1; no FSM_COS or MicroBundleRepository dependency |
| Publication | CI package artifact only; package version `0.1.0-alpha.1` is not verified as published |

## 04 — Evidence

- Implementation: [CommandAiMicroBundle.cs](../microbundle/CommandAiMicroBundle.cs).
- Package definition: [project file](../microbundle/TheSingularityWorkshop.CommandAi.MicroBundle.csproj).
- Package consumer: [MicroBundle quickstart](../examples/CommandAi.MicroBundle.QuickStart/Program.cs).
- Verification: the repository CI packs the adapter against the packed core package, restores a package-only consumer, builds it, and runs the quickstart.
- Diagram: [CommandAiMicroBundle UML/use cases](UML/CommandAiMicroBundleUML.md), human-authored and source-checked.

The package-only consumer proves restore, compilation, descriptor access, and codec round-trip. It does not prove remote catalog discovery, dependency retrieval, host arbitration across multiple bundles, runtime activation, or command execution.

## 05 — Next step

See the [adapter package guide](microbundles/CommandAiMicroBundle.md), [core package boundaries](ARCHITECTURE.md), and [shared FSM_COS documentation standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
