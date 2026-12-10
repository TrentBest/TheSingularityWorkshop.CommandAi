<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# UC-03 — Correlate an address-space response

## Actor and goal

**Actor:** consuming application / host.

**Goal:** verify that a proposed response belongs to the exact request schema before the host interprets or applies its values.

## Trigger and preconditions

The application has declared a non-empty address space and constructed a `CommandExchange` with a non-empty GUID and valid readable inputs. A model-facing layer or other external consumer returns a candidate response.

## Successful outcome

The host decodes/constructs a `CommandResponse`, then calls `ValidateFor(exchange)`. The response passes only when its GUID and ordered descriptor snapshot exactly match the originating exchange and its values satisfy writable-address, type, uniqueness, and required-output rules.

## Failure and alternatives

Unknown/duplicate addresses, wrong access direction, mismatched value kind, missing required outputs, a different exchange ID, or changed/reordered descriptors are rejected. A valid response still requires host-owned semantic checks, policy, authorization, and application.

## Evidence and status

**Implemented / tested.** See [exchange source](../../../../CommandExchange.cs), [exchange codec](../../../../CommandExchangeTextCodec.cs), and [exchange tests](../../../../tests/CommandAi.Tests/CommandExchangeTextCodecTests.cs).

## Related views

[Exchange sequence](../Sequences/AddressSpaceExchange.md) · [Address validation activity](../Activities/AddressValueValidation.md) · [response guide](../../types/CommandResponse.md)


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
