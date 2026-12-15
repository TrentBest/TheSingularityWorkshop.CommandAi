<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi UML and evidence-view inventory

## 01 — Scope

This inventory applies the view taxonomy in the [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md) to CommandAi's library, codecs, address-space model, and optional MicroBundle adapter. Status is manual and source-checked on `development`; it is not a generated coverage report.

## 02 — Why inventory views?

A class diagram cannot explain a parser's branches, a request/response interaction, a data trust boundary, or an architectural decision. Each view is recorded separately so a missing diagram is visible rather than hidden behind a large generic UML page.

## 03 — Applicable view matrix

| View | Status | Evidence / reason |
|---|---|---|
| Class/type diagrams | **Manual; source-checked** | [Type index](../types/README.md) and [UML index](README.md) list public type guides and companions. |
| Target-centered class neighborhoods | **Partial; manual** | Companions show source-supported relationships. Full recursive cards, stable semantic type conduits, and complete compiler-derived consumer/dependency scans are not implemented. |
| Sequence diagrams | **Manual; source-checked** | [Proposal codec sequence](Sequences/ProposalCodec.md) and [exchange sequence](Sequences/AddressSpaceExchange.md) show important message flows and failure alternatives. |
| Activity/control-flow diagrams | **Manual; source-checked** | [Proposal decode activity](Activities/ProposalDecode.md) and [address validation activity](Activities/AddressValueValidation.md) show loops, gates, and rejection paths. They are explanatory abstractions, not generated control-flow graphs. |
| State/lifecycle diagrams | **Not applicable with reason** | Core CommandAi is immutable/stateless. The optional MicroBundle's `Load` installs no state and `Arbitrate` performs no mutation. No domain state machine is owned here. |
| Use cases | **Manual; source-checked** | [Use-case index](UseCases/README.md) contains individual actor/goal/trigger/outcome/failure/evidence records. |
| Architecture/component diagrams | **Manual; source-checked** | [Component boundary](CommandAiArchitecture.md) maps core, optional adapter, and external owners. |
| Deployment/runtime topology | **Not applicable with reason** | CommandAi is a library and optional adapter, not a deployed service. The consuming host owns process topology, runtime lifecycle, UI, and execution. |
| Data model / flow / lineage | **Manual; source-checked** | [Data flow](CommandAiDataFlow.md) maps proposal and exchange payloads and trust boundaries. There is no persistent data lineage store owned by CommandAi. |
| MicroBundle / manifest views | **Implemented for local bundle; manifest N/A** | [MicroBundle inventory](../MICROBUNDLE_INVENTORY.md) and [bundle UML](CommandAiMicroBundleUML.md) document the one code-defined adapter. It has no local manifest/catalogue and requests no bundle dependencies. |
| Requirement/test traceability | **Manual; source-linked** | [Traceability matrix](../TRACEABILITY.md) links core guarantees to tests, examples, and CI. It is not generated coverage. |
| Decision/constraint records | **Manual register** | [Decision register](../DECISIONS.md) records ownership and compatibility decisions. It is not a formal ADR automation system. |
| Complexity/performance | **Static analysis; benchmark gap** | [Complexity analysis](../COMPLEXITY.md) records expected collection/codec complexity and input bounds. No benchmark result is claimed. |

## 04 — Provenance and verification

Every view in this inventory is human-authored and source-checked unless explicitly stated otherwise. No Roslyn syntax/semantic model, reflection crawler, source-span graph, runtime trace collector, or deterministic repository-wide UML generator is implemented. Tests corroborate behavior; they do not generate the diagrams.

CI verifies the indexes, local links, per-type companion presence, Markdown branding, and required inventory files. The build also compares compiler-emitted public type documentation entries against the type index and requires a UML companion for each. That gate does not establish semantic relationship coverage or diagram freshness.

## 05 — Next step

Use the [UML index](README.md), [type index](../types/README.md), [traceability matrix](../TRACEABILITY.md), and [documentation conformance inventory](../DOCUMENTATION_CONFORMANCE.md). Add a generated view only after its scope, provenance, deterministic regeneration, and stale-output gate exist.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
