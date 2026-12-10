<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# UC-01 — Decode an untrusted proposal

## Actor and goal

**Actor:** consuming host or application.

**Goal:** turn an externally supplied CommandAi/1 envelope into bounded immutable data for host-owned validation.

## Trigger and preconditions

A host receives text from a source it does not fully trust. The host selects the expected CommandAi/1 contract and supplies the text to `CommandAiTextCodec.Decode`.

## Successful outcome

The codec returns a non-empty immutable `CommandProposal` with ordered compact and/or enriched commands. The host can now resolve action/target/scope identities against its own trusted vocabulary.

## Failure and alternatives

- Empty caller input produces an argument error.
- Malformed, unsupported, duplicate, unknown, or over-limit wire content is rejected as a format error.
- A structurally valid proposal may still be semantically invalid, stale, unauthorized, or unsafe; the host rejects it without dispatch.

## Evidence and status

**Implemented / tested.** See [codec source](../../../../CommandAiTextCodec.cs), [proposal source](../../../../CommandProposal.cs), and [codec tests](../../../../tests/CommandAi.Tests/CommandAiTextCodecTests.cs).

## Related views

[Decode sequence](../Sequences/ProposalCodec.md) · [Decode activity](../Activities/ProposalDecode.md) · [Codec type guide](../../types/CommandAiTextCodec.md)


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
