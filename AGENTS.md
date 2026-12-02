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

Install it into `.dotnet/` at the repo root and keep it there; `.dotnet/` is gitignored. The restore is what lets Roslyn load every project — `BeerCss.Blazor`, `BeerCss.Blazor.Stories` and `BeerCss.Blazor.Tests`.

**`tools/sym` needs no PATH setup.** It reads the server's command, args and env from `.agents/mcp.json`, then prepends the repo's `.dotnet` and `~/.local/bin` to `PATH` before launching it, so a cloud session works after these two steps and nothing else.

**Local clients need the SDK on `PATH`.** Desktop and the CLI launch the server themselves, and Serena finds `dotnet` through `shutil.which`, ignoring `DOTNET_ROOT`. `.agents/mcp.json` passes the client's own `PATH` through as `"PATH": "$PATH"` — a whole-value reference, which is the only form Freebuff expands — so the SDK has to be somewhere that client's environment already searches:

```bash
export PATH="$PWD/.dotnet:$HOME/.local/bin:$PATH"   # after cd-ing to the repo
```

A mid-string reference is **not** expanded. `".dotnet:$PATH"` reaches the server as that literal string, so neither `uvx` nor `dotnet` resolves; that was the old value here and it never worked. Do not put one back.

Verified in this repo: the SDK installs as `10.0.100`, `restore` restores all three projects, and with `.dotnet` first on `PATH` and no system `dotnet` at all, the server activates `beercss-blazor` and answers `get_symbols_overview`, `find_symbol`, `find_referencing_symbols`, `find_implementations` and `get_diagnostics_for_file`, and applies `rename_symbol`, `replace_symbol_body`, `insert_before_symbol` and `insert_after_symbol`, while `safe_delete_symbol` deletes an unreferenced symbol and refuses a referenced one without touching the file.

### 3. Start the Serena MCP server

Approve the `serena` server declared in `.agents/mcp.json` in your client — in Freebuff, Settings → MCP — then start it in this order:

1. Call **`initial_instructions`**. It returns Serena's operating instructions and your session id — a short hex string such as `` your session id is `7b99d581` ``. Keep it; the tools that create or switch state require it.
2. Call **`activate_project`** with `session` set to that id and `project` set to the **repo path**. The name only works once the project has been registered: on a client that has never opened this repo, `project: "beercss-blazor"` fails with `ProjectNotFoundError: … Existing project names: []`, while the path creates and registers the project as `beercss-blazor`, after which either form activates it. This binds the session to `.serena/project.yml` and starts the C# language server.
3. Only then use the symbol tools — `get_symbols_overview`, `find_symbol`, `find_referencing_symbols` and the editing tools. Before step 2 they fail with `No active project`.

`.serena/project.yml` is committed and selects the `csharp` language server, so activation starts Roslyn with no per-client setup: edit that file in a PR rather than letting a client rewrite it. Machine-local overrides belong in `.serena/project.local.yml`, which is gitignored.

The first symbol call after activation takes roughly ten seconds while Roslyn loads the solution; later calls are immediate. Do not retry or fall back to reading whole files because of that first slow `find_symbol`. `get_current_config` reports which project is active mid-session.

If the server will not start or its tools are not in your list, check which client you are in before falling back. **A cloud session never has MCP tools.** Freebuff reaches servers only through `search_mcp_tools`/`call_mcp_tool`, and a Cloud chat takes those from a computer's published tool list — never from this workspace — so nothing in this repository can put `find_symbol` in one. In a cloud session use **`tools/sym`** instead: it starts this same server over stdio and is the sanctioned surface there. Steps 1 and 2 still apply, because `tools/sym` launches that server and needs both.

Elsewhere — no symbol tools and no working `tools/sym` because `uv` or the SDK is missing — finish steps 1 and 2, say so in one line in your first reply ("no symbol tools in this session, working from files and the compiler") and carry on with file reads, search and the build. Do not work silently without symbols, and do not spend turns proving they are missing.

## When to use the symbol tools

In a cloud session there are no MCP tools, and `tools/sym` is the same surface: `sym find` is `find_symbol`, `sym refs` is `find_referencing_symbols`, `sym rename` is `rename_symbol`. See "Symbol work in a cloud session" below for the mapping and the commands.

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

## Symbol work in a cloud session

`tools/sym` is the client for a cloud session. It starts the Serena server declared in `.agents/mcp.json` over stdio and exposes its tools as subcommands, from the repo root. The command, arguments and env are read from that entry — bumping `serena-agent` or changing a flag there changes what `tools/sym` runs, with no second copy to keep in step. It adds `--project <repo>` unless the entry already passes one, and prepends `.dotnet` and `~/.local/bin` to the `PATH` it inherits after applying the entry's env:

