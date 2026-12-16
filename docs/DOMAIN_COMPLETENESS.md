<!-- The Singularity Workshop moniker -->

## Latest documentation validation — 2026-12-16

The current documentation checkpoint before this note, [`2a0bb94`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/2a0bb94fcb1c415cbbd23e07a1c028dd8b482fda), passed exact-head [CI #947](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49692733717). The six sequential documentation refresh commits [#942–#947](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49692733717) each passed build/tests, Pages artifact packaging, and pinned Playwright/Chromium browser acceptance. The six-file refresh reconciled README, reflection, traceability, Pages experience, documentation conformance, and domain completeness. These were documentation-only commits: the implementation source baseline remains [`aee99ea`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/aee99ea480f26b2f7f3f11be3d974abc2c9732fb), and no runtime capability is inferred from the documentation changes. NuGet publication and Pages deployment were skipped; no new public deployment is claimed.

<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi domain completeness and ownership

> Status: compact and enriched atomic proposal forms plus the address-space exchange/response JSON codec are represented under CommandAi/1. The protocol identity remains CommandAi/1; internal evolution does not itself require a protocol or NuGet version increment.

## 0. Evidence checkpoint

The implementation source baseline [`aee99ea`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/aee99ea480f26b2f7f3f11be3d974abc2c9732fb) passed exact-head CI #928. Documentation checkpoint [`34c977b`](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/commit/34c977b8cac55337cb67a9dc3521349e1ed860e2) passed exact-head [CI #941](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/actions/runs/49495033840). The latter was documentation-only; it does not represent a new source-contract or runtime capability. Both runs skipped NuGet publication and Pages deployment.

## 1. Domain definition

CommandAi represents two related but distinct data contracts:

- **Atomic proposals** describe bounded action intent using compact legacy commands or enriched atomic-command declarations.
- **Address-space exchanges** describe named, typed, direction-constrained slots through which an application supplies context and receives proposed values. A local exchange identifier correlates request and response.

The application retains ownership of actual memory, persistence, calculations, operation semantics, and execution. An address is a contract identifier, never a pointer or a direct memory capability. The exchange model adds structured context and response values without replacing the atomic proposal model.

## 2. Atomic proposal contract

| Concern | Current implementation | Owner / boundary |
|---|---|---|
| Protocol identity | CommandProposal.CurrentProtocolVersion is CommandAi/1 | CommandAi |
| Proposal structure | Non-empty ordered collection; compact and enriched entries may coexist | CommandAi |
| Command identity | Non-empty GUID, distinct from the consuming application's capability identity; unique among enriched commands in one proposal | CommandAi carries identity; host owns lifecycle/correlation |
| Proposal identity | No proposal-level identity is carried by the atomic proposal model | Intentionally absent; ProtocolAi/host owns cross-message correlation and provenance. Add only for a concrete consumer requirement |
| Parent, causal, and correlation identity | Not represented on an atomic command | ProtocolAi/host owns causal chains, event correlation, and provenance; do not duplicate these without a concrete contract need |
| Capability identity (`ActionId` API/wire field) | Positive opaque integer identifying a capability in the consuming application's vocabulary; not a game/protocol action ID | CommandAi validates representation; consuming application owns the vocabulary and capability meaning; trusted host validates and applies it |
| Target and scope | Required typed opaque values for enriched commands; absent for compact commands | CommandAi bounds representation; consuming host defines meaning and validates current state |
| Parameter identity/value | Positive parameter ID paired with integer identifier or bounded literal text; duplicate parameter IDs rejected per command | CommandAi |
| Optionality, defaults, and parameter schema semantics | Missing arguments do not receive inferred defaults; CommandAi carries only supplied typed values | GrammarAi and the consuming application's capability definition own required/optional/default/schema semantics; the host resolves the capability definition |
| Schema identity | Not embedded as per-argument metadata; precondition grammar token is preserved as opaque `DefinitionId@SchemaVersion` | Trusted capability-definition mapping pins the exact GrammarAi definition/schema for the capability; GrammarAi validates against it; host performs exact identity/version resolution with no alias/fallback |
| Preconditions | Optional bounded expression paired with a grammar-version identifier | CommandAi carries opaque data; GrammarAi owns grammar/structural validation; host evaluates live state |
| Opaque GrammarAi body | Optional immutable byte payload paired with a positive grammar wire version; canonical Base64 on the text wire | CommandAi validates framing, canonical encoding, and byte bounds only; GrammarAi owns decoding and structural validation |
| Idempotency identity | Required bounded string for enriched commands; unique among enriched commands in a proposal | CommandAi carries identity only; host owns replay/deduplication; no exactly-once guarantee |
| Expected outcome | Required outcome identity and bounded unique field declarations for enriched commands | CommandAi declares shape only; ProtocolAi/runtime carries actual correlated outcomes |
| Actual result and errors | Not represented as command intent | ProtocolAi and runtime/host |
| Ordering | Proposal preserves insertion order | Representation only; no dependency semantics |
| Workflow/transaction/retry/cancellation/compensation | Not represented or executed | Orchestrator / host |
| Resource bounds | Envelope 262,144 characters; commands 256; arguments/command 64; preconditions/command 32; outcome fields 64; literal 16,384 characters; grammar version 128 characters; precondition expression 16,384 characters; idempotency identity 256 characters; opaque GrammarAi body 32 KiB/command and 128 KiB/proposal (decoded bytes); aggregate in-memory literal data 1,048,576 characters; enriched JSON depth 16 | CommandAi representation safeguards |
| Encoding and decoding | Legacy Command line unchanged; enriched AtomicCommand JSON line; mixed proposals supported; strict duplicate/unknown JSON-property rejection | CommandAi codec |
| Validation diagnostics | Invalid model/wire data is rejected through constructor/codec exceptions; no stable machine-readable diagnostic envelope is part of CommandAi/1 | Intentionally excluded; host/application diagnostics and ProtocolAi events own user-facing or correlated error reporting |
| Unknown extensions | Unknown JSON properties are rejected; no generic extension bag or preservation promise | Intentionally excluded to retain a closed, bounded wire contract; add a named bounded extension only for a demonstrated consumer requirement |
| Deterministic encoding and signing | Codec emits a defined representation, but no canonical-signature/hash contract is promised for enriched JSON | Canonical cryptographic bytes/signatures remain unimplemented; round-trip stability is not signing canonicalization |
| Older-reader compatibility | Older compact-only /1 readers reject AtomicCommand entries | Consumer upgrade required before enriched forms are emitted/accepted; not universal forward compatibility |
| Canonical bytes, signatures, hashes | No canonical signing/digest contract | Not implemented |
| Secret classification and redaction | No secret metadata or redaction API | Host/security layer; opaque does not mean secret-safe |
| Authorization and execution | No policy, credential, dispatch, or execution API | FSM_Execution / consuming host |

The `ActionId` name is retained for compatibility, but its domain role is a consuming-application capability identity—not an individual game action, SC2 ability, or executable operation. CommandAi carries that identity without owning the consumer's capability vocabulary or semantics. A capability proposal remains structured intent; a trusted host must resolve it against the active consumer definition and independently validate state, policy, and authorization.

These are representation guarantees. They do not establish that an ID exists in a host vocabulary, that a precondition is true, that an idempotency key has been enforced, or that execution is safe or authorized.

## 3. Address-space exchange guarantees

| Concern | Current implementation |
|---|---|
| Address identity | Positive application-defined integer ID |
| Address metadata | Name, optional description, access direction, declared value kind |
| Direction | Read, write, or read/write; request values require read access and response values require write access |
| Required slots | Required input and required output flags enforced independently |
| Typed values | Existing integer-identifier and literal-text kinds; value kind must match descriptor |
| Grammar binding | Optional positive GrammarAi definition ID + schema version pair; metadata is opaque here |
| Request/response correlation | Non-empty GUID; response validation requires matching GUID and an exact ordered match of address descriptors |
| Descriptor ordering | Preserved in the JSON envelope and significant for response validation; producers must retain the originating descriptor order |
| Duplicate/unknown slots | Rejected |
| Immutability | Descriptor and value objects are immutable; collections are defensive read-only snapshots |
| Resource bounds | At most 1,024 descriptors and values; literals at most 16,384 UTF-16 characters; encoded exchange/response envelope at most 262,144 UTF-16 characters; transient UTF-8 serialization buffer bounded before final character-count validation |
| Wire format | Deterministic compact JSON; strict protocol/kind, field, duplicate-property, type, and structural validation |

The regression suite verifies that `CommandResponse.ValidateFor` rejects both a reordered descriptor snapshot and changed descriptor metadata, not merely a mismatched exchange ID. Equivalent independently constructed snapshots remain valid when every descriptor and its order match exactly. The JSON codec suite also decodes deliberately invalid exchange and response envelopes and verifies rejection of omitted required slots, duplicate and undeclared address IDs, direction violations, value-kind mismatches, and unknown value properties.

## 4. Explicit ownership

- **CommandAi:** immutable atomic proposal data, exchange descriptors and values, direction/type-shape checks, required-slot checks, local exchange correlation, bounded collections, and proposal/exchange codecs.
- **GrammarAi:** grammar definitions and structural validation of grammar-governed content; it does not establish live-state truth.
- **ProtocolAi:** shared vocabulary identity and broader causal/event/outcome provenance.
- **Consuming application:** owns its domain-specific capability definitions and mappings to grammar definitions and protocol categories; CiAi owns only its own automation vocabulary and policy.
- **HeadlessAi:** configured model endpoint communication.
- **AppAi (future):** composition of application programs, chaining, branching, and execution-plan representation.
- **FSM_Execution / consuming host:** resolve identities against trusted capabilities and live state; policy, authorization, approval, replay/delivery, scheduling, dispatch, execution, lifecycle, and persistence. FSM_Execution is the current name for the former FSM_Foundry role.

## 4.1. SingularityBot consumer evidence — source audit, not end-to-end proof

SingularityBot is a real downstream consumer of the CommandAi project. The inspected consumer revision is [`08beff9f88752774239321d5a660f06511678c29`](https://github.com/TrentBest/TheSingularityWorkshop.SingularityBot/commit/08beff9f88752774239321d5a660f06511678c29). Its `SingularityBot.csproj` references the CommandAi source project, and its build workflow checks out CommandAi into `dependencies/CommandAi`. The workflow currently selects the moving `development` ref rather than an exact commit SHA, so this is not an exact-pinned consumer proof.

The consumer owns `SingularityBot.Commands/1` and its current vocabulary (`SetProductionTarget`, `ConstructBuilding`, `AssignScout`, `AssignMilitaryOperation`, and `TransitionStrategy`). These are bot-owned identities carried in CommandAi's opaque `ActionId` field; their names and meanings do not become CommandAi semantics. The consumer's `BotCommandProposalValidator` checks action/parameter membership, required arguments, value kinds, positive counts, and bounded priority values. Its `BotCommandProductionProposalAdapter` currently accepts exactly one `SetProductionTarget` proposal for a supported Marine production profile, requires explicit host authorization, validates the active BotDefinition and match profile, and updates an existing production objective. It does not submit SC2 actions. Its idempotency ledger is local to the adapter instance, and proposal identity is not yet carried through a durable job/outcome lifecycle.

The corresponding consumer test sources exist (`BotCommandVocabularyTests`, `BotCommandProposalValidatorTests`, and `BotCommandProductionProposalAdapterTests`), but the current consumer build failed before the test step. [SingularityBot Build run 49078852552](https://github.com/TrentBest/TheSingularityWorkshop.SingularityBot/actions/runs/49078852552) failed with missing Economy namespace references in `Sc2ProductionBudgetSimulator.cs`. The workflow checks out Economy to `dependencies/Economy`, while the consumer project expects a `src/TheSingularityWorkshop.Economy/TheSingularityWorkshop.Economy.csproj` path; the inspected Economy `development` tree contains `TheSingularityWorkshop.Economy.csproj` at its repository root. [SingularityBot Sith Policy run 49078852458](https://github.com/TrentBest/TheSingularityWorkshop.SingularityBot/actions/runs/49078852458) passed. This dependency-layout mismatch is in the consumer repository, not CommandAi.

This narrow adapter is useful evidence that a consuming application can validate and map bounded proposals while retaining authority. It is not proof that the owner-directed higher-level fluent capability language (for example `Expand`, `Build`, and `Plan`) is integrated, that the optional enriched GrammarAi body is consumed, or that the live frame/SC2 execution lifecycle is complete. Do not promote the current consumer vocabulary into CommandAi's API or treat the source audit as a passing integration test. The next proof requires a healthy consumer build, exact CommandAi/GrammarAi/ProtocolAi source pins, and host-side negative-dispatch/authorization tests.

## 4.2. ProtocolAi command-outcome interoperability — open proof

ProtocolAi `development` head [`7b6e38a`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/7b6e38af6ef4d2ec72a07f98b715980017ca2761) publishes EventEnvelope v1 portable fixture set revision `1.4.0`, including `valid-command-accepted.json`, `valid-command-rejected.json`, `valid-command-completed.json`, and `command-outcome-missing-idempotency.json`. ProtocolAi's typed payload is `ProtocolCommandOutcome`; its typed factory maps Accepted / Rejected / Completed to distinct envelope kinds and requires a non-empty idempotency key at the envelope boundary.

CommandAi has not yet executed a fixture-pinned interoperability suite against that set. Reinspection of the exact current fixture files confirms that Accepted and Completed include `commandId`, while Rejected omits it. All three payloads use string-valued `proposalId` fields, and the command IDs shown are strings, whereas CommandAi's enriched `CommandId` is a GUID and its proposal model has no proposal-level identity. The fixture set therefore still lacks one consistent command-identity contract across all outcomes and a defined mapping from a CommandAi proposal containing multiple atomic commands. This is not a reason to invent a mapping, duplicate ProtocolAi payload types, or add a sibling runtime dependency. The owners must agree whether every outcome identifies the atomic command, how a multi-command proposal is correlated, and whether portable fixtures should use GUID-compatible identities before CommandAi can claim compatibility.

The next proof should consume the immutable fixture revision as test data, assert the accepted/rejected/completed kind-to-payload mapping and required idempotency metadata, and demonstrate a round trip from a CommandAi enriched command identity to a correlated typed outcome. It must remain a representation/conformance test only. Durable idempotency, retry/replay, authenticity, authorization, and execution remain ProtocolAi/host responsibilities.

## 4.3. Interactive factory teaching model

The Command Foundry Pages experience includes a local robot-factory simulation. It exposes a finite action set and lets a visitor author a directed, single-path graph that drives a simulated robot through a product cycle. This is an application-owned teaching adapter, not part of the CommandAi/1 wire contract or core library.

The current atomic proposal model preserves ordered compact/enriched command entries. It does not represent arbitrary graph nodes, graph edges, branching, loops, parallel execution, scheduling, or resource arbitration. The browser's graph interpreter is therefore explicitly illustrative and must not be cited as evidence that CommandAi can execute a graph or that the .NET codec has been invoked. A future application/orchestration layer such as AppAi may own program composition and execution-plan representation; consuming applications and FSM_Execution / their trusted hosts retain capability resolution, policy, authorization, scheduling, dispatch, execution, lifecycle, persistence, and actual outcomes.

The first factory mission is intentionally constrained to one robot, six distinct actions, five directed edges, and one deterministic production order. Its local simulation can demonstrate graph validation and visual state progression, but not physical safety, concurrency, live robot control, or production throughput. Multi-robot factories, branches, loops, shared resources, and parallel stations require explicit semantics and tests before being presented as implemented capabilities.

## 5. Deliberate exclusions

CommandAi does not dereference application addresses, read/write live memory, evaluate business semantics or preconditions, resolve capability names, authorize, execute, persist, transport to endpoints, or orchestrate workflows. It does not guarantee retries, cancellation, idempotent handling, atomicity, or exactly-once delivery.
CommandAi is presentation-neutral: localization, accessibility, age/education-stage adaptation, rendering, narration, speech, and haptics are observer/application concerns. The same semantic command must not prescribe a reading level, user age, feedback modality, or screen.

A grammar-valid payload remains untrusted intent. GrammarAi validation is not host authorization. An expected-outcome contract is a declaration, not an actual result, success signal, CI verdict, or proof of execution.

## 6. Wire contract, compatibility, and scale

The original compact Command= proposal line remains byte-for-byte stable. Enriched commands use an explicit AtomicCommand= JSON entry under the same CommandAi/1 identifier. New readers accept compact, enriched, and mixed proposals. Older compact-only readers reject the enriched entry and must be upgraded before consuming it; retaining the /1 label does not make old readers forward-compatible.

The exchange/response JSON envelope uses fixed canonical field order and exact string names for access and value kinds. Decoding rejects unknown and duplicate properties, malformed or empty exchange IDs, invalid descriptor/value data, and payloads above the 262,144-character envelope bound. The codec enforces a maximum JSON nesting depth of 16 and does not permit comments or trailing commas.

Before accepting high-volume or 10,000-command scenarios, define separate framing/streaming, chunking, ordering, cancellation, idempotency, and partial-failure semantics. Neither codec is a multi-command execution protocol.

## 7. Version policy

CommandAi/1 is the protocol identity used for internal Workshop coordination and may evolve in place by owner direction. The NuGet package version is a separate release label. No package version bump, publication, merge, release, or deployment is implied by these source changes.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>