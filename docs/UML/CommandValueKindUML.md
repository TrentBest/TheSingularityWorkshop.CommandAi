<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandValueKind — UML neighborhood and use cases

> Provenance: human-authored, source-checked against `CommandValue.cs`; not compiler-generated UML or a runtime trace.

~~~mermaid
classDiagram
  class CommandArgument
  class CommandAddressDescriptor
  class CommandAiTextCodec
  class CommandValueKind {
    <<enumeration>>
    IntegerIdentifier
    LiteralText
  }
  class CommandValue {
    +CommandValueKind Kind
    +ulong? Identifier
    +string? Text
  }
  CommandArgument --> CommandValue : contains
  CommandAddressDescriptor ..> CommandValueKind : declares accepted kind
  CommandValue --> CommandValueKind : discriminated by
  CommandAiTextCodec ..> CommandValueKind : encodes/decodes
~~~

## Source-supported relationships

- Target: public enum in [CommandValue.cs](../../CommandValue.cs).
- Users: `CommandValue`, `CommandAddressDescriptor`, and both text codecs.
- Package: CommandAi core, currently targeting .NET 10; no runtime dependency on GrammarAi, ProtocolAi, or HeadlessAi.

## Use cases

- Distinguish integer-identifier values from literal-text values.
- Validate a proposed address value against its descriptor's declared kind.
- Reject unknown enum names in the strict JSON exchange codec.

## Limits

The enum does not define application vocabulary semantics or authorize values. See [type guide](../types/CommandValueKind.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
