<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi Exchange Console — Pages experience

## Repository role

CommandAi is the Workshop's **typed-intent instrument**. It represents bounded, provider-neutral proposals and correlated application-context exchanges. It does not own the meaning of application identifiers, grammar definitions, provider transport, host policy, authorization, dispatch, or execution.

The Pages destination is the **Exchange Console**: a visitor inspects how an application declares an address space, represents intent, correlates a response, withholds authority, and returns control to the consuming host.

## Shared visitor grammar

The exhibit adopts StoryBuilder's shared five-beat arrival proposal from [StoryBuilder #26](https://github.com/TrentBest/StoryBuilder/issues/26):

1. **Arrival** — enter the Exchange Console as an instrument inside the Workshop, not a separate product microsite.
2. **Purpose** — establish the invariant: a well-formed response is still only intent.
3. **Composition** — distinguish atomic proposals from address-space exchanges, and show neighboring responsibilities without creating package coupling.
4. **Proof** — lead to source, tests, exact-revision CI, package-consumer audits, and Pages artifact evidence. Label the browser fixture as a teaching model.
5. **Handoff** — return authority to the consuming host and provide a clear passage back to the StoryBuilder Archive / Workshop map.

The arrival is silent, user-skippable, replayable, keyboard-progressable, and session-scoped. Keyboard focus is contained within the modal while it is open; the underlying header, visitor path, Console, and footer are inert and hidden from the accessibility tree. Focus returns to the invoking control (or the Console heading on first entry) when the dialog closes. It respects the reduced-motion preference; in that mode it does not auto-advance. Captions are exposed through a polite live region. The exhibit remains usable when JavaScript is unavailable because the arrival layer is hidden by default and the underlying Console remains present.

The Console's five technical stations remain available after arrival: Declare, Represent, Correlate, Withhold, and Decide. The arrival explains why the visitor is here; the stations are the actual repository-owned instrument.

## Domain and authority map

| Owner | Responsibility shown by the exhibit |
|---|---|
| CommandAi | Immutable atomic proposal data; address descriptors and typed values; direction/type/required-slot checks; local request/response correlation; bounded codecs |
| ProtocolAi | Shared vocabulary identity and broader event/outcome provenance |
| GrammarAi | Grammar definitions and grammar-specific structural validation; CommandAi carries optional grammar metadata/body opaquely |
| HeadlessAi | Configured provider endpoint communication; not implemented by this browser exhibit |
| Consuming host / FSM_Execution | Trusted identity resolution, live-state checks, policy, authorization, approval, scheduling, dispatch, execution, and actual outcomes |
| CiAi | Exact-revision build/test evidence and governed Pages artifact deployment |
| StoryBuilder | Shared narrative canon, continuity, destination roster, and cross-repository visitor grammar |

A navigation link is not an integration claim. The local browser response fixture is not live provider output, actual execution of the .NET codec, a production runtime adapter, or host dispatch.

## Command Foundry — graph-programmed robot floor

The immersive companion destination is `factory.html`. It introduces a local robot assembly bay where visitors compose a directed node graph from the selected robot's exposed action set, connect the actions, validate the path, and run the graph. The robot's station movement, product stages, progress meter, and trace are driven by the graph interpreter. The first mission assembles a field beacon through six ordered actions: fetch chassis, drill mounts, weld frame, install core, quality check, and package product.

The scene uses CSS perspective and 3D transforms rather than an external rendering engine. The factory is deliberately a bounded browser simulation: it does not invoke the .NET CommandAi codec, a provider, a physical robot, FSM_Execution, host authorization, or remote dispatch. Its graph interpreter is a teaching adapter, not a new CommandAi/1 feature. CommandAi's current proposal contract preserves ordered atomic intent but does not define arbitrary graph topology, branches, loops, or parallel execution. The broader program-composition and execution-plan direction remains AppAi's future domain; host execution and authority remain with FSM_Execution / the consuming application.

The graph is currently a single-path introductory challenge, not a complete visual programming language. Later levels can introduce multiple robots, dependency edges, branch conditions, resource contention, parallel stations, recovery paths, and multi-product scheduling—but those should be introduced only alongside explicit application/orchestrator contracts and deterministic simulation evidence. Accessibility remains a requirement: the graph is built with semantic buttons and keyboard operation; reduced-motion preferences suppress decorative motion.

