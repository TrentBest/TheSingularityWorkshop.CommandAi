<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi theory — learning path

CommandAi owns the theory of bounded, provider-neutral intent representation and correlated address-space exchanges. It does not own grammar semantics, provider transport, host policy, or execution.

## 01 — What is this domain?

Start with [proposals and atomic commands](../THEORY.md). It introduces the work-ticket analogy, distinguishes representation from authority, defines the public model, and maps concepts to implementation.

## 02 — Why separate intent from authority?

Read [the problem domain](../PROBLEM_DOMAIN.md) and [governed command lifecycle](../GOVERNED_COMMAND_LIFECYCLE.md). These explain why a valid proposal is not identity, policy evaluation, approval, authorization, or an execution outcome.

## 03 — How does an address-space exchange work?

Read [address-space architecture](../ARCHITECTURE.md), then the [CommandExchange](../types/CommandExchange.md), [CommandResponse](../types/CommandResponse.md), and [codec](../types/CommandExchangeTextCodec.md) guides. The quickstart supplies a runnable round trip.

## 04 — How are untrusted inputs bounded?

Read [domain completeness](../DOMAIN_COMPLETENESS.md) for current resource limits and exclusions, then [usage](../USAGE.md) for API-level construction and failure behavior.

## 05 — Practice and verify

Run `dotnet test TheSingularityWorkshop.CommandAi.slnx --configuration Release` and the [quickstart](../../examples/CommandAi.QuickStart/Program.cs). The Pages browser fixture is a separate teaching model; it is not the .NET codec or a live provider.

## Instructor/editor notes

The core theory remains in [THEORY.md](../THEORY.md) as the canonical overview. This index is a modular route through independently maintained domain documents, not a second copy of their content. Add a new chapter only when it contributes distinct reasoning, source mapping, exercises, and evidence.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
