<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ✳️ 00 TheSingularityWorkshop.CommandAi

[![Build](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/workflows/build.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/workflows/build.yml)
[![Pages deployment](https://img.shields.io/badge/Pages-development%20auto-deploy-2ea44f)](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/workflows/build.yml)
[![Sith Policy](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.CommandAi/development/assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/workflows/sith-policy.yml)

**Latest exact-head CI #992:** [7bdb056](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/7bdb056930c02f04185dbe2daf53cb6943ef0d5f) passed .NET build/tests, both quickstarts, core and optional MicroBundle packed-package consumer audits, Pages artifact packaging, and pinned Playwright/Chromium acceptance. The Pages deployment job succeeded on this exact revision ([workflow run #992](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/50666414348)); NuGet publication was skipped. This remains a deployed 2D/CSS-perspective teaching exhibit, not the unfinished native Renderer → Visualize / FSM_UserIO immersive FPS path. See the [Pages experience brief](docs/PAGES_EXPERIENCE.md) for the current production gates.

**[Enter the CommandAi Exchange Console](https://trentbest.github.io/TheSingularityWorkshop.CommandAi/)** · `development` pushes now deploy automatically after exact-source build/test, Pages packaging, and browser acceptance succeed.

**[Enter the Command Foundry](https://trentbest.github.io/TheSingularityWorkshop.CommandAi/factory.html)** · Build a robot's directed action graph and run the local factory simulation (teaching fixture; not physical execution).

> **Presentation status:** CI #992 successfully deployed the exact validated `development` revision `7bdb056`. The public route is the existing 2D / CSS-perspective teaching exhibit. The immersive FPS target remains gated on the native Renderer → Visualize browser host, exact FSM_UserIO integration, StoryBuilder's canonical scene/route assignments, and broader device/accessibility acceptance. The historical Three.js prototype is not a production adapter or fallback.

<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.CommandAi/development/docs/images/command-ai-boundary.svg" alt="CommandAi represents untrusted proposals and correlated application address-space exchanges; the host retains authority and execution." width="100%"></p>
<p align="center"><em>A well-formed response is still only intent.</em></p>

## 01 What is CommandAi?

**CommandAi defines provider-neutral, immutable representations for application/AI exchanges.** Its proposal model carries ordered atomic capability-invocation proposals and typed arguments in both the original compact form and an enriched atomic-command form. The retained `ActionId` field carries a consuming-application capability identity; it does not prescribe that capability's semantics. The enriched form adds explicit command identity, target, scope, preconditions, idempotency identity, and an expected-outcome contract. Its address-space model describes declared input/context slots and writable response slots, with local request/response correlation.

The protocol identity remains `CommandAi/1`. That identity is not the NuGet package version; internal contract evolution does not automatically require a version increment.

## 02 Why does it exist?

Applications need a bounded contract for exposing only the context and response shape they choose. CommandAi describes that boundary without owning application memory, operation meaning, policy, or execution.

## 03 How does it work?

An application declares descriptors with positive IDs, names, read/write access, value kinds, required-slot rules, and optional opaque GrammarAi definition metadata. It creates a `CommandExchange` with values for readable addresses. A model-facing layer can then produce a `CommandResponse` for writable addresses using the same exchange ID.

CommandAi rejects undeclared or duplicate addresses, invalid direction, missing required slots, mismatched value kinds, and response correlation mismatch. GrammarAi remains an independent owner of grammar validation; CommandAi has no GrammarAi dependency.

The line-oriented proposal codec reads and writes both compact `Command=` entries and enriched `AtomicCommand=` entries within `CommandAi/1`. Compact entries retain their original representation; older compact-only readers must be upgraded before consuming enriched entries. The address-space exchange model also has a canonical, deterministic JSON wire codec: `CommandExchangeTextCodec` encodes and decodes both exchanges and responses under `CommandAi/1`, with strict structural validation and bounded envelopes. The codec does not authorize or execute a response.

## 04 See it in a minute

~~~bash
dotnet run --project examples/CommandAi.QuickStart/CommandAi.QuickStart.csproj
~~~

The quickstart demonstrates compact and enriched atomic commands in one ordered proposal, including an opaque GrammarAi body transport round trip, followed by a complete typed address-space exchange/response JSON round trip with local response correlation. The body fixture proves byte preservation only; GrammarAi owns grammar decoding and structural validation. The [SingularityBot LLM proposal quickstart](examples/CommandAi.SingularityBot.QuickStart/README.md) demonstrates how a model emits a bounded bot proposal without acquiring execution authority. This is a standalone sample, not the real SingularityBot runtime integration; the source-audited consumer boundary and its current build/pinning limitations are recorded in [domain completeness](docs/DOMAIN_COMPLETENESS.md).

## 05 Documentation and theory

- [Exchange Console Pages experience](docs/PAGES_EXPERIENCE.md)

- [Documentation index](DOCUMENTATION_INDEX.md)
- [Documentation conformance against FSM_COS standard](docs/DOCUMENTATION_CONFORMANCE.md)
- [Theory learning path](docs/theory/README.md)
- [Problem domain](docs/PROBLEM_DOMAIN.md)
- [Domain completeness and ownership](docs/DOMAIN_COMPLETENESS.md)
- [Static complexity and resource analysis](docs/COMPLEXITY.md)
- [Requirement/test traceability](docs/TRACEABILITY.md)
- [Decision and constraint register](docs/DECISIONS.md)
- [UML view inventory](docs/UML/VIEW_INVENTORY.md)
- [Theory and wire contract](docs/THEORY.md)
- [Architecture](docs/ARCHITECTURE.md)
- [Usage guide](docs/USAGE.md)
- [Builder integration](docs/BUILDER_INTEGRATION.md)
- [Type guide index](docs/types/README.md) — including the address-space descriptor, exchange, response, and codec family
- [UML and use-case index](docs/UML/README.md) — source-checked, human-authored diagrams
- [MicroBundle inventory and adapter guide](docs/MICROBUNDLE_INVENTORY.md)
- [Status and verification](docs/REFLECTION.md)
- [Historical reference](docs/LEGACY_COMPATIBILITY.md)

## Package boundaries

| Package | Responsibility |
|---|---|
| ProtocolAi | Shared vocabulary identity and broader correlated event/outcome provenance |
| GrammarAi | Grammar definitions and structural validation |
| CommandAi | Compact/enriched atomic proposals, address descriptors, typed exchange values, correlation, representation bounds |
| HeadlessAi | Configured endpoint communication |
| CiAi | CI evidence and verdicts; its own automation vocabulary and mappings |
| AppAi (future) | Application-program composition and response planning |
| FSM_Execution / host | Live-state checks, policy, authorization, approval, scheduling, dispatch, execution |

CommandAi has no runtime dependency on sibling packages. It does not dereference addresses, interpret application semantics, authorize, or execute.

## Verification and release status

The repository workflow restores, builds, tests, runs both quickstarts, packs and audits the core and optional MicroBundle package artifacts, validates the Pages artifact, and runs a pinned Playwright/Chromium browser-acceptance suite on `development`. Development pushes deploy Pages automatically after the exact-source build/test, artifact packaging, and browser-acceptance gates pass. The latest confirmed exact-head pipeline and public deployment is [CI #992](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/50666414348) on [`7bdb056`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/7bdb056930c02f04185dbe2daf53cb6943ef0d5f). Build/tests, both quickstarts, packed core and optional MicroBundle consumer audits, Pages packaging, pinned browser acceptance, and Pages deployment succeeded; NuGet was skipped. Production immersive FPS remains gated on the native Renderer → Visualize browser path, exact FSM_UserIO integration, StoryBuilder's canonical scene/route/manifest decisions, and broader accessibility/device acceptance. Package version remains `0.1.0-alpha.2`; NuGet publication remains fail-closed and requires explicit owner authorization.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