## Evidence and publication

- **Latest fully validated source candidate:** [`8c359cb2e253c723970e889a9868ef64c8056494`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/8c359cb2e253c723970e889a9868ef64c8056494) on `development`. The site entrypoints `docs/site/index.html` and `docs/site/factory.html` have not changed since the earlier validated site candidate `763c8c34b3c21bf426dddca61b67e3bee05f32ca`; the later changes refreshed evidence and documentation.
- **Latest exact-head CI:** [run #786](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49080362482) completed successfully on `8c359cb2e253c723970e889a9868ef64c8056494`. The documentation refresh was validated by the sequential exact-head runs [#784](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49080356884), [#785](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49080359723), and [#786](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49080362482). The latest run passed .NET build/tests, Pages artifact packaging, and all eight pinned Playwright 1.56.1 / Chromium browser-acceptance tests. NuGet publication and Pages deployment were skipped. Earlier CI #778 remains evidence for its own source revision.
- **Current workflow follow-up:** [CI #779](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49079425327) passed on the updated development-branch CiAi observer pin. The default-branch `workflow_run` observer still runs the `master` copy, whose stale CiAi pin failed to handle the skipped-job timestamp anomaly on observer [run #528](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49079342000) and [run #529](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49079618195). The development copy now pins the verified CiAi fix `99f6efa091bf6366d6f77ea9b8139d2ff33b3795`; manually dispatch `CiAi Exact Commit Evidence` on branch `development` with `target_run_id=49079425327` to exercise that corrected observer. The ADP observer gate is not yet passed.
- **Exchange Console browser acceptance:** the five existing tests cover arrival focus containment/restoration and inert background, reduced-motion keyboard progression, station navigation and deterministic local response fixture, JavaScript-disabled fallback, and a 390px mobile viewport without horizontal overflow. See [`tests/pages/exchange-console.spec.js`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/blob/development/tests/pages/exchange-console.spec.js).
- **Command Foundry browser acceptance:** three tests cover the complete six-action directed graph and robot/product cycle, rejection of an incomplete graph with keyboard-accessible controls, and a 390px mobile viewport without horizontal overflow. The full-path test verifies each source/destination selection, edge connection, graph run, completed product state, progress, and trace. See [`tests/pages/factory-graph.spec.js`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/blob/development/tests/pages/factory-graph.spec.js).
- **Pages artifact guard:** checks the five-beat arrival contract, skip/replay, focus containment/restoration and inert background regions, session gate, accessible live captions, reduced motion, Command Foundry controls/action palette, simulated robot/product surface, and explicit local-only authority boundary before uploading the artifact.
- **Evidence boundary:** CI proves the source build, tests, package-consumer exercises, static artifact assembly, and browser behavior. The Command Foundry graph interpreter is still a browser teaching fixture; it does not invoke the .NET codec, a provider, a physical robot, FSM_Execution, host authorization, or remote dispatch. The Exchange Console fixture is not live provider output or production host dispatch.
- **Publication:** the uploaded artifact is a review candidate, not a public deployment. The current public Pages route may continue to show a previous artifact. A new revision requires an explicit owner-authorized manual workflow dispatch on `development` with `deploy_pages=true`; keep `publish=false`. NuGet publication remains disabled by the workflow's fail-closed condition.
- **StoryBuilder continuity:** StoryBuilder owns shared narrative canon, destination identity, scene/beat references, placement, and visitor-map sequence. CommandAi's request remains tracked in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21) and [CommandAi #15](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/issues/15). The canonical CommandAi destination identity and placement remain unconfirmed; CommandAi will consume the assigned record and will not invent a competing ID or route.

## Verification contract

The Pages artifact validation checks the visible Jazz Hands signature and StoryBuilder return link, then checks the five-beat arrival contract, skip/replay controls, keyboard focus containment/restoration and inert background regions, session gate, accessible live captions, and reduced-motion behavior before uploading the artifact. A separate pinned Playwright/Chromium job then exercises those behaviors in a real browser and must pass before the manual Pages deployment job can run. This headless browser suite is not a substitute for a broader real-device, browser, and assistive-technology acceptance pass. Neither job deploys on ordinary pushes or pull requests.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
