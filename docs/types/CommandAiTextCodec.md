<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAiTextCodec

## 01 — What it is

The line-oriented text encoder/decoder for ordered compact and enriched proposals under the `CommandAi/1` protocol identity.

## 02 — Why it exists

A consumer needs a bounded transport representation that preserves proposal order and distinguishes the original compact command shape from the enriched atomic-command contract without turning either into an execution instruction.

## 03 — How it works

- `Encode(proposal)` writes the protocol envelope and ordered entries.
- `Decode(text)` reconstructs immutable typed values after strict structural validation.
- Compact entries use `Command=`; enriched entries use `AtomicCommand=` JSON records. Mixed proposals preserve order.
- Enriched records can carry command identity, typed target/scope, idempotency identity, expected-outcome shape, optional grammar-versioned preconditions, and an optional bounded opaque GrammarAi body.
- Encoding emits LF line endings; decoding accepts LF and CRLF. Empty lines are ignored; whitespace-only lines count toward the parser's line guard.
- Malformed/unknown entries, unsupported protocol versions, duplicate identities/parameters, invalid fields, malformed literals, and resource-limit violations are rejected.

The proposal codec is distinct from [CommandExchangeTextCodec](CommandExchangeTextCodec.md), which handles address-space exchange/response JSON. A decoded proposal remains untrusted intent; the codec does not resolve IDs, validate grammar, authorize, dispatch, or execute.

Source: [CommandAiTextCodec.cs](../../CommandAiTextCodec.cs). Tests: [CommandAiTextCodecTests.cs](../../tests/CommandAi.Tests/CommandAiTextCodecTests.cs) and [CommandGrammarBodyTests.cs](../../tests/CommandAi.Tests/CommandGrammarBodyTests.cs).

## 04 — See it in a minute

Run [CommandAi.QuickStart](../../examples/CommandAi.QuickStart/Program.cs) to round-trip compact and enriched entries in one proposal, including the opaque body fixture.

## 05 — Choose your next step

See [codec UML/use cases](../UML/CommandAiTextCodecUML.md), [wire architecture](../ARCHITECTURE.md), and [compatibility notes](../LEGACY_COMPATIBILITY.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
