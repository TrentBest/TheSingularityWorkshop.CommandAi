<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandLimits

## 01 — What it is

The central set of public constants bounding CommandAi/1 proposal and payload representations.

## 02 — Why it exists

CommandAi accepts untrusted or externally produced data. Explicit limits bound the amount of work and memory the representation layer is willing to process. These limits are not semantic safety, rate limits, or authorization rules.

## 03 — How it works

| Bound | Maximum |
|---|---:|
| Encoded envelope | 262,144 UTF-16 characters |
| Commands per proposal | 256 |
| Arguments per command | 64 |
| Preconditions per command | 32 |
| Expected-outcome fields | 64 |
| Individual literal / target / scope text | 16,384 UTF-16 characters |
| Aggregate literal data per proposal | 1,048,576 UTF-16 characters |
| Grammar-version identifier | 128 UTF-16 characters |
| Precondition expression | 16,384 UTF-16 characters |
| Idempotency identity | 256 characters |
| Opaque GrammarAi body per command | 32 KiB decoded bytes |
| Opaque GrammarAi body per proposal | 128 KiB decoded bytes |

The in-memory aggregate literal bound and serialized envelope bound are independent. A model may be constructible yet too large to encode. The exchange/response codec also caps address descriptors and values at 1,024 and enforces its own envelope limit.

Source: [CommandLimits.cs](../../CommandLimits.cs), [CommandExchange.cs](../../CommandExchange.cs), and [CommandExchangeTextCodec.cs](../../CommandExchangeTextCodec.cs).

## 04 — See it in a minute

The tests exercise exact and over-limit inputs, including literal, collection, envelope, and opaque-body boundaries. See [CommandAiTextCodecTests.cs](../../tests/CommandAi.Tests/CommandAiTextCodecTests.cs), [CommandGrammarBodyTests.cs](../../tests/CommandAi.Tests/CommandGrammarBodyTests.cs), and [CommandExchangeTextCodecTests.cs](../../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs).

## 05 — Choose your next step

See [resource bounds and trust boundaries](../DOMAIN_COMPLETENESS.md), [theory](../THEORY.md), and [codec UML](../UML/CommandAiTextCodecUML.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
