<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Repository instructions for AI agents

## Before changing code

1. Read the [shared Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md).
2. Read CommandAi's problem domain, architecture, theory, and status/open questions.
3. Check the current branch head and CI before making assumptions.
4. Read source and tests before changing public contracts.
5. Keep source-implemented behavior, planned work, and verified CI evidence clearly separated.

## Branch and release policy

The permanent branch model is exactly `development` and `master`. Work directly on `development`; the owner handles deletion of branches when explicitly identified as ready. Never delete a branch on the owner's behalf.

Do not modify `master`, merge pull requests, publish to NuGet, deploy, or release without explicit authorization for that specific operation. Keep publication disabled by default in CI.

## Domain boundaries

- ProtocolAi owns shared vocabulary identity and broader causal/event/outcome provenance.
- GrammarAi owns grammar definitions and grammar-specific structural validation.
- CommandAi owns generic proposal/exchange representations, descriptors, typed values, structural bounds, and local request/response correlation.
- HeadlessAi owns configured endpoint communication.
- Consuming applications own their domain-specific definitions and mappings; CiAi owns only its own automation vocabulary and policy.
- AppAi may later own application-program composition and response planning.
- FSM_Execution / consuming host owns live-state resolution, policy, authorization, approval, lifecycle, dispatch, and execution. (FSM_Execution is the current name for the former FSM_Foundry role.)

CommandAi must not depend on GrammarAi or execute commands. Address IDs are contract identifiers, never pointers. Grammar metadata is opaque to CommandAi. A structurally valid response is still untrusted intent.

## Version policy

The `CommandAi/1` protocol identity may evolve in place by owner direction. It is distinct from the NuGet package version. Do not invent a /2 migration or increment a version merely because an internal contract expands. Coordinate consuming repositories and package publication through the owner's release workflow.

## Documentation claims

Never call an example tested unless a recorded run supports that claim. Do not claim wire support for an object model until a codec and tests exist. Do not add unverified badges or claim release readiness based only on a successful build.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>


## Package-aware release branch semantics — mandatory

Branch meaning depends on whether this package has actually been published, not merely on the existence or name of a branch.

- **Never published:** `development` is the authoritative source of truth. `master` is pre-release scaffolding, not a released-package baseline, and may be identical to `development`. Before the first release, the owner may replace/reset the pre-release `master` tree to the verified, approved `development` candidate. Do not preserve artificial pre-release history as though it represented a NuGet release.
- **Previously published:** `master` must represent the exact source commit corresponding to the latest successfully published NuGet package. `development` remains the active forward-moving source. Do not move `master` merely to make it match newer development work.
- **First release transition:** after the exact candidate has passed its release gates and the owner explicitly authorizes publication, publish that approved candidate. Establish `master` at the exact released source commit. Afterward, development may advance independently.
- **Classification evidence:** verify publication history from the authoritative NuGet feed and release/publish evidence. Do not infer that a package was published from a project file, version string, tag, successful pack job, skipped publish job, or branch name.
- **Branch count:** the permanent target remains exactly `master` and `development`. For an unreleased package, equality is normal and desirable; for a released package, divergence is normal after subsequent development.
- **Authorization boundary:** this policy describes the intended release model; it is not blanket permission to publish, force-push, replace a branch, merge, delete branches, or deploy. Obtain explicit owner authorization for the specific operation. Never publish NuGet packages without explicit authorization.

When auditing, record the package's verified publication state as `never-published` or `published`, the latest published version and source SHA when applicable, both branch SHAs, and the evidence used to classify it. If publication state cannot be verified, mark it `unknown` and preserve both refs until clarified.
