# AGENTS.md

## Serena MCP

This repo uses [Serena](https://github.com/oraios/serena) for semantic (symbol-level) code retrieval and editing, set up in two places: `.mcp.json` at the repo root (project scope, Claude Code) and `.vscode/mcp.json` (workspace scope, VS Code / GitHub Copilot). The command, arguments and `PATH` are all in those files; this page covers what they do not handle.

### Prerequisites

- **`uv`** on `PATH` (`curl -LsSf https://astral.sh/uv/install.sh | sh`, or `winget install --id=astral-sh.uv` on Windows). Nothing else is needed for Serena itself; the first launch resolves and caches `serena-agent` (currently 2.1.0), which can take a minute. Do not install Serena from an MCP or plugin marketplace; those commands are outdated.
- **A .NET 10 SDK** — the C# language server is the Roslyn server fetched from NuGet and cannot start without one; `global.json` pins `10.0.100`. Without it, `activate_project` still reports `Active language servers: csharp` and every symbol call afterwards fails with `Language server manager is not initialized`. A project-local install:

  ```bash
  curl -fsSL https://dot.net/v1/dotnet-install.sh | bash -s -- --version 10.0.100 --install-dir .dotnet
  ./.dotnet/dotnet restore BeerCss.Blazor.slnx
  ```

  `.dotnet/` is gitignored, and no shell export is needed: the MCP configs already put `<repo>/.dotnet` first on the server's `PATH`, which is the only place Serena looks — it resolves `dotnet` through `shutil.which` and ignores `DOTNET_ROOT`. An SDK installed system-wide on `PATH` works equally well. The restore is what lets Roslyn load every project, both `BeerCss.Blazor` and `BeerCss.Blazor.Stories`.

### At the start of every session

**Check that Serena is installed and connected before doing any work** — `/mcp` in Claude Code, the tools view in VS Code Copilot, or `uvx --from serena-agent serena --version` in a shell. If it is not available, install `uv`, reconnect the MCP server, and say so in your first reply; do not silently work without it.

**Check the .NET SDK before activating the project** — `dotnet --version`, or `./.dotnet/dotnet --version` for a project-local install, and install one as described under Prerequisites if there is none. Activation succeeds without it, but every symbol call afterwards fails with `Language server manager is not initialized`, so say so rather than working without symbols.

**Then start Serena, in this order:**

1. Call **`initial_instructions`**. It returns Serena's operating instructions and your session id — a short hex string such as `` your session id is `7b99d581` ``. Keep it; the tools that create or switch state require it.
2. Call **`activate_project`** with `session` set to that id and `project` set to `beercss-blazor` (or the repo path). This binds the session to `.serena/project.yml` and starts the C# language server.
3. Only then use the symbol tools — `get_symbols_overview`, `find_symbol`, `find_referencing_symbols` and the editing tools. Before step 2 they fail with `No active project`.

`.serena/project.yml` is committed and selects the `csharp` language server, so activation starts Roslyn with no per-client setup: edit that file in a PR rather than letting a client rewrite it. Machine-local overrides belong in `.serena/project.local.yml`, which is gitignored.

The first symbol call after activation takes roughly ten seconds while Roslyn loads the solution; later calls are immediate. Do not retry or fall back to reading whole files because of that first slow `find_symbol`. `get_current_config` reports which project is active mid-session.
