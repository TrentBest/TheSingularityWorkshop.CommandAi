<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# UC-02 — Compose an enriched atomic command

## Actor and goal

**Actor:** consuming application or host.

**Goal:** represent one generic atomic intent with explicit identity and context while keeping domain-specific meaning in the host.

## Trigger and preconditions

A host-owned operation has been selected. The host already knows the trusted action, target, scope, and parameter identities it intends to represent, and has chosen the expected-outcome shape and idempotency identity.

## Successful outcome

`CommandProposalBuilder` produces an immutable proposal containing an enriched instruction with command GUID, positive action ID, typed target/scope, bounded idempotency key, outcome contract, ordered arguments, and optional GrammarAi-owned opaque preconditions/body.

## Failure and alternatives

Invalid IDs, missing required enriched fields, duplicate parameter/command/idempotency identities, or exceeded resource limits reject construction. GrammarAi validates the condition/body structure; the host evaluates conditions against current state and decides policy/authorization. CommandAi does not execute.

## Evidence and status

**Implemented / source-checked / tested.** See [builder source](../../../../CommandProposalBuilder.cs), [instruction builder](../../../../CommandInstructionBuilder.cs), [proposal tests](../../../../tests/CommandAi.Tests/CommandAiTextCodecTests.cs), and [opaque-body tests](../../../../tests/CommandAi.Tests/CommandGrammarBodyTests.cs).

## Related views

[Proposal UML](../CommandProposalUML.md) · [Instruction UML](../CommandInstructionUML.md) · [builder integration](../../../BUILDER_INTEGRATION.md)


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
