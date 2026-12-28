---
name: ids-test-architecture
description: Use when adding, changing or reviewing TIDS.Conditions tests, package smoke checks and Native AOT coverage.
---

# Test architecture

Search the existing assertions and parameter rows first. Name the failure a new test would catch. Prefer the cheapest layer that reproduces the problem. Keep inputs deterministic and avoid dependencies on the machine clock, global cultures and shared mutable state.

## Assign ownership

- TIDS.Conditions.CompatibilityTests preserves upstream behavioural scenarios. Retain attribution and explain intentional changes to expectations.
- TIDS.Conditions.Tests owns policy, result, rule, generator, analyzer and logging behaviour. Use one-shot sequences, observable disposal and exact exception types where relevant. Assert ParamName and library-controlled message fragments separately.
- eng/PackageSmoke owns package layout and compatibility. Build packages first and clear the ignored consumer cache when reusing a version. Verify that the local feed supplies every TIDS package.
- TIDS.Conditions.NativeAot owns the compiled consumer. Publish it and run the actual native binary.
- Keep throughput and allocation experiments in benchmarks. Record the runtime, build mode, inputs and measurement method.

Use the [verification commands](../../../AGENTS.md#verification). A build without executing tests or an empty selection does not verify behaviour.
