<!-- The Singularity Workshop moniker -->

## Latest documentation validation — 2026-12-16

The current documentation checkpoint before this note, [`2a0bb94`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/2a0bb94fcb1c415cbbd23e07a1c028dd8b482fda), passed exact-head [CI #947](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49692733717). The six sequential documentation refresh commits [#942–#947](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49692733717) each passed build/tests, Pages artifact packaging, and pinned Playwright/Chromium browser acceptance. The six-file refresh reconciled README, reflection, traceability, Pages experience, documentation conformance, and domain completeness. These were documentation-only commits: the implementation source baseline remains [`aee99ea`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/aee99ea480f26b2f7f3f11be3d974abc2c9732fb), and no runtime capability is inferred from the documentation changes. NuGet publication and Pages deployment were skipped; no new public deployment is claimed.

<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi requirement and test traceability

## 01 — Scope

This is a manually maintained traceability matrix from key public guarantees to implementation, tests, examples, and CI. It is not generated code coverage or a formal proof.

**Evidence checkpoint:** the implementation source baseline [`aee99ea`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/aee99ea480f26b2f7f3f11be3d974abc2c9732fb) passed exact-head CI #928. The documentation-only follow-up [`34c977b`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/34c977b8cac55337cb67a9dc3521349e1ed860e2) passed exact-head [CI #941](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49495033840), including build/tests, Pages artifact packaging, and pinned Playwright/Chromium browser acceptance. These runs validate their respective source revisions; they do not convert this manually maintained matrix into generated or exhaustive semantic coverage.

## 02 — Why keep the links explicit?

A passing test suite proves only the cases it exercises. This matrix lets maintainers see which contract claims have direct regression evidence and where source review or broader consumer proof is still needed.

## 03 — Traceability matrix

| Requirement / invariant | Owning implementation | Verification evidence | Evidence status |
|---|---|---|---|
| Compact CommandAi/1 proposal round-trip and ordered typed arguments | `CommandAiTextCodec`, `CommandProposal` | [CommandAiTextCodecTests](../tests/CommandAi.Tests/CommandAiTextCodecTests.cs), [quickstart](../examples/CommandAi.QuickStart/Program.cs) | Built/tested in CI |
| Enriched atomic-command round-trip and mixed compact/enriched ordering | `CommandInstruction`, `CommandProposal`, `CommandAiTextCodec` | [CommandAiTextCodecTests](../tests/CommandAi.Tests/CommandAiTextCodecTests.cs), [builder integration](BUILDER_INTEGRATION.md) | Built/tested in CI |
| Grammar body bytes are bounded, copied, and preserved without interpretation | `CommandGrammarBody`, proposal codec | [CommandGrammarBodyTests](../tests/CommandAi.Tests/CommandGrammarBodyTests.cs) | Built/tested in CI |
| Proposal-wide command, literal, and body aggregate limits | `CommandProposal`, `CommandLimits` | [CommandAiTextCodecTests](../tests/CommandAi.Tests/CommandAiTextCodecTests.cs), [CommandGrammarBodyTests](../tests/CommandAi.Tests/CommandGrammarBodyTests.cs) | Built/tested in CI |
| Fluent compact/enriched builders preserve immutable snapshots and enforce command, argument, and precondition bounds | `CommandProposalBuilder`, `CommandInstructionBuilder` | [CommandAiAtomicCommandTests](../tests/CommandAi.Tests/CommandAiAtomicCommandTests.cs), [CommandAiTextCodecTests](../tests/CommandAi.Tests/CommandAiTextCodecTests.cs) | Built/tested in CI |
| Exchange descriptors and inputs form an immutable typed snapshot | `CommandAddressDescriptor`, `CommandAddressSpace`, `CommandExchange` | [CommandExchangeTextCodecTests](../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs), [quickstart](../examples/CommandAi.QuickStart/Program.cs) | Built/tested in CI |
| Responses require writable slots, correct kinds, unique values, and required outputs | `CommandResponse`, `CommandExchange.ValidateValues` | [CommandExchangeTextCodecTests](../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs) | Built/tested in CI |
| Response correlation requires matching GUID and exact ordered descriptor snapshot | `CommandResponse.ValidateFor` | [CommandExchangeTextCodecTests](../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs) | Built/tested in CI |
| Exchange/response JSON rejects malformed, duplicate, unknown, and over-limit data | `CommandExchangeTextCodec` | [CommandExchangeTextCodecTests](../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs) | Built/tested in CI |
| Real downstream consumer vocabulary and proposal adapter | SingularityBot `BotCommandVocabulary`, `BotCommandProposalValidator`, and `BotCommandProductionProposalAdapter` | [CommandAi consumer-boundary audit](DOMAIN_COMPLETENESS.md#41-singularitybot-consumer-evidence--source-audit-not-end-to-end-proof), [local SingularityBot-oriented quickstart](../examples/CommandAi.SingularityBot.QuickStart/Program.cs); consumer source at [`08beff9`](https://github.com/TrentBest/TheSingularityWorkshop.SingularityBot/commit/08beff9f88752774239321d5a660f06511678c29); consumer test sources cover vocabulary, validation, authorization, and the narrow Marine objective adapter | Source-audited only. [Build #49078852552](https://github.com/TrentBest/TheSingularityWorkshop.SingularityBot/actions/runs/49078852552) failed before tests because the consumer's Economy project path does not match the checked-out repository layout; Sith Policy passed. Workflow uses CommandAi `development`, not an exact SHA. No GrammarAi-body or full live-execution proof |
| Optional MicroBundle adapter exposes stable provider and delegates codec only | `CommandAiMicroBundle` | [package-only quickstart](../examples/CommandAi.MicroBundle.QuickStart/Program.cs), [adapter source](../microbundle/CommandAiMicroBundle.cs), [build workflow](../.github/workflows/build.yml) | Package restore/build/run verified in CI |
| Exchange Console preserves accessible arrival and static fallback | Pages fixture | [Playwright suite](../tests/pages/exchange-console.spec.js), [Pages experience](PAGES_EXPERIENCE.md) | Historical fixture counts remain recorded above; exact-head CI [#915](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49490071853), [#916](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49490185181), [#917](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49490190293), [#918](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49490195786), and [#920](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49490449909) all passed build/tests, Pages artifact packaging, and pinned Playwright/Chromium browser acceptance on their respective documentation revisions. NuGet publication and Pages deployment were skipped |
| Exchange Console preserves accessible arrival and static fallback | Pages fixture | [Playwright suite](../tests/pages/exchange-console.spec.js), [Pages experience](PAGES_EXPERIENCE.md) | Historical fixture counts remain recorded above; exact-head CI [#922](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492048157), [#923](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492169424), [#924](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492356835), [#925](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492364083), [#926](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492370040), [#927](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492838440), and [#928](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49492845529) passed their exact-head build/test, Pages artifact, and pinned browser gates. NuGet publication and Pages deployment were skipped
| Intent Exchange FPS prototype controls, silent/skippable arrival, pause/replay, reduced motion, and narrow mobile controls | Historical local Three.js prototype; not production Renderer/Visualize integration | [FPS Playwright suite](../tests/pages/intent-exchange.spec.js), [Pages experience](PAGES_EXPERIENCE.md) | Four prototype tests passed as part of CI #798 on historical source `ceb329a`. The maintained Pages browser-acceptance workflow also passed on exact-head CI [#894](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49441857017), but neither result turns this historical local Three.js fixture into a production Renderer → Visualize path |

## 04 — What this matrix does not prove

- It does not prove grammar validity, application-domain semantics, live-state truth, authorization, replay enforcement, or execution.
- It does not prove every public member or branch is covered by tests.
- It does not turn package-only consumer tests into a full MicroBundle host integration test.
- It does not prove the current Pages artifact is deployed or that the deployed public route matches `development`.
- It is manually maintained; CI verifies that every local link in the matrix resolves and each requirement row points to test or example evidence. It does not prove every row's semantic accuracy or that a linked test exercises the full claim.

## 05 — Next step

When adding a public contract, add its source/test mapping here, update the type and UML indexes, add or update a use case where a user goal changes, and keep the conformance inventory honest.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
