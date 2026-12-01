# AGENTS.md

## Serena MCP

This repo uses [Serena](https://github.com/oraios/serena) for semantic (symbol-level) code retrieval and editing. The server is declared once, in `.agents/mcp.json`; the command, arguments and environment are in that file, and this page covers what it does not handle.

## At the start of every session

**Do this first, before reading code, planning or editing anything.** Work through the three steps in order, and skip a step only when its own check already passes.

### 1. Install `uv`

```bash
# macOS / Linux
curl -LsSf https://astral.sh/uv/install.sh | sh

# Windows
winget install --id=astral-sh.uv
```

Confirm with `uv --version`. `uv` is the only thing Serena itself needs: the first launch resolves and caches `serena-agent` (currently 2.1.0), which can take a minute. Do not install Serena from an MCP or plugin marketplace; those commands are outdated.

### 2. Install a .NET 10 SDK

The C# language server is the Roslyn server fetched from NuGet and cannot start without an SDK, and `global.json` pins `10.0.100`. Without one, `activate_project` still reports `Active language servers: csharp` and every symbol call afterwards fails with `Language server manager is not initialized`.

```bash
curl -fsSL https://dot.net/v1/dotnet-install.sh | bash -s -- --version 10.0.100 --install-dir .dotnet
./.dotnet/dotnet restore BeerCss.Blazor.slnx
```

Install it into `.dotnet/` at the repo root and keep it there: `.agents/mcp.json` gives the server `"PATH": ".dotnet:$PATH"`, so this SDK is the first `dotnet` it finds. Serena resolves `dotnet` through `shutil.which` and ignores `DOTNET_ROOT`, so that entry is the only reason a project-local install is visible to it at all.

The `.dotnet` part is deliberately relative. `shutil.which` resolves a relative `PATH` entry against the server's working directory, which is the repo root — the directory `.agents/mcp.json` is read from. Do not write `$PWD` or any other project-root variable there: Freebuff expands `$NAME` references from its own environment and refuses to load the server when one is missing, and a client launched from the GUI need not export `$PWD`. `$PATH` is the only reference left, and every client sets it. If a client ever starts the server outside the repo root, the relative entry misses and an SDK on the system `PATH` is used instead — install one there in that case.

This has been checked with nothing but the project-local SDK, on a machine with no `dotnet` on `PATH`: with this exact config the server launched its language server as `['.dotnet/dotnet', '…/Microsoft.CodeAnalysis.LanguageServer.dll', '--stdio']` and Roslyn loaded `BeerCss.Blazor.slnx` and answered a `get_symbols_overview` call. The unmodified `PATH` resolves no `dotnet` at all in that state, so the relative entry is what makes it work.

The restore is what lets Roslyn load every project, both `BeerCss.Blazor` and `BeerCss.Blazor.Stories`, and `.dotnet/` is gitignored.

### 3. Start the Serena MCP server

Approve the `serena` server declared in `.agents/mcp.json` in your client — in Freebuff, Settings → MCP — then start it in this order:

1. Call **`initial_instructions`**. It returns Serena's operating instructions and your session id — a short hex string such as `` your session id is `7b99d581` ``. Keep it; the tools that create or switch state require it.
2. Call **`activate_project`** with `session` set to that id and `project` set to the **repo path**. The name only works once the project has been registered: on a client that has never opened this repo, `project: "beercss-blazor"` fails with `ProjectNotFoundError: … Existing project names: []`, while the path creates and registers the project as `beercss-blazor`, after which either form activates it. This binds the session to `.serena/project.yml` and starts the C# language server.
3. Only then use the symbol tools — `get_symbols_overview`, `find_symbol`, `find_referencing_symbols` and the editing tools. Before step 2 they fail with `No active project`.

`.serena/project.yml` is committed and selects the `csharp` language server, so activation starts Roslyn with no per-client setup: edit that file in a PR rather than letting a client rewrite it. Machine-local overrides belong in `.serena/project.local.yml`, which is gitignored.

The first symbol call after activation takes roughly ten seconds while Roslyn loads the solution; later calls are immediate. Do not retry or fall back to reading whole files because of that first slow `find_symbol`. `get_current_config` reports which project is active mid-session.

If the server will not start or its tools are not in your list, finish steps 1 and 2, say so in one line in your first reply — "no Serena tools in this session, working from files and the compiler" — and carry on with file reads, search and the build. Do not work silently without symbols, and do not spend turns proving they are missing.

## When to use the symbol tools

Reach for a symbol tool whenever what you need is a symbol rather than a location:

- **Changing an existing type or member** — `find_symbol` for its current shape, then `find_referencing_symbols` before any rename, move, signature change or `record`/`enum` edit, so every call site is updated in the same pass.
- **Adding a component, parameter or enum value** — `get_symbols_overview` on a file in the folder it belongs in (`BeerCss.Blazor/Components`, `BeerCss.Blazor/Common`, `BeerCss.Blazor/Components/Inputs`) first, so the new one matches the shape of its neighbours instead of inventing one. It takes a file, not a folder: a directory argument fails with `Expected a file path, but got a directory path`.
- **"Where is this used?"** — `find_referencing_symbols` on the symbol, and always before deleting or replacing one, to see what breaks.
- **Reading one member of a large file** — `find_symbol` with the body included, instead of reading a hundred lines of `Inputs/` to find it.

Do not substitute a cheaper-looking tool for a symbol:

- Do not grep for a type, member or enum name you could resolve with `find_symbol`. Text matches include strings, comments, docs and the changelog, and tell you nothing about which of them is the type.
- Do not read a whole file to locate one member, and do not read a group of files on a guess about where something lives: ask Serena where it is.
- Do not rely on your memory of a type after editing something it touches — re-resolve it.

Symbol tools are the wrong tool for markup, styling and prose, and that is most of this repo's surface. A `.razor` edit that only moves elements or classes, CSS, `CHANGELOG.md`, `README.md`, story markup and workflow YAML have no symbols to resolve: read those files directly. A change that spans a `.razor` file and the `[Parameter]` members in its code block wants both — `find_symbol` for the members and their call sites, then a direct read of the markup.

## When the tools are absent

The symbol tools exist only in a session whose client read `.agents/mcp.json` and approved the server, so a session without them is not a reason to stop and not a reason to improvise.

- **Freebuff reaches servers through a gateway.** Its docs describe an agent-facing pair — `search_mcp_tools` to find a tool, `call_mcp_tool` to invoke it — rather than `find_symbol` appearing in the tool list by name. Freebuff also reads `../.agents/mcp.json` and `~/.agents/mcp.json` after this one, later files winning, so a global entry can override the project's. If neither gateway tool is in your list, that chat has no MCP.
- **A missing client is not a missing install.** `uvx --from serena-agent serena --version` tells you whether the server can run at all, and installing `uv` is what makes that check possible; neither puts the tools on your list, because the list comes from the client. Say which client is missing them.
- **Diagnose the server, do not stand in for it.** Probing the configured command by hand — `initialize` and `tools/list` over stdio — is worth doing when a client does not show the server, because it separates a bad config from a client that never read it. Building a substitute is not: no hand-driving Roslyn, no wrapper that fakes `find_symbol`, no treating the probe's tool names as tools you can call.
- **A slow call is not an absent one.** Ten seconds on the first `find_symbol` is Roslyn loading the solution, not a failure; give it the ten seconds rather than falling back to grep mid-task.
