---
name: full-send
description: Use for planning, implementing or handing off TIDS.Conditions GitHub issues and pull request stacks.
---

# Work a TIDS.Conditions issue

Read the issue, linked work and relevant tests. Separate delivered behaviour from outstanding acceptance criteria. Preserve unrelated edits. The user's request determines permission to publish, release or merge.

## Establish scope

Follow the [Git rules](../../../AGENTS.md#git-rules). Confirm the requested base and inspect the working tree. For an approved stack, target each subsequent PR at the preceding feature branch. Verify the native issue association for carded work. Keep partially completed issues open. Record dependencies, approvals and remaining decisions.

## Verify

Follow the [test guidance](../ids-test-architecture/SKILL.md) and [verification commands](../../../AGENTS.md#verification). Reuse a test result only when the relevant inputs, build outputs, toolchain and environment are unchanged. Check the selected cases, positive count, terminal outcome and cleanup. Recheck affected dependents when a public contract changes.

## Handoff

Keep a single concise handoff with the scope, links, evidence and unresolved items. State what is local, published, merged or released. Distinguish package generation from publication to a registry. Verify that each release artefact includes the licence and that the package consumer uses the version under review.
