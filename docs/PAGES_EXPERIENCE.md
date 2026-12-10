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

- **Latest validated Exchange Console source:** [`e294db8f1cd0400f5f149622ef0e0ae4f1337705`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/e294db8f1cd0400f5f149622ef0e0ae4f1337705) on `development`.
- **Latest fully verified exact-head repository pipeline before the current documentation-standard pass:** [CommandAi CI #48257937952](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/48257937952) passed on [`35caebbf5765e5b88a79335ffdee24cacf86d86b`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/35caebbf5765e5b88a79335ffdee24cacf86d86b). Restore, Release build, tests with coverage, both runnable quickstarts, core NuGet pack and packed-package consumer audit, optional MicroBundle adapter pack and package-only consumer checks, Pages artifact validation, and Chromium browser acceptance all succeeded.
- **Artifacts:** `github-pages` 10,943 bytes; `command-ai-nuget-package` 46,901 bytes; `command-ai-coverage` 13,844 bytes. These are CI artifacts, not a published package or deployed site.
- **Browser acceptance:** pinned Playwright 1.56.1 / Chromium 141 passed all five tests: modal focus containment/restoration and inert background; reduced-motion keyboard progression; station navigation and deterministic local response fixture; JavaScript-disabled fallback; and 390px mobile viewport without horizontal overflow. The suite is in [`tests/pages/exchange-console.spec.js`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/blob/development/tests/pages/exchange-console.spec.js).
- The static Pages artifact guard also checks the five-beat order, skip/replay, focus containment/restoration, inert background regions, session gate, live captions, and reduced-motion behavior.
- The current quickstart exercises compact and enriched atomic proposals in one ordered proposal, preserves the optional GrammarAi body as bounded opaque bytes, and then performs the typed address-space exchange/response round trip with local correlation. It proves representation and correlation—not provider transport, grammar validity, address dereferencing, host-memory access, authorization, dispatch, or execution.
- The `pages-deploy` job now requires both Pages artifact validation and browser acceptance. The `publish_nuget` and `pages-deploy` jobs were skipped on #646; no package was published and no site was deployed. The public Pages route may therefore continue to show its previous deployed artifact.
- **Separate CiAi evidence observer:** [observer run #48235486017](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/48235486017) did not pass. Its log reports `GitHub job completion timestamp predates its start timestamp` while observing the successful source run. This is an observer/evidence-collection failure, not a failure of CommandAi's build/test/package/Pages-artifact jobs. It matches the provider-timestamp defect tracked in [CiAi #126](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/126); do not describe the observer as verified until that fix is consumed and a fresh exact-run observation succeeds.
- A new Pages revision still requires an explicit owner-authorized manual workflow dispatch on `development` with `deploy_pages=true`; leave `publish=false`.
- StoryBuilder owns the shared visitor journey, destination identity, placement, and destination register. CommandAi's current placement request is tracked in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21) and [CommandAi #15](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/issues/15). The canonical CommandAi destination ID and placement remain StoryBuilder decisions; CommandAi will not invent or duplicate that register entry.

## Verification contract

The Pages artifact validation checks the visible Jazz Hands signature and StoryBuilder return link, then checks the five-beat arrival contract, skip/replay controls, keyboard focus containment/restoration and inert background regions, session gate, accessible live captions, and reduced-motion behavior before uploading the artifact. A separate pinned Playwright/Chromium job then exercises those behaviors in a real browser and must pass before the manual Pages deployment job can run. This headless browser suite is not a substitute for a broader real-device, browser, and assistive-technology acceptance pass. Neither job deploys on ordinary pushes or pull requests.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
