# Working in TIDS.Conditions

Read the nearest guidance and verify behaviour against source, callers and tests. Keep the exact casing of TIDS.Conditions in namespaces, packages, projects and examples. This MIT project builds on CuttingEdge.Conditions. Retain the upstream notice and explain intentional differences when porting code or examples.

## Choose the relevant skill

- Use [full-send](.agents/skills/full-send/SKILL.md) for GitHub issue and PR work.
- Follow [ids-test-architecture](.agents/skills/ids-test-architecture/SKILL.md) for test ownership and verification.
- Read [csharp-unions](.agents/skills/csharp-unions/SKILL.md) for .NET 11 result contracts.
- Use [dotnet-inspect](.agents/skills/dotnet-inspect/SKILL.md) when investigating packages or runtime API differences.
- Use [ids-manual-simplicity-review](.agents/skills/ids-manual-simplicity-review/SKILL.md) only for an explicitly requested simplicity review.
- Follow [ids-unslop](.agents/skills/ids-unslop/SKILL.md) for clear documentation and reviews.

## Engineering

- Share rules across the static and instance entry points. Keep configured instances immutable. Test guards, result paths, failure ordering and observer calls for new rules.
- Keep the core free of provider dependencies. Use Microsoft.Extensions.Logging.Abstractions for logging. Applications own logger lifetimes, scopes and sinks. Keep caller expressions, input values and custom messages out of log payloads.
- Preserve short-circuiting, single-use enumerable behaviour, cancellation and exceptions from caller code. Include tests for failure paths and null inputs.
- Document public and protected .NET declarations. Fix compiler, package, trimming and analyzer warnings at source. Do not suppress them to pass a gate.

## Git rules

Keep changes scoped. Stage only requested paths, review the staged diff and verify the intended remote and branch before publishing. Use Conventional Commits. Keep credentials, machine configuration, private endpoints and generated evidence out of Git.

## Verification

Run these from the root in Bash or PowerShell 7+. Use the .NET SDK selected by global.json. Start with focused tests and run the solution before handoff. Check generated code and package contents after changing the public surface. Native AOT needs a supported native toolchain.

```
dotnet build TIDS.Conditions.slnx -c Release
dotnet test --solution TIDS.Conditions.slnx -c Release --no-build
dotnet pack TIDS.Conditions.slnx -c Release --no-build -o artifacts/packages
node eng/tooling/sync-agent-skills.mjs --check
```

## Source and worktrees

Use the repository-local jCodeMunch MCP for indexed exploration when available. Follow the [restore and indexing instructions](.codex/mcp/README.md). Verify that source_root matches this exact worktree, inspect the repository outline and use symbol search before reading implementations. Refresh changed files incrementally. Fall back to direct source when the index is unavailable or incomplete.

Keep .codex/config.toml and the locked .codex/mcp tools local to the repository. Avoid global server entries, hook installers and login services. Keep private services in user configuration.

.agents/skills owns the shared skills. CLAUDE.md links here. After changing skills, run `node eng/tooling/sync-agent-skills.mjs` and its `--check` mode. Windows needs Developer Mode or symlink privileges and Git core.symlinks=true.
