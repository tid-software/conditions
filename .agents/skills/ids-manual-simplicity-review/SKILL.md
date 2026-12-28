---
name: ids-manual-simplicity-review
description: Identify speculative defensive machinery and unnecessary complexity in a requested scope. Use only when the user explicitly requests ids-manual-simplicity-review; never invoke automatically during implementation or review.
---

# Manual simplicity review

Find complexity whose cost is not justified by a credible requirement or failure
scenario at the expected operating scale. Produce findings by default. Apply
supported simplifications when the user requests implementation; this skill
does not independently authorize Git or external mutations.

## Review the requested scope

Follow repository exploration guidance. Trace callers, data provenance, framework
contracts and relevant tests before classifying a guard as unnecessary. Compare
nearby implementations with the same responsibility. Separate measured or
documented requirements from assumptions about future scale.

Look for candidates such as:

- Random-identifier collision preflights, allocation retries and failure branches.
  Prefer generating once; modestly widen the value if evidence shows a real risk,
  accounting for human entry and storage constraints.
- Checks duplicating verified framework, type or database guarantees, including
  impossible row counts for updates by primary key and insert-count checks after
  a save that already reports failure through exceptions.
- Revalidation of trusted internal values where the same rule already ran and
  neither the value nor the relevant state could have changed.
- Fallbacks, recovery paths, configuration and abstractions supporting hypothetical
  requirements without current callers or a concrete failure scenario.

These are search leads, not automatic findings. Existing tests demonstrate
current expectations, not necessarily a requirement to retain the implementation.
Code length, a low observed failure rate or the presence of a guard alone does
not establish unnecessary complexity.

## Assess and simplify

For each supported finding, identify the location, the problem the code tries to
solve, evidence that the problem is not credible here or is handled elsewhere,
the cost of retaining it, and the simplest replacement. State uncertainty and
any behavior change. Note important candidates retained and why, without listing
every ordinary validation check.

Preserve meaningful protocol validation, cryptographic verification, ownership
checks, resource bounds, replay protection and transaction/concurrency controls.
Distinguish random collisions from ordinary business uniqueness and competing
requests. Check data freshness before treating validation as redundant.

When implementing, remove obsolete branches and supporting code together. Update
or remove tests only when their sole purpose is enforcing the discarded machinery;
retain coverage of real behavior and invariants. Run the smallest relevant checks
and repository-required gates. Report actual results and unresolved risks without
claiming that a search found every possible example.
