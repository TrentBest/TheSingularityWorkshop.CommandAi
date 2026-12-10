<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandValue — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandValue.cs`; not generated AST or runtime trace.

~~~mermaid
classDiagram
  class CommandArgument
  class CommandAddressValue
  class CommandValue {
    +CommandValueKind Kind
    +ulong? Identifier
    +string? Text
    +FromIdentifier(ulong)
    +FromText(string)
  }
  class CommandValueKind
  class CommandLimits
  CommandArgument --> CommandValue : contains
  CommandAddressValue --> CommandValue : contains
  CommandValue --> CommandValueKind : discriminated by
  CommandValue ..> CommandLimits : literal text bound
~~~

## Source-supported relationships

- Target: [CommandValue.cs](../../CommandValue.cs).
- Users: [CommandArgument](../types/CommandArgument.md) and [CommandAddressValue](../types/CommandAddressValue.md).
- Dependencies: [CommandValueKind](../types/CommandValueKind.md) and [CommandLimits](../types/CommandLimits.md).
- Package: CommandAi.

## Use cases

- Construct an opaque positive integer identity with `FromIdentifier`.
- Construct bounded non-empty literal text with `FromText`.
- Inspect the explicit kind without guessing from the payload.

## Limits

An identifier has no global meaning until a trusted consuming host resolves it. Literal text may contain sensitive data; CommandAi does not redact it. See [type guide](../types/CommandValue.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
