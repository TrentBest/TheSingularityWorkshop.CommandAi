<!-- The Singularity Workshop moniker -->

## Latest documentation validation — 2026-12-16

The current documentation checkpoint before this note, [`2a0bb94`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/2a0bb94fcb1c415cbbd23e07a1c028dd8b482fda), passed exact-head [CI #947](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49692733717). The six sequential documentation refresh commits [#942–#947](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49692733717) each passed build/tests, Pages artifact packaging, and pinned Playwright/Chromium browser acceptance. The six-file refresh reconciled README, reflection, traceability, Pages experience, documentation conformance, and domain completeness. These were documentation-only commits: the implementation source baseline remains [`aee99ea`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/aee99ea480f26b2f7f3f11be3d974abc2c9732fb), and no runtime capability is inferred from the documentation changes. NuGet publication and Pages deployment were skipped; no new public deployment is claimed.

<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi documentation conformance

**Scope:** active `development` branch. This is a human-maintained conformance inventory, not a generated completeness report. It records what is present, what is verified, and what remains below the shared [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md).

## Current exact-head evidence — 2026-12-16
The latest validated implementation source is [`aee99ea480f26b2f7f3f11be3d974abc2c9732fb`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/aee99ea480f26b2f7f3f11be3d974abc2c9732fb), passed by exact-head [CI #928](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492845529). The documentation-only follow-up [`34c977b8cac55337cb67a9dc3521349e1ed860e2`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/34c977b8cac55337cb67a9dc3521349e1ed860e2) passed exact-head [CI #941](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49495033840), including build/tests, Pages artifact packaging, and pinned Playwright/Chromium browser acceptance. NuGet publication and Pages deployment were skipped. Preceding exact-head documentation checkpoints [#922](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492048157), [#923](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492169424), [#924](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492356835), [#925](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492364083), [#926](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492370040), and [#927](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492838440) also passed their respective exact-head gates.
The workflow checks compiler-emitted public API XML documentation against the public-type index and requires a per-type UML companion. UML/use-case pages remain human-authored; the inventory does not prove semantic relationship coverage or deterministic diagram freshness. The remaining source-derived diagram generator and automated requirement-to-test mapping are explicit gaps.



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
| Source/API type guides | Applicable | **Compiler-indexed; guides remain human-authored** | CI reads the compiler-emitted XML documentation inventory, checks every public type against the type index, rejects stale indexed names, and requires a per-type UML companion. It does not generate guides or prove semantic relationship coverage. |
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
| StoryBuilder continuity | Applicable | **Partial; external canon handoff pending** | StoryBuilder has assigned the existing `commandai-exchange-console` destination identity; canonical route, place/scene/revision/beat records, visitor-map placement, and return route remain StoryBuilder-owned. |
| SURPS participation badge | Not applicable at present | **Not enrolled** | No `.surps/participation.json`, owned SURPS book catalogue, descriptors, or covers were found. Do not add a participation badge or imply SURPS authorship without an actual contribution and manifest. |
| Sith branch-policy badge | Applicable by repository convention | **Added** | The badge reports the exact-two-branch rule from the last successful inventory evaluation. Pushes that change the badge generator/assets and manual workflow dispatch refresh it; dispatch again after owner-managed branch changes. Current inspected inventory has three branches (`development`, `master`, and `docs/commandai-ecosystem-adoption-assessment`), so it correctly shows non-compliance. The remaining non-policy branch `docs/commandai-ecosystem-adoption-assessment` is classified safe for owner deletion after its historical documentation snapshot was preserved on `development`; no branch is deleted by this workflow. |

## 04 — Verification and evidence classes

- **Source-checked:** public contracts and limits are mapped to C# declarations and tests.
- **Human-authored:** UML and architecture diagrams are explanatory models; they are not Roslyn-generated ASTs, complete call graphs, or runtime traces.
- **Tested:** exact-head CI records the .NET build/tests, quickstarts, packed-package consumers, Pages artifact validation, and Playwright browser suite.
- **Not claimed:** benchmark results, complete static relationship coverage, generated UML freshness, public Pages deployment of the current artifact, or downstream consumer release readiness.
The current exact-head documentation and implementation checkpoint is [`d62a9412c5a53f9bc656a9711ee152982c03c661`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/d62a9412c5a53f9bc656a9711ee152982c03c661), validated by [CI #900](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49467862482). Build/tests, Pages artifact packaging, and pinned Playwright/Chromium browser acceptance passed. NuGet publication and live Pages deployment were skipped. This verifies the exact-head review artifact and browser behavior; it does not establish a public deployment or production Renderer/Visualize integration.

### Historical development-head qualification (2026-12-15; superseded by the exact-head evidence above)

The previously inspected development head was [`d629c8f979dc3ee141efc6cd29e4ea3581f3ac41`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/d629c8f979dc3ee141efc6cd29e4ea3581f3ac41), validated by exact-head [CI #911](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49479123622). This paragraph is retained as historical checkpoint evidence, not as the current branch head. The SingularityBot consumer audit remains source-audited only: its previously recorded downstream build failed before tests because of a mismatched Economy project path, and its workflow does not pin CommandAi to an exact SHA. The earlier CI #876 note below is historical evidence for the older `dc47cd8` checkpoint.

### Historical development-head qualification (2026-12-14)

The historical-assessment adoption, documentation-index update, and conformance evidence refresh were committed at [`2f410dd37ad7ac0f0022c868c12f57c0126eb7a2`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/2f410dd37ad7ac0f0022c868c12f57c0126eb7a2) and validated by exact-head [CI #843](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49221659164). Build/tests, quickstarts, packed-package consumer audits, Pages artifact packaging, and pinned browser acceptance passed; NuGet publication and Pages deployment were skipped. The subsequent documentation, compiler-visible public API XML documentation sweep (with CS1591 suppression removed), and coordination refreshes culminated in development head [`dc47cd87`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/dc47cd800baa63d4076267034175709c522df2e1), whose exact-head CI #876 passed all validation jobs; NuGet publication and Pages deployment remained skipped.

The latest accepted Intent Exchange browser source remains the historical Three.js prototype at `ceb329a06d9688544396e315c549a37f8e87f7f3` (12 pinned browser tests). It is not an approved production renderer, fallback, default entrypoint, or deployment candidate. The native 3D route remains gated on the Workshop-owned Renderer → Visualize browser scene-content/host contract and an exact-pinned consumer proof (Renderer #29 / Visualize #61). Renderer #29 has identified that the current RenderFrame / RenderDrawCommand handoff lacks explicit Event Horizon identity, named bucket identity, member/work identity or command ranges, source/membership revision and refresh state, and observer/coverage revision. Visualize's bucketed image-assembly direction depends on this classification being observable without Renderer prescribing Visualize's visual realization. Visualize #61 separately records the missing generic browser scene/resource host contract; its existing Starbase WebGPU runner is sample-specific and the Renderer adapter proof is CPU/SVG, not browser WebGPU submission. StoryBuilder #21 owns the canonical CommandAi destination and scene/beat placement; the Exchange Console / Intent Exchange Laboratory naming and placement remain proposed pending its canonical assignment.

At the start of this audit, the inspected branch inventory contained exactly three refs: `development`, `master`, and `docs/commandai-ecosystem-adoption-assessment`; the two-branch Sith policy was therefore non-compliant. The extra branch was four commits ahead and 381 behind `development`, with a merge base of `669158fc4c3a8472a2e5f8456d6294368a62e2af`. Its only unique file was `docs/ECOSYSTEM_ADOPTION_ASSESSMENT.md`; PR #11 was closed unmerged. That file has been adopted on `development` as a clearly labeled 2026-11-14 historical snapshot in commit `9bd2be627bba98652b81f77a6b62104ff60c4a06`, and it is linked from `DOCUMENTATION_INDEX.md`. A fresh compare after adoption still shows only that one file as unique to the old branch; there are no unique source, tests, assets, or workflow changes. **The branch `docs/commandai-ecosystem-adoption-assessment` is now safe for owner-managed deletion.** It remains present and untouched pending the owner's manual action. The other five branch names listed in Issue #16 are absent from the current branch inventory; no deletion action is inferred from their absence. The workflow reports branch-policy state but does not delete branches.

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
