# AGENTS.md

## Serena MCP

This repo uses [Serena](https://github.com/oraios/serena) for semantic (symbol-level) code retrieval and editing, declared three times, one file per client: `.mcp.json` at the repo root (project scope, Claude Code), `.vscode/mcp.json` (workspace scope, VS Code / GitHub Copilot), and `.agents/mcp.json` (project scope, Freebuff). Which file a client reads is the client's business: Freebuff's docs name `.agents/mcp.json` in the project root, `../.agents/mcp.json`, then `~/.agents/mcp.json`, later files winning, and its chats are documented to reach an approved server through a tool-lookup pair rather than the server's tools by name. The command, arguments and `PATH` are all in those files; this page covers what they do not handle.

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

**Check the .NET SDK before activating the project** — `dotnet --version`, or `./.dotnet/dotnet --version` for a project-local install. If there is none, install one as described under Prerequisites and say so in your first reply; do not silently work without symbols.

**Then start Serena, in this order:**

1. Call **`initial_instructions`**. It returns Serena's operating instructions and your session id — a short hex string such as `` your session id is `7b99d581` ``. Keep it; the tools that create or switch state require it.
2. Call **`activate_project`** with `session` set to that id and `project` set to `beercss-blazor` (or the repo path). This binds the session to `.serena/project.yml` and starts the C# language server.
3. Only then use the symbol tools — `get_symbols_overview`, `find_symbol`, `find_referencing_symbols` and the editing tools. Before step 2 they fail with `No active project`.

`.serena/project.yml` is committed and selects the `csharp` language server, so activation starts Roslyn with no per-client setup: edit that file in a PR rather than letting a client rewrite it. Machine-local overrides belong in `.serena/project.local.yml`, which is gitignored.

The first symbol call after activation takes roughly ten seconds while Roslyn loads the solution; later calls are immediate. Do not retry or fall back to reading whole files because of that first slow `find_symbol`. `get_current_config` reports which project is active mid-session.

### When to use the symbol tools

Reach for a symbol tool whenever what you need is a symbol rather than a location:

- **Changing an existing type or member** — `find_symbol` for its current shape, then `find_referencing_symbols` before any rename, move, signature change or `record`/`enum` edit, so every call site is updated in the same pass.
- **Adding a component, parameter or enum value** — `get_symbols_overview` on the folder it belongs in (`BeerCss.Blazor/Components`, `BeerCss.Blazor/Common`, `BeerCss.Blazor/Components/Inputs`) first, so the new one matches the shape of its neighbours instead of inventing one.
- **"Where is this used?"** — `find_referencing_symbols` on the symbol, and always before deleting or replacing one, to see what breaks.
- **Reading one member of a large file** — `find_symbol` with the body included, instead of reading a hundred lines of `Inputs/` to find it.

Do not substitute a cheaper-looking tool for a symbol:

- Do not grep for a type, member or enum name you could resolve with `find_symbol`. Text matches include strings, comments, docs and the changelog, and tell you nothing about which of them is the type.
- Do not read a whole file to locate one member, and do not read a group of files on a guess about where something lives: ask Serena where it is.
- Do not rely on your memory of a type after editing something it touches — re-resolve it.

Symbol tools are the wrong tool for markup, styling and prose, and that is most of this repo's surface. A `.razor` edit that only moves elements or classes, CSS, `CHANGELOG.md`, `README.md`, story markup and workflow YAML have no symbols to resolve: read those files directly. A change that spans a `.razor` file and the `[Parameter]` members in its code block wants both — `find_symbol` for the members and their call sites, then a direct read of the markup.

### When the tools are absent

The symbol tools exist only in a session whose client read one of those files and approved the server. Which file that is differs per client, and a session without them is not a reason to stop, and not a reason to improvise.

- **Know which file your client reads.** Claude Code reads `.mcp.json`; VS Code and Copilot read `.vscode/mcp.json`; Freebuff is documented to read `.agents/mcp.json` from the project root, then `../.agents/mcp.json`, then `~/.agents/mcp.json` — later files winning, so a global entry would override this project's — and to expose nothing until the server is approved in Settings → MCP. When a server works in one client and not another, check this first: the other client may simply never look at that file.
- **Freebuff reaches servers through a gateway.** Its docs describe an agent-facing pair — `search_mcp_tools` to find a tool, `call_mcp_tool` to invoke it — rather than `find_symbol` appearing in the tool list by name. In this workspace no chat has had those two tools, so no MCP call was possible in them whatever the config said. If neither is in your list, that chat has no MCP.
- **What has been checked, and what has not.** Checked: the command in `.agents/mcp.json` starts and answers `initialize` and `tools/list` over stdio, advertising 30 tools including `find_symbol`, `find_referencing_symbols` and `get_symbols_overview`; `serena tools` offers only `description` and `list`, so the shell is no substitute; and this workspace has no `~/.agents/mcp.json`, no `~/.freebuff/mcp.json` and no approved server. Not checked: that a Freebuff chat loads this file, approves the server and exposes the tools — no chat here has reached that state, so treat the Freebuff setup as expected to work rather than proven.
- **Say so in your first reply**, in one line — "no Serena tools in this session, working from files and the compiler" — and then do the work with file reads, search and the build. Do not work silently without symbols, and do not spend turns establishing that they are missing.
- **A missing client is not a missing install.** `uvx --from serena-agent serena --version` tells you whether the server can run at all, and installing `uv` is what makes that check possible; neither puts the tools on your list, because the list comes from the client. If the tools are not there, say which client is missing them.
- **Diagnose the server, do not stand in for it.** Probing the configured command by hand — `initialize` and `tools/list` over stdio — is worth doing when a client does not show the server, because it separates a bad config from a client that never read it. Building a substitute is not: no hand-driving Roslyn, no wrapper that fakes `find_symbol`, no treating the probe's tool names as tools you can call.
- **A slow call is not an absent one.** Ten seconds on the first `find_symbol` is Roslyn loading the solution, not a failure; give it the ten seconds rather than falling back to grep mid-task.
