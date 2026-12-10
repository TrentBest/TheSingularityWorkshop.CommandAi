<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# CommandAi static complexity and resource analysis

## 01 — Scope and method

This is a source-derived algorithmic review of the current public implementation. It describes asymptotic work and the bounds that constrain it. It is not a benchmark, allocation profile, worst-case runtime guarantee, or proof of denial-of-service resistance.

Notation:

- `E`: encoded envelope characters.
- `C`: proposal command count.
- `A`: total argument count across commands.
- `P`: total precondition count.
- `D`: address descriptor count.
- `V`: address value count.
- Hash/dictionary operations are described as expected/amortized constant-time per operation, not adversarial worst-case guarantees.

## 02 — Why this matters

CommandAi parses untrusted representations. A useful complexity statement must be paired with the actual resource limits; asymptotic notation alone is not a security boundary. The implementation bounds the envelope and all major nested collections before retaining or processing them.

## 03 — Operation analysis

| Operation | Expected time | Additional space | Relevant bounds / notes |
|---|---:|---:|---|
| `CommandInstruction` argument/precondition snapshot | O(Aᵢ + Pᵢ) expected | O(Aᵢ + Pᵢ) | At most 64 arguments and 32 preconditions per command; duplicate parameter check uses distinct-value tracking. |
| `CommandProposal` construction | O(C + A + P) expected, plus string hashing/comparison for enriched idempotency identities | O(C) plus bounded nested snapshots | C ≤ 256; argument/precondition totals are bounded by per-command caps; aggregate literal text ≤ 1 Mi UTF-16 chars; GrammarAi body bytes ≤ 128 KiB. |
| `CommandAddressSpace` construction | O(D) expected | O(D) | D ≤ 1,024; snapshots descriptors and builds a dictionary keyed by address ID. |
| Exchange/response value validation | O(V + D) expected | O(V) | V ≤ 1,024; uses a set for duplicate detection, dictionary lookup for each supplied address, and one descriptor pass for required slots. |
| `CommandResponse.ValidateFor` | O(D) | O(1) additional | Checks exchange ID and ordered descriptor equality; D ≤ 1,024. |
| `CommandAiTextCodec.Encode/Decode` | O(E) expected for ordinary string/JSON processing, plus bounded nested validation | O(E) | E ≤ 262,144 UTF-16 chars; decode splits/normalizes bounded lines and parses bounded enriched JSON (maximum JSON depth 16). |
| `CommandExchangeTextCodec.Encode/Decode` | O(E) expected | O(E) | Envelope bounded by CommandLimits; JSON DOM, descriptor/value snapshots, and writer buffer are bounded; transient encoded UTF-8 buffer is capped at six times the character limit. |
| `CommandAiMicroBundle` Encode/Decode | Same as delegated core codec | Same as delegated core codec | Adapter adds no transformation layer; `Load` and `Arbitrate` are O(1). |

`Aᵢ` and `Pᵢ` denote one instruction's argument and precondition counts. The table describes expected collection behavior under normal hash distribution; it does not claim a formal worst-case bound for hash collisions or the runtime JSON implementation.

## 04 — Verification and limits

Source reviewed:

- [CommandInstruction.cs](../CommandInstruction.cs)
- [CommandProposal.cs](../CommandProposal.cs)
- [CommandLimits.cs](../CommandLimits.cs)
- [CommandExchange.cs](../CommandExchange.cs)
- [CommandAiTextCodec.cs](../CommandAiTextCodec.cs)
- [CommandExchangeTextCodec.cs](../CommandExchangeTextCodec.cs)
- [CommandAiMicroBundle.cs](../microbundle/CommandAiMicroBundle.cs)

Boundary tests are in [CommandAiTextCodecTests.cs](../tests/CommandAi.Tests/CommandAiTextCodecTests.cs), [CommandGrammarBodyTests.cs](../tests/CommandAi.Tests/CommandGrammarBodyTests.cs), and [CommandExchangeTextCodecTests.cs](../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs). Exact CI validates those tests and packed-package consumers.

No throughput, latency, GC allocation, or peak-memory benchmark is claimed. Such claims require a dedicated reproducible benchmark workload, runtime/OS/hardware description, package/source revision, warmup and iteration protocol, and raw results. Bounds limit the input domain but do not imply a fixed wall-clock response time.

## 05 — Next step

Use [domain completeness](DOMAIN_COMPLETENESS.md) for the trust/resource boundary and [theory learning path](theory/README.md) for the conceptual model. Add measured benchmarks only when a consumer decision requires them.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
