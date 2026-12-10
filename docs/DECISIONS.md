<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi decision and constraint register

This register records durable design choices and their current rationale. It is not a formal ADR automation system; each entry links to the owning contract and evidence.

## D-01 — Keep the core representation provider-neutral and dependency-free

**Decision:** CommandAi core owns typed proposal/exchange data and codecs only; provider endpoint communication remains in HeadlessAi and host-owned integration.

**Why:** Consumers need the same representation independent of provider choice. Embedding transport credentials or endpoint clients would couple the data contract to one provider and expand the trust surface.

**Evidence:** [project file](../TheSingularityWorkshop.CommandAi.csproj), [architecture](ARCHITECTURE.md), [CI packed-package audit](../.github/workflows/build.yml).

**Status:** Active constraint.

## D-02 — Preserve compact commands while adding enriched atomic commands within CommandAi/1

**Decision:** Compact `Command=` entries remain supported; enriched `AtomicCommand=` records are additive within the existing CommandAi/1 protocol identity.

**Why:** Existing consumers retain their compact data path while upgraded readers can represent command identity, target/scope, idempotency identity, preconditions, and expected-outcome shape.

**Trade-off:** Older compact-only readers reject enriched entries; consumers must upgrade before emitting them. Protocol identity is not a NuGet package version.

**Evidence:** [proposal codec](../CommandAiTextCodec.cs), [compatibility notes](LEGACY_COMPATIBILITY.md), [tests](../tests/CommandAi.Tests/CommandAiTextCodecTests.cs).

**Status:** Active; compatibility constraint.

## D-03 — Address IDs describe contract slots, never memory pointers

**Decision:** Address descriptors are application-owned identifiers with explicit access direction, value kind, and required-slot flags. Exchange/response values are validated against those descriptors.

**Why:** The application chooses what context is disclosed and what output shape is accepted without granting a model direct memory access.

**Trade-off:** The host must map IDs to trusted state and apply validated values itself. Descriptor order is part of exact response pairing.

**Evidence:** [exchange model](../CommandExchange.cs), [exchange codec](../CommandExchangeTextCodec.cs), [tests](../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs).

**Status:** Active; security boundary.

## D-04 — Keep local exchange correlation separate from broader event provenance

**Decision:** The exchange GUID correlates one request and response. It does not replace ProtocolAi's causal/event identity or actual outcome model.

**Why:** CommandAi's local pairing requirement is narrower than cross-message provenance and should not duplicate neighboring domain ownership.

**Evidence:** [architecture](ARCHITECTURE.md), [domain completeness](DOMAIN_COMPLETENESS.md).

**Status:** Active; ownership boundary.

## D-05 — Keep the MicroBundle adapter optional and separate from core

**Decision:** The core package has no MicroBundleDomain/FSM_COS dependency. A separate optional adapter exposes the proposal codec as a code-defined MicroBundle.

**Why:** Core consumers should not need composition infrastructure to use the data model and codecs.

**Evidence:** [MicroBundle inventory](MICROBUNDLE_INVENTORY.md), [adapter project](../microbundle/TheSingularityWorkshop.CommandAi.MicroBundle.csproj), [package-only consumer](../examples/CommandAi.MicroBundle.QuickStart/Program.cs).

**Status:** Active; package boundary.

## D-06 — Keep host authority outside CommandAi

**Decision:** The consuming host owns live-state checks, domain semantics, policy, authorization, approval, replay/delivery, dispatch, execution, and persistence.

**Why:** A structurally valid proposal or response is still untrusted intent; representation should not become a capability to perform side effects.

**Evidence:** [domain completeness](DOMAIN_COMPLETENESS.md), [architecture](ARCHITECTURE.md), [traceability](TRACEABILITY.md).

**Status:** Active; security boundary.

## D-07 — Keep Pages publication and package publication owner-gated

**Decision:** CI may validate and package artifacts, but NuGet publication and Pages deployment remain separate owner-authorized operations.

**Why:** A successful build/artifact is not publication authorization or a claim that the public route has changed.

**Evidence:** [Pages experience](PAGES_EXPERIENCE.md), [build workflow](../.github/workflows/build.yml).

**Status:** Active; release constraint.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
