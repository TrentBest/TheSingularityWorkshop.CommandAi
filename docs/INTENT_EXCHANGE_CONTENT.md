<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Intent Exchange semantic content contract

## Purpose

`docs/site/intent-exchange-content.v1.json` is CommandAi's renderer-neutral semantic content projection for the Exchange Console / Intent Exchange Laboratory. It gives downstream experience infrastructure stable CommandAi-local station identifiers, technically grounded teaching facts, deterministic examples, source paths, and exact source-revision evidence.

The companion `intent-exchange-content.v1.schema.json` defines the v1 JSON shape.

The schema closes the versioned envelope and its metadata/station/boundary objects against undeclared properties. Each station's `example` payload is intentionally an open object: it carries a deterministic CommandAi teaching fixture whose internal wire/example shape belongs to the represented source contract, not to this presentation envelope. The required rendering-ownership fields are explicit so a consumer cannot silently omit a boundary owner.

This is a **domain-content contract**, not a rendering or runtime contract. It deliberately contains no geometry, scene graph, camera, locomotion, input, collision, backend resources, or provider-specific rendering instructions.

## Five semantic stations

| Station ID | Teaching responsibility | Source-backed content |
|---|---|---|
| `commandai.intent.declare` | Declare | Application-owned address descriptors, access direction, value kinds, required input/output slots, opaque GrammarAi metadata |
| `commandai.intent.represent` | Represent | Ordered compact and enriched CommandAi/1 atomic proposals, typed arguments, target/scope, preconditions, idempotency identity, expected-outcome shape |
| `commandai.intent.correlate` | Correlate | Typed exchange inputs and response outputs, exchange identity, exact ordered descriptor matching |
| `commandai.intent.withhold` | Withhold | Structural validity does not establish domain truth, trust, authorization, or execution |
| `commandai.intent.host-handoff` | Host Handoff | The consuming host owns live-state validation, policy, approval, authorization, dispatch, execution, lifecycle, and persistence |

The quickstart values in the JSON are deterministic teaching fixtures copied from the source-backed quickstart. They are not live provider output, approved domain identifiers, or executed commands.

## Ownership boundaries

- **CommandAi** owns the semantic facts about its proposal and address-space exchange contracts.
- **ProtocolAi** owns shared vocabulary identity and broader event/outcome provenance.
- **GrammarAi** owns grammar definitions and grammar-specific structural validation. CommandAi carries optional grammar metadata opaquely.
- **HeadlessAi** owns configured endpoint communication.
- **Consuming host / FSM_Execution** owns domain meaning, live-state checks, policy, authorization, approval, replay/delivery, scheduling, dispatch, execution, lifecycle, and persistence.
- **Renderer** owns observer-relative representation and renderer-neutral frame decisions.
- **Visualize** owns scene/resource manifestation and backend execution.
- **Experiences / host** owns locomotion, collision, input, accessibility, and lifecycle.
- **StoryBuilder** owns canonical destination identity, authored scene/beat identity, shared continuity, and visitor navigation.

The StoryBuilder `storybuilder.authored-scene-beat.v1` manifest is a separate narrative input, not a renderer scene graph. The station IDs in this content projection are local semantic IDs; they are not StoryBuilder destination, place, scene, revision, or beat IDs.

## Provenance and truth

The manifest identifies the exact CommandAi implementation snapshot from which its facts were derived:

- Manifest source revision: [`078b7370e649007749fd192ff48676057572678f`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/078b7370e649007749fd192ff48676057572678f)
- Exact-head verification for that source snapshot: [CommandAi CI #834](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49213946142)

The manifest's source revision and evidence fields identify the implementation/content snapshot from which its teaching facts were derived; they are intentionally not rewritten to the latest documentation-only commit. CI #834 passed build/tests, both quickstarts, core and optional MicroBundle packed-package consumer audits, Pages artifact packaging, and pinned Playwright/Chromium browser acceptance. NuGet publication and Pages deployment were skipped.

The latest repository and documentation checkpoint is [`d629c8f`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/d629c8f979dc3ee141efc6cd29e4ea3581f3ac41), validated by exact-head [CI #911](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49479123622). This separately verifies the current repository documentation and Pages review artifact; it does not change the manifest's declared implementation/content source snapshot or claim a public deployment.

When the source contract changes, update the content facts and source revision together, then validate the new exact head. A successful content-file build does not establish a native Renderer → Visualize browser path.

## Production integration gate

This projection is ready to be mapped by a consumer adapter, but no production adapter is claimed here. CommandAi must pin the actual Renderer frame/provenance contract and Visualize browser scene/resource host contract before claiming a native first-person experience. Unsupported content or resources must fail closed in the owning provider contract.

The historical local Three.js prototype remains historical interaction evidence only. It is not a production fallback, default entrypoint, or deployment candidate.

StoryBuilder's current `development/site/destinations.json` already contains the canonical CommandAi destination: `commandai-exchange-console` / **CommandAi — The Exchange Console / Command Foundry**, owned by this repository. At register revision `bfd3d80eedcf23b56e47e7ac1e465e650d3bd886`, it remains `readiness: partial` with `canonicalRoute: null`. The destination identity and narrative role therefore exist; the remaining StoryBuilder-owned handoff is the canonical route, place/logical-scene/current-revision identities, authored beat roster and manifest snapshot/retrieval revision, visitor-map placement, and arrival/departure/return route (or explicit defer). CommandAi will consume those assignments and will not mint parallel shared narrative identity.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
