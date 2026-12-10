<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandArgument — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandArgument.cs`; not compiler-generated or a runtime trace.

~~~mermaid
classDiagram
  class CommandInstruction
  class CommandArgument {
    +ulong ParameterId
    +CommandValue Value
  }
  class CommandValue
  class CommandLimits
  CommandInstruction o-- CommandArgument : ordered parameters
  CommandArgument --> CommandValue : typed value
  CommandArgument ..> CommandLimits : argument/text bounds
~~~

## Source-supported relationships

- Target: [CommandArgument.cs](../../CommandArgument.cs).
- User: [CommandInstruction](../types/CommandInstruction.md).
- Dependency: [CommandValue](../types/CommandValue.md).
- Package: CommandAi.

## Use cases

- Pair a positive parameter identity with a non-null typed value.
- Preserve the parameter's position in the command's ordered argument list.
- Reject duplicate parameter IDs at the enclosing instruction boundary.

## Limits

The parameter ID is opaque and application-defined. It is not a parameter schema or permission. See [type guide](../types/CommandArgument.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
