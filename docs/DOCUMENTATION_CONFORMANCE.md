<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi documentation conformance

**Scope:** active `development` branch. This is a human-maintained conformance inventory, not a generated completeness report. It records what is present, what is verified, and what remains below the shared [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md).

## 01 — What is being assessed?

The standard applies to CommandAi as a domain-owning library with a public Pages experience, an optional MicroBundle adapter, a typed public API, and meaningful domain theory. It does not transfer CommandAi's implementation authority to FSM_COS or StoryBuilder.

## 02 — Why this inventory exists

A polished README or green build is not proof that the documentation set is complete. The inventory makes omissions deliberate, distinguishes human-authored diagrams from generated evidence, and gives maintainers a bounded route to conformance.

## 03 — Conformance matrix

| Standard area | Applicability | Current state | Evidence / gap |
|---|---|---|---|
| Workshop identity | Applicable | **Implemented** | README and Markdown branding are checked by CI; the animated moniker and canonical footer are present. |
| README reader journey | Applicable | **Implemented** | README has identity, money-shot boundary visual, What/Why/How, runnable quickstart, and documentation route. |
| Six-part domain proof | Applicable | **Implemented** | README and Pages explain identity, problem, capability, boundary, evidence, and invitation. |
| Theory curriculum | Applicable | **Implemented as a modular document path; expansion remains** | A new theory index routes through the canonical proposal theory, problem domain, governed lifecycle, address-space architecture, usage, and verification documents. Keep chapters independently maintainable. |
| Source/API type guides | Applicable | **Implemented as a manual inventory** | The new type index covers the current public proposal, builder, limits, codec, address descriptor, exchange, response, and address-value declarations. Compiler-backed inventory remains a gap. |
| Per-type UML/use cases | Applicable | **Implemented as human-authored companions** | The UML index lists companion pages for the public types. Four individual use cases now record actor/goal/trigger/outcome/failure/evidence. Full recursive target-centered cards, stable type conduits, and source generation remain gaps. |
| Complementary UML views | Applicable | **Manual view inventory implemented** | [VIEW_INVENTORY.md](UML/VIEW_INVENTORY.md) records class, sequence, activity, state/lifecycle, use-case, architecture, deployment, data-flow, MicroBundle, traceability, and decision views with applicability and provenance. Sequence/activity/data-flow and component views are source-checked; state and deployment are N/A with reasons. |
| Diagram provenance | Applicable | **Implemented as authored** | UML pages identify human-authored/source-checked provenance, not compiler-generated ASTs or runtime traces. |
| Source-derived diagram generation | Applicable | **Gap** | No Roslyn AST/semantic-model generator, stable-symbol inventory, deterministic regeneration, or stale-output CI gate is implemented. Do not imply otherwise. |
| Requirement/test traceability | Applicable | **Manual matrix implemented; automation gap** | [TRACEABILITY.md](TRACEABILITY.md) links major contracts to source, tests, examples, and CI. It does not claim exhaustive or generated test coverage. |
| Complexity/performance analysis | Applicable | **Static analysis implemented; benchmarks remain a gap** | [COMPLEXITY.md](COMPLEXITY.md) documents source-derived expected complexity, relevant input bounds, hash assumptions, and benchmark non-claims. No measured latency/allocation/throughput result is asserted. |
| MicroBundle inventory | Applicable | **Implemented for the current local bundle** | The inventory and companion guide record stable ID/version, provider, bundle dependency requests, package references, inputs/outputs, configuration, load/arbitration behavior, failure/security boundaries, source, consumer test, and publication status. Re-audit if another bundle is introduced. |
| Deployment topology | Not applicable | **N/A** | CommandAi is a library and optional adapter; it does not own a deployed service topology. Provider transport and host runtime are neighboring domains. |
| Data model / wire lineage | Applicable | **Implemented in docs** | Proposal and exchange codecs, typed data, bounds, and trust boundaries are described in THEORY, ARCHITECTURE, DOMAIN_COMPLETENESS, and type guides. |
| Pages experience | Applicable | **Implemented; live publication pending** | Exchange Console has skip/replay, reduced motion, keyboard support, static fallback, and pinned Chromium acceptance. Artifact validation is not a deployment. |
| StoryBuilder continuity | Applicable | **Pending external owner decision** | StoryBuilder owns canonical destination ID and placement; CommandAi does not invent either. |
| SURPS participation badge | Not applicable at present | **Not enrolled** | No `.surps/participation.json`, owned SURPS book catalogue, descriptors, or covers were found. Do not add a participation badge or imply SURPS authorship without an actual contribution and manifest. |
| Sith branch-policy badge | Applicable by repository convention | **Added** | The badge reports the exact-two-branch rule from the last successful inventory evaluation. Pushes that change the badge generator/assets and manual workflow dispatch refresh it; dispatch again after owner-managed branch changes. Current inspected inventory has three branches (`development`, `master`, and `docs/commandai-ecosystem-adoption-assessment`), so it correctly shows non-compliance. No branch is deleted by this workflow. |

