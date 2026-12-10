<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAiMicroBundle

## 01 — What it is

An optional stateless MicroBundle that exposes the CommandAi/1 proposal codec through the `IMicroBundle` contract from MicroBundleDomain.

## 02 — Why it exists

Consumers that use the Workshop's MicroBundle composition model can discover a stable CommandAi provider without forcing MicroBundle infrastructure into the dependency-free core package.

## 03 — How it works

The bundle declares stable ID `0x434F4D4D414E4441`, capability version `1.0.0`, and provider `commandai.proposal`. It has no dependency requests. `Encode` and `Decode` delegate directly to the canonical core codec. `Load` validates that the host supplied a context but installs no state. `Arbitrate` validates its context and returns `false`, because this stateless codec has no cross-bundle composition mutation.

| Concern | Contract |
|---|---|
| Inputs | Immutable `CommandProposal` or untrusted CommandAi/1 text |
| Outputs | Encoded text or reconstructed immutable proposal |
| Configuration | None |
| Dependencies | MicroBundleDomain 1.0.1 and core CommandAi |
| Failure | Core codec argument/format/resource validation errors propagate |
| Authority | No application meaning, policy, approval, dispatch, or execution |

The adapter is a separate package. It does not depend on FSM_COS or MicroBundleRepository, and the core CommandAi package does not depend on the adapter.

## 04 — See it in a minute

The [package-only consumer quickstart](../../examples/CommandAi.MicroBundle.QuickStart/Program.cs) restores the packed adapter, constructs `CommandAiMicroBundle`, reads its provider descriptor, and round-trips a proposal. CI packs the adapter against the packed core package and runs this consumer without a project reference to the adapter source.

This is package-consumer evidence, not proof of remote catalog retrieval or live multi-bundle arbitration.

## 05 — Choose your next step

See [inventory](../MICROBUNDLE_INVENTORY.md), [source](../../microbundle/CommandAiMicroBundle.cs), [project/package contract](../../microbundle/TheSingularityWorkshop.CommandAi.MicroBundle.csproj), and [UML/use cases](../UML/CommandAiMicroBundleUML.md).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
