<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi public type guides

These pages are human-authored contract guides checked against the current `development` source. They are not generated from Roslyn or reflection. Each page identifies the owning source and the relevant tests where known.

## Proposal and atomic-command family

- [CommandProposal](CommandProposal.md)
- [CommandInstruction](CommandInstruction.md)
- [CommandArgument](CommandArgument.md)
- [CommandValue](CommandValue.md)
- [CommandValueKind](CommandValueKind.md)
- [CommandPrecondition](CommandPrecondition.md)
- [CommandOutcomeContract](CommandOutcomeContract.md)
- [CommandOutcomeField](CommandOutcomeField.md)
- [CommandGrammarBody](CommandGrammarBody.md)
- [CommandLimits](CommandLimits.md)
- [CommandProposalBuilder](CommandProposalBuilder.md)
- [CommandInstructionBuilder](CommandInstructionBuilder.md)
- [CommandAiTextCodec](CommandAiTextCodec.md)

## Address-space exchange family

- [CommandAddressAccess](CommandAddressAccess.md)
- [CommandAddressDescriptor](CommandAddressDescriptor.md)
- [CommandAddressSpace](CommandAddressSpace.md)
- [CommandAddressValue](CommandAddressValue.md)
- [CommandExchange](CommandExchange.md)
- [CommandResponse](CommandResponse.md)
- [CommandExchangeTextCodec](CommandExchangeTextCodec.md)

## Coverage note

The compiler emits the public-type inventory into the build XML documentation file. CI now compares every emitted public type against this index and requires a per-type UML companion; the guides and diagrams remain human-authored, and this check does not prove semantic relationship coverage.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
