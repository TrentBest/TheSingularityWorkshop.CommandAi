<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ✳️ 00 TheSingularityWorkshop.CommandAi

[![Build](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/workflows/build.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/workflows/build.yml)
[![Pages deployment](https://img.shields.io/badge/Pages-manual%20gate-247a9b)](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/workflows/build.yml)
[![Sith Policy](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.CommandAi/development/assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/workflows/sith-policy.yml)

**[Enter the CommandAi Exchange Console](https://trentbest.github.io/TheSingularityWorkshop.CommandAi/)** · The public route may show the last deployed artifact; each new revision requires a separate owner-authorized manual Pages dispatch.

**[Enter the Command Foundry](https://trentbest.github.io/TheSingularityWorkshop.CommandAi/factory.html)** · Build a robot's directed action graph and run the local factory simulation (teaching fixture; not physical execution).

> **Presentation status:** the public routes remain the previously deployed 2D / CSS-perspective teaching exhibits; exact-head CI validates a Pages artifact but does not deploy it. The immersive 3D FPS candidate remains a historical local Three.js interaction/acceptance fixture only—not an approved production adapter, fallback, default entrypoint, or Renderer/Visualize integration. Latest fully completed pipeline [CI #901](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49468652286) passed on [`ea0e242`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/ea0e242550fa268af18085f652012987413d7de9): build/tests, Pages artifact packaging, and pinned Playwright/Chromium browser acceptance. The subsequent capability-domain documentation commits [`dcea9ee`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/dcea9ee30ccd218b1597d1451846ec85296a7a73) and [`2af0309`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/2af0309a96dbe17712a28a3848ba70ba040743e3) have passing build/test jobs in CI #902/#903; their Pages artifact jobs remain queued. NuGet publication and Pages deployment were skipped. NuGet publication and Pages deployment were skipped. StoryBuilder's neutral [`storybuilder.authored-scene-beat.v1` contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/AUTHORED_SCENE_BEAT_CONTRACT.md) is available, and its destination register already assigns `commandai-exchange-console` / **CommandAi — The Exchange Console / Command Foundry** (register revision [`bfd3d80`](https://github.com/TrentBest/StoryBuilder/commit/bfd3d80eedcf23b56e47e7ac1e465e650d3bd886)). That record remains partial with no canonical route; place/logical-scene/revision identities, authored beat roster and manifest snapshot, visitor-map placement, and arrival/departure/return route remain StoryBuilder-owned decisions or explicit deferrals. The production 3D path also remains gated on the Renderer → Visualize browser-host contract and exact-pinned consumer proof. Renderer #29 has identified missing Event Horizon and named-bucket provenance in the current RenderFrame handoff; Visualize #61 tracks the corresponding provider-owned browser scene/resource host gap. See [Renderer #29](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/issues/29), [Visualize #61](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/61), [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21), and [the Pages experience plan](docs/PAGES_EXPERIENCE.md).
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/blob/development/LICENSE.txt)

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

The repository workflow restores, builds, tests, runs both quickstarts, packs and audits the core and optional MicroBundle package artifacts, validates the Pages artifact, and runs a pinned Playwright/Chromium browser-acceptance suite on `development`. Latest fully completed pipeline [CI #901](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49468652286) passed on [`ea0e242`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/ea0e242550fa268af18085f652012987413d7de9): build/tests, Pages artifact packaging, and pinned Playwright/Chromium browser acceptance. The subsequent capability-domain documentation commits [`dcea9ee`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/dcea9ee30ccd218b1597d1451846ec85296a7a73) and [`2af0309`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/2af0309a96dbe17712a28a3848ba70ba040743e3) have passing build/test jobs in CI #902/#903; their Pages artifact jobs remain queued. NuGet publication and Pages deployment were skipped. NuGet publication and Pages deployment were skipped. This is exact-source artifact and browser-acceptance evidence, not a new public Pages deployment. Production Pages remains gated on the native Renderer → Visualize browser path, remaining StoryBuilder canon/navigation decisions, broader accessibility/device acceptance, and a separate manual owner gate. Package version remains `0.1.0-alpha.2`; NuGet publication remains disabled and requires explicit owner authorization.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
