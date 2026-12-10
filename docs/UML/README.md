<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi UML and use-case index

All diagrams in this directory are human-authored and source-checked. They describe static declarations and selected use cases; they are not generated ASTs, complete call graphs, runtime traces, or proof of execution.

## View inventory and architecture

- [UML view inventory](VIEW_INVENTORY.md)
- [Component/package architecture](CommandAiArchitecture.md)
- [Data flow and trust boundaries](CommandAiDataFlow.md)
- [Requirement/test traceability](../TRACEABILITY.md)
- [Decision/constraint register](../DECISIONS.md)

## Sequence diagrams

- [Proposal codec](Sequences/ProposalCodec.md)
- [Address-space exchange](Sequences/AddressSpaceExchange.md)

## Activity/control-flow diagrams

- [Proposal decode](Activities/ProposalDecode.md)
- [Address-value validation](Activities/AddressValueValidation.md)

## Use cases

- [Use-case index](UseCases/README.md)

## Optional MicroBundle adapter

- [CommandAiMicroBundle](CommandAiMicroBundleUML.md)

## Proposal and atomic-command family

- [CommandProposal](CommandProposalUML.md)
- [CommandInstruction](CommandInstructionUML.md)
- [CommandArgument](CommandArgumentUML.md)
- [CommandValue](CommandValueUML.md)
- [CommandValueKind](CommandValueKindUML.md)
- [CommandPrecondition](CommandPreconditionUML.md)
- [CommandOutcomeContract](CommandOutcomeContractUML.md)
- [CommandOutcomeField](CommandOutcomeFieldUML.md)
- [CommandGrammarBody](CommandGrammarBodyUML.md)
- [CommandLimits](CommandLimitsUML.md)
- [CommandProposalBuilder](CommandProposalBuilderUML.md)
- [CommandInstructionBuilder](CommandInstructionBuilderUML.md)
- [CommandAiTextCodec](CommandAiTextCodecUML.md)

## Address-space exchange family

- [CommandAddressAccess](CommandAddressAccessUML.md)
- [CommandAddressDescriptor](CommandAddressDescriptorUML.md)
- [CommandAddressSpace](CommandAddressSpaceUML.md)
- [CommandAddressValue](CommandAddressValueUML.md)
- [CommandExchange](CommandExchangeUML.md)
- [CommandResponse](CommandResponseUML.md)
- [CommandExchangeTextCodec](CommandExchangeTextCodecUML.md)

## Conformance note

The diagrams use a target-centered class neighborhood where useful, but full recursive cards, stable type conduits, compiler-derived relationship provenance, and automated stale-output detection are not yet implemented. See [documentation conformance](../DOCUMENTATION_CONFORMANCE.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