## 04 — Verification and evidence classes

- **Source-checked:** public contracts and limits are mapped to C# declarations and tests.
- **Human-authored:** UML and architecture diagrams are explanatory models; they are not Roslyn-generated ASTs, complete call graphs, or runtime traces.
- **Tested:** exact-head CI records the .NET build/tests, quickstarts, packed-package consumers, Pages artifact validation, and Playwright browser suite.
- **Not claimed:** benchmark results, complete static relationship coverage, generated UML freshness, public Pages deployment of the current artifact, or downstream consumer release readiness.
The latest exact-head validation is [CI #819](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49193733192) on [`b8504c0e8e927056a5db679a0c5287da4c47361e`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/b8504c0e8e927056a5db679a0c5287da4c47361e). Build/tests, both quickstarts, core and optional MicroBundle packed-package consumer audits, Pages artifact packaging, and pinned Playwright/Chromium browser acceptance all succeeded. `publish_nuget` and `pages-deploy` were skipped. The artifact is validated but not publicly deployed; the historical Three.js FPS prototype is not thereby promoted to a production renderer.

### Current development-head qualification (2026-12-14)

The current `development` head at this checkpoint is `b8504c0e8e927056a5db679a0c5287da4c47361e`. Exact-head CI #819 passed build/tests, both quickstarts, packed-package consumer audits, Pages artifact packaging, and pinned Playwright/Chromium acceptance. `publish_nuget` and `pages-deploy` were skipped; the current artifact has not thereby been publicly deployed.

The latest accepted Intent Exchange browser source remains the historical Three.js prototype at `ceb329a06d9688544396e315c549a37f8e87f7f3` (12 pinned browser tests). It is not an approved production renderer, fallback, default entrypoint, or deployment candidate. The native 3D route remains gated on the Workshop-owned Renderer → Visualize browser scene-content/host contract and an exact-pinned consumer proof (Renderer #29 / Visualize #61). Renderer #29 has identified that the current RenderFrame / RenderDrawCommand handoff lacks explicit Event Horizon identity, named bucket identity, member/work identity or command ranges, source/membership revision and refresh state, and observer/coverage revision. Visualize's bucketed image-assembly direction depends on this classification being observable without Renderer prescribing Visualize's visual realization. Visualize #61 separately records the missing generic browser scene/resource host contract; its existing Starbase WebGPU runner is sample-specific and the Renderer adapter proof is CPU/SVG, not browser WebGPU submission. StoryBuilder #21 owns the canonical CommandAi destination and scene/beat placement; the Exchange Console / Intent Exchange Laboratory naming and placement remain proposed pending its canonical assignment.

The current inspected branch inventory contains exactly three refs: `development`, `master`, and `docs/commandai-ecosystem-adoption-assessment`. The two-branch Sith policy is therefore non-compliant. The assessment branch contains four unique commits relative to the current development line and remains preserved for owner review; do not delete or overwrite it without an explicit owner decision. The workflow reports branch-policy state but does not delete branches.

Older PR/branch assessments in Issue #16 and prior review notes are historical; they are not current merge or deletion instructions. The enriched atomic proposal and address-space exchange implementation are already on `development`; no stale work branch or PR is an authority for those contracts.

## 05 — Next conformance work

1. Keep the public type inventory synchronized with compiler-visible declarations and tests.
2. Expand target-centered UML and use-case coverage for every public declaration, then introduce a Roslyn-backed deterministic generator and freshness gate.
3. Complete the optional MicroBundle adapter inventory and lifecycle/failure mapping.
4. Add a measured benchmark suite only where performance claims are useful; report exact environment and raw results.
5. Complete device/assistive-technology acceptance and StoryBuilder's destination assignment before requesting public deployment.

## Authority and non-goals

CommandAi owns its representation contracts and documentation. FSM_COS owns the shared documentation standard and composition boundary; it does not own CommandAi semantics. StoryBuilder owns shared narrative continuity and destination placement. The consuming host owns operation meaning, live state, policy, authorization, dispatch, and execution. This inventory does not authorize branch deletion, merge, publication, or deployment.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
