<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandGrammarBody — UML neighborhood and use cases

> Provenance: human-authored, source-checked against [CommandGrammarBody.cs](../../CommandGrammarBody.cs); the GrammarAi edge is an external ownership relationship, not a project reference.

~~~mermaid
classDiagram
  class CommandInstruction
  class CommandGrammarBody {
    +uint GrammarWireVersion
    +ReadOnlyMemory~byte~ Payload
    +int PayloadLength
  }
  class CommandLimits
  class GrammarAi
  CommandInstruction --> CommandGrammarBody : optional opaque body
  CommandGrammarBody ..> CommandLimits : byte bounds
  CommandGrammarBody ..> GrammarAi : decode/validate externally
~~~

## Source-supported relationships

- Target: [CommandGrammarBody.cs](../../CommandGrammarBody.cs).
- Consumer: [CommandInstruction](../types/CommandInstruction.md).
- External owner: GrammarAi interprets the body format and validates grammar structure.
- Package: CommandAi preserves bytes and has no GrammarAi runtime dependency.

## Use cases

- Attach a bounded opaque GrammarAi payload to an enriched atomic command.
- Preserve a positive wire-version identity and defensively copied bytes.
- Encode the payload as canonical Base64 in the proposal wire format.

## Limits

Byte preservation does not prove grammar validity, and an opaque body is not automatically safe for logging or disclosure. See [type guide](../types/CommandGrammarBody.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