```bash
tools/sym overview BeerCss.Blazor/Common/BeerMode.cs --depth 1
tools/sym find BeerMode --depth 1
tools/sym find BeerTheme/GetTheme --in BeerCss.Blazor/Common/BeerTheme.cs --body
tools/sym refs BeerMode --in BeerCss.Blazor/Common/BeerMode.cs
tools/sym impls HeadingBase --in BeerCss.Blazor/Components/Typography/HeadingBase.cs
tools/sym diag BeerCss.Blazor/Common/BeerTheme.cs --min-severity 2
tools/sym rename BeerTheme/GetTheme GetThemeClass --in BeerCss.Blazor/Common/BeerTheme.cs
tools/sym replace BeerTheme/GetTheme --in BeerCss.Blazor/Common/BeerTheme.cs --body-file - < new-body.cs
tools/sym insert-after BeerTheme/GetTheme --in BeerCss.Blazor/Common/BeerTheme.cs --body '...'
tools/sym insert-before BeerTheme --in BeerCss.Blazor/Common/BeerTheme.cs --body '...'
tools/sym delete <Symbol> --in <file>   # refuses if referenced; exits 1
tools/sym status      # active project and language server state
```

- **Every invocation takes 8–15 seconds**, nearly all of it Roslyn loading the solution and answering (`refs` is the slowest). That is the cost of the answer, not a failure, and not a reason to fall back to grep. Narrow with `--in` and batch related questions into one command (`--depth`, `--body`) instead of running several.
- **`rename` is the only sanctioned rename.** It updates every C# reference across the solution. It resolves the name you give it first, so `BeerTheme/GetTheme` works and an ambiguous name is refused rather than guessed. Serena reports an error *after* it has applied the rename; `tools/sym` re-resolves the symbol and exits 0 with a notice, so never retry a rename that prints one — read `git diff` instead. Never rename a symbol with `sed`, a rewrite of the file, or `rg`-guided hand edits; those silently miss call sites in other projects and in `.razor` markup, which Roslyn will not touch either — check markup yourself when the symbol appears in a component.
- **`refs` before any delete, rename, move or signature change**, so every call site is updated in the same pass. `delete` enforces this itself: it refuses a symbol that still has references, prints the file and line of each, and changes nothing — and it is a refusal, so `tools/sym` exits 1 and nothing shows in `git diff`. Clear the call sites first.
- **`replace` takes the whole symbol, verbatim.** What you pass replaces the declaration line as well, so include the signature, and it is written at the original indentation with your inner lines left exactly as given — indent them to the member's depth yourself. A body supplied at column 0 under a class still compiles but raises `IDE0055` in `diag`.
- **`overview` before adding** a component, parameter or enum value in a folder, so the new one matches its neighbours.
- **Symbol operations see C# only.** `impls` finds a C# subclass such as `H1 : HeadingBase`, but a component that implements an interface through `@implements IHaveTitle` in `.razor` is invisible to it — it answers `[]`, not an error. `rename` and `refs` miss markup for the same reason, so check `.razor` by hand whenever the symbol appears in a component.
- `--in` takes a repo-relative or absolute path; results and `relative_path` are always repo-relative.
- If `sym` reports `No active project` or the server log, the SDK or `uv` is missing: run steps 1 and 2 rather than reaching for grep.

Grep and file reads remain correct for markup, CSS, `CHANGELOG.md`, `README.md`, story files and workflow YAML, and for text that has no symbol at all.

## When the tools are absent

The symbol tools exist only in a session whose client read `.agents/mcp.json` and approved the server, so a session without them is not a reason to stop and not a reason to improvise.

- **Freebuff reaches servers through a gateway.** Its docs describe an agent-facing pair — `search_mcp_tools` to find a tool, `call_mcp_tool` to invoke it — rather than `find_symbol` appearing in the tool list by name. Freebuff also reads `../.agents/mcp.json` and `~/.agents/mcp.json` after this one, later files winning, so a global entry can override the project's. If neither gateway tool is in your list, that chat has no MCP.
- **A missing client is not a missing install.** `uvx --from serena-agent serena --version` tells you whether the server can run at all, and installing `uv` is what makes that check possible; neither puts the tools on your list, because the list comes from the client. Say which client is missing them.
- **Diagnose the server, do not stand in for it.** Probing the configured command by hand — `initialize` and `tools/list` over stdio — is worth doing when a client does not show the server, because it separates a bad config from a client that never read it. Building a substitute is not: no ad-hoc wrapper script, no hand-driving Roslyn for individual tasks, no treating the probe's tool names as tools you can call. The one exception is `tools/sym`, which is committed, documented above, and is the client this repo sanctions when the client has no MCP — use it rather than growing a second one.
- **A slow call is not an absent one.** Ten seconds on the first `find_symbol` is Roslyn loading the solution, not a failure; give it the ten seconds rather than falling back to grep mid-task.
