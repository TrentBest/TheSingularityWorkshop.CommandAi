<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi — documentation index

CommandAi/1 is the approved provider-neutral representation for immutable, ordered proposals of atomic actions with typed arguments. The host owns meaning, policy, authorization, and execution.

## Start here

| Goal | Read |
|---|---|
| Understand the problem and boundaries | [README](README.md) · [Problem domain](docs/PROBLEM_DOMAIN.md) · [Domain completeness](docs/DOMAIN_COMPLETENESS.md) |
| Understand command theory and atomicity | [Theory overview](docs/THEORY.md) · [Theory learning path](docs/theory/README.md) |
| Understand policy, authority, approval, disclosure, and execution ownership | [Governed command lifecycle](docs/GOVERNED_COMMAND_LIFECYCLE.md) |
| Use the current API and wire format | [Usage guide](docs/USAGE.md) |
| Understand package responsibilities | [Architecture](docs/ARCHITECTURE.md) · [AI series](docs/AI_SERIES.md) |
| Understand the StarCraft II / SingularityBot integration concept | [SingularityBot integration](docs/SINGULARITYBOT_INTEGRATION.md) · [LLM proposal quickstart](examples/CommandAi.SingularityBot.QuickStart/README.md) |
| Extend the generic builder | [Builder integration](docs/BUILDER_INTEGRATION.md) |
| Review historical compatibility notes | [Legacy reference](docs/LEGACY_COMPATIBILITY.md) |
| Review static complexity and resource bounds | [Complexity analysis](docs/COMPLEXITY.md) |
| Review requirements, tests, and design constraints | [Traceability](docs/TRACEABILITY.md) · [Decision register](docs/DECISIONS.md) |
| Review UML view coverage | [UML view inventory](docs/UML/VIEW_INVENTORY.md) · [UML index](docs/UML/README.md) |
| Review current maturity and evidence | [Status](docs/REFLECTION.md) · [Documentation conformance](docs/DOCUMENTATION_CONFORMANCE.md) |
| Understand the diegetic Pages exhibit and publication boundary | [Exchange Console Pages experience](docs/PAGES_EXPERIENCE.md) |
| Inspect renderer-neutral semantic content for the Intent Exchange | [Content contract guide](docs/INTENT_EXCHANGE_CONTENT.md) · [v1 JSON](docs/site/intent-exchange-content.v1.json) · [v1 schema](docs/site/intent-exchange-content.v1.schema.json) |
| Inspect the optional MicroBundle adapter | [MicroBundle inventory](docs/MICROBUNDLE_INVENTORY.md) · [Adapter guide](docs/microbundles/CommandAiMicroBundle.md) |
| Review the historical ecosystem adoption inventory (2026-11-14 snapshot; not current status) | [Ecosystem adoption assessment](docs/ECOSYSTEM_ADOPTION_ASSESSMENT.md) |
| Inspect source-backed types and diagrams | [Type guide index](docs/types/README.md) · [UML/use-case index](docs/UML/README.md) · [Address-space family](docs/types/CommandExchange.md) |
| Read agent instructions | [AGENTS.md](AGENTS.md) |
| Shared documentation rules | [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md) |

## Package installation

| Consumer need | Install |
|---|---|
| Use CommandAi proposals and the /1 codec without MicroBundle infrastructure | `TheSingularityWorkshop.CommandAi` |
| Compose CommandAi as a code-defined MicroBundle | `TheSingularityWorkshop.CommandAi.MicroBundle` |

The optional adapter depends on the core package and `TheSingularityWorkshop.MicroBundleDomain`; it does not depend on FSM_COS or MicroBundleRepository.

## Current public types

The enriched CommandAi/1 model includes `CommandProposal`, `CommandInstruction`, `CommandArgument`, `CommandValue`, `CommandPrecondition`, `CommandOutcomeContract`, `CommandOutcomeField`, `CommandGrammarBody`, `CommandLimits`, `CommandAiTextCodec`, `CommandExchange`, `CommandResponse`, `CommandExchangeTextCodec`, and the proposal/instruction builders. Compact `Command=` entries remain supported; enriched `AtomicCommand=` entries add command identity, typed target/scope, idempotency, expected outcome, optional preconditions, and an optional opaque GrammarAi body.

All Markdown pages must retain the animated moniker at the top and canonical Workshop PNG footer. CI checks branding and the required documentation entrypoints. CI validates those branding requirements. No NuGet publication is authorized.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
