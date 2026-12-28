# TIDS.Conditions code index

Restore the locked jCodeMunch environment from the checkout root. Each worktree has its own virtual environment and code index. The commands require uv and Python 3.10 or newer.

Bash

```bash
uv sync --project .codex/mcp --locked
CODE_INDEX_PATH="$PWD/.jmunch/code-index" JCODEMUNCH_SHARE_SAVINGS=0 uv run --project .codex/mcp --locked jcodemunch-mcp index "$PWD" --no-ai-summaries
```

PowerShell 7+

```pwsh
uv sync --project .codex/mcp --locked
$env:CODE_INDEX_PATH = "$PWD/.jmunch/code-index"
$env:JCODEMUNCH_SHARE_SAVINGS = "0"
uv run --project .codex/mcp --locked jcodemunch-mcp index "$PWD" --no-ai-summaries
```

Start your client from the project root. Trust the checkout before enabling project servers. Restart the client after configuration changes. Codex, Claude, VS Code and OpenCode use the same locked server and local store. Use `resolve_repo` to check the absolute source root. When only the compact surface is visible, call `order` with `action` set to `resolve_repo` and `args` set to an object with the absolute checkout `path`. Use the returned `repo` with `get_repo_outline` and `search_symbols` through the same interface. Reindex from this checkout if it differs. Keep .jmunch, .venv, credentials and machine-specific MCP settings out of Git. No global service or reindex hook is required.
