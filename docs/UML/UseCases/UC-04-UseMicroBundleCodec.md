<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# UC-04 — Expose the proposal codec as a MicroBundle

## Actor and goal

**Actor:** a host that composes MicroBundles.

**Goal:** discover the CommandAi proposal codec through the optional MicroBundleDomain adapter without adding MicroBundle dependencies to the core package.

## Trigger and preconditions

The consumer installs the optional adapter package and constructs or discovers `CommandAiMicroBundle` through its MicroBundleDomain host. The host supplies lifecycle contexts.

## Successful outcome

The bundle exposes stable identity/version and provider `commandai.proposal`; Encode/Decode delegate to the core codec. Load performs no host-state installation. Arbitrate returns false because this capability has no cross-bundle mutation.

## Failure and alternatives

Null lifecycle contexts are rejected. Codec argument/format/resource failures propagate. No dependency closure, remote retrieval, catalog access, authorization, or execution is performed by this adapter.

## Evidence and status

**Implemented / package-consumer tested.** See [bundle source](../../../../microbundle/CommandAiMicroBundle.cs), [package-only consumer](../../../../examples/CommandAi.MicroBundle.QuickStart/Program.cs), and [bundle inventory](../../../MICROBUNDLE_INVENTORY.md).

## Related views

[MicroBundle UML](../CommandAiMicroBundleUML.md) · [MicroBundle package guide](../../../microbundles/CommandAiMicroBundle.md)


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
