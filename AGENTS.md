# AGENTS.md

## Serena MCP

This repo uses [Serena](https://github.com/oraios/serena) for semantic (symbol-level) code retrieval and editing. The server's command, arguments and environment live in `.agents/mcp.json`; the cloud-session recipe below repeats that command with the transport flags a client would otherwise supply, so a change to the entry — a `serena-agent` bump, a different `--context` — has to be made in both places. This page covers what the entry does not handle.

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

**The SDK has to be on `PATH` for whatever launches Serena.** Serena finds `dotnet` through `shutil.which` and ignores `DOTNET_ROOT`, so `dotnet` must be on the `PATH` of the process that starts the server — the MCP client, or the shell that starts it for a cloud session:

```bash
export PATH="$PWD/.dotnet:$HOME/.local/bin:$PATH"   # after cd-ing to the repo
```

`.agents/mcp.json` passes the client's own `PATH` through as `"PATH": "$PATH"` — a whole-value reference, which is the only form Freebuff expands — so in a client the export above is what makes the SDK visible. A mid-string reference is **not** expanded: `".dotnet:$PATH"` reaches the server as that literal string, so neither `uvx` nor `dotnet` resolves; that was the old value here and it never worked. Do not put one back.

Verified in this repo: the SDK installs as `10.0.100`, `restore` restores all three projects, and with `.dotnet` first on `PATH` and no system `dotnet` at all, the server activates `beercss-blazor` and answers `get_symbols_overview`, `find_symbol`, `find_referencing_symbols`, `find_implementations` and `get_diagnostics_for_file`, and applies `rename_symbol`, `replace_symbol_body`, `insert_before_symbol` and `insert_after_symbol`, while `safe_delete_symbol` deletes an unreferenced symbol and refuses a referenced one without touching the file.

### 3. Start the Serena MCP server

Approve the `serena` server declared in `.agents/mcp.json` in your client — in Freebuff, Settings → MCP — then start it in this order:

1. Call **`initial_instructions`**. It returns Serena's operating instructions and your session id — a short hex string such as `` your session id is `7b99d581` ``. Keep it; the tools that create or switch state require it.
2. Call **`activate_project`** with `session` set to that id and `project` set to the **repo path**. The name only works once the project has been registered: on a client that has never opened this repo, `project: "beercss-blazor"` fails with `ProjectNotFoundError: … Existing project names: []`, while the path creates and registers the project as `beercss-blazor`, after which either form activates it. This binds the session to `.serena/project.yml` and starts the C# language server.
3. Only then use the symbol tools — `get_symbols_overview`, `find_symbol`, `find_referencing_symbols` and the editing tools. Before step 2 they fail with `No active project`.

`.serena/project.yml` is committed and selects the `csharp` language server, so activation starts Roslyn with no per-client setup: edit that file in a PR rather than letting a client rewrite it. Machine-local overrides belong in `.serena/project.local.yml`, which is gitignored.

The first symbol call after activation takes roughly ten seconds while Roslyn loads the solution; later calls are immediate. Do not retry or fall back to reading whole files because of that first slow `find_symbol`. `get_current_config` reports which project is active mid-session.

If the server will not start or its tools are not in your list, check which client you are in before falling back. **A cloud session never has MCP tools.** Freebuff reaches servers only through `search_mcp_tools`/`call_mcp_tool`, and a Cloud chat takes those from a computer's published tool list — never from this workspace — so nothing in this repository can put `find_symbol` in one. In a cloud session, start the same server yourself and drive it with `mcp2cli`: see "Symbol work in a cloud session" below. Steps 1 and 2 still apply, because that server needs both.

Elsewhere — no symbol tools and no working `mcp2cli` because `uv` or the SDK is missing — finish steps 1 and 2, say so in one line in your first reply ("no symbol tools in this session, working from files and the compiler") and carry on with file reads, search and the build. Do not work silently without symbols, and do not spend turns proving they are missing.

## When to use the symbol tools

In a cloud session there are no MCP tools, and `mcp2cli` exposes the same surface one level down: `mcp2cli tool call find_symbol` is `find_symbol`, with the tool's own argument names (`--arg name_path_pattern=…`, `--arg relative_path=…`). See "Symbol work in a cloud session" below for the commands.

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

A cloud session has no MCP tools, so it starts the server itself and calls it with [`mcp2cli`](https://mcp2cli.dev) — a Rust bridge that exposes each server tool as a command, passing arguments straight through.

```bash
# v0.2.3 is the release these commands were verified against; the installer
# takes a release tag, so drop MCP2CLI_VERSION to follow the latest instead.
curl -fsSL https://mcp2cli.dev/install.sh | MCP2CLI_VERSION=v0.2.3 sh
mcp2cli --version                                  # 0.2.3
```

The pin matters: the argument names and the exit-code behaviour below were checked against `0.2.3` only, and an unknown tag fails the install (exit 1) rather than falling back to the latest release.

Keep the name `mcp2cli`: the binary derives its config name from `argv[0]`, so a rename to `mcp2cli-rs` fails with `config 'mcp2cli-rs' not found`.

Start Serena once as a long-lived server and keep it for the session. Use `--transport streamable-http` — the project's own examples say `streamable_http`, which this build rejects — and pass `--project`, which activates the project at startup and removes the need for any `initial_instructions`/`activate_project` step. Pick a free port (a hard-coded one was already held by another process on a shared VM); it listens on loopback with no authentication:

```bash
export PATH="$PWD/.dotnet:$HOME/.local/bin:$PATH"
PORT=$(python3 -c 'import socket; s=socket.socket(); s.bind(("127.0.0.1",0)); print(s.getsockname()[1]); s.close()')
setsid uvx --from serena-agent --python 3.13 serena start-mcp-server \
  --transport streamable-http --host 127.0.0.1 --port "$PORT" --project "$PWD" \
  --context=desktop-app --agent-interface=tools --open-web-dashboard=false \
  >/tmp/serena-http.log 2>&1 &
echo $! >/tmp/serena-http.pid
MCP="http://127.0.0.1:$PORT/mcp"
```

It answers within about three seconds. Then, from the repo root:

```bash
mcp2cli --url "$MCP" ls --tools                  # capability names and descriptions
mcp2cli --url "$MCP" tool call get_symbols_overview --arg relative_path=BeerCss.Blazor/Common/BeerMode.cs
mcp2cli --url "$MCP" tool call find_symbol --arg name_path_pattern=BeerMode --arg depth=1
mcp2cli --url "$MCP" tool call find_symbol --arg name_path_pattern=GetTheme --arg relative_path=BeerCss.Blazor/Common/BeerTheme.cs
mcp2cli --url "$MCP" tool call find_referencing_symbols --arg name_path=BeerMode --arg relative_path=BeerCss.Blazor/Common/BeerMode.cs
mcp2cli --url "$MCP" tool call get_diagnostics_for_file --arg relative_path=BeerCss.Blazor/Common/BeerTheme.cs
mcp2cli --url "$MCP" tool call rename_symbol --arg name_path=BeerTheme/GetTheme --arg relative_path=BeerCss.Blazor/Common/BeerTheme.cs --arg new_name=GetThemeClass
mcp2cli --url "$MCP" tool call replace_symbol_body --arg name_path=BeerTheme/GetTheme --arg relative_path=BeerCss.Blazor/Common/BeerTheme.cs --arg 'body=…'
mcp2cli --url "$MCP" tool call insert_after_symbol --arg name_path=BeerTheme/GetTheme --arg relative_path=BeerCss.Blazor/Common/BeerTheme.cs --arg 'body=…'
mcp2cli --url "$MCP" tool call insert_before_symbol --arg name_path=BeerTheme --arg relative_path=BeerCss.Blazor/Common/BeerTheme.cs --arg 'body=…'
mcp2cli --url "$MCP" tool call safe_delete_symbol --arg name_path_pattern=<Symbol> --arg relative_path=<file>
```

- **The first call pays for Roslyn, not for the client.** About two seconds on the first `find_symbol`, about five on the first `find_referencing_symbols` while Roslyn builds its index, then roughly 0.3s a call. That first wait is the cost of the session's symbols, not a failure, and not a reason to fall back to grep.
- **Arguments are the tool's own names, and they are not consistent.** `find_symbol` and `safe_delete_symbol` take `name_path_pattern`; `rename_symbol`, `replace_symbol_body` and the insert tools take `name_path`, and `rename_symbol` adds `new_name`. A wrong name is reported as a pydantic `Field required` message and still exits 0.
- **Check the output text, not the exit code.** Tool failures come back as ordinary results with exit 0: a refused delete prints `Cannot delete, the symbol … is referenced in: {…}`, and a bad path prints `Error executing tool …: FileNotFoundError: …`. Only client-side problems — an unknown tool, an unreachable server — exit non-zero.
- **Human output includes the tool's description before the result.** `--json` wraps the same call in `{"app_id", "command", "summary", "lines", "data"}`, where `data.result` is the value and `data.capability` is the tool name, if you want to parse instead of read.
- **It sees edits made outside it.** A file created after the server started was found by the next `find_symbol`, so answers track the working tree rather than a snapshot.
- **`rename_symbol` is the only sanctioned rename.** It updates every C# reference across the solution; verified renaming a member and its call site in another class. Never rename with `sed`, a rewrite of the file, or `rg`-guided hand edits: those silently miss call sites in other projects, and Roslyn does not touch `.razor` markup either — check markup yourself when the symbol appears in a component.
- **`refs` before any delete, rename, move or signature change**, so every call site is updated in the same pass. `safe_delete_symbol` enforces this itself, refusing a referenced symbol and changing nothing; clear the call sites first.
- **`replace_symbol_body` takes the whole declaration, verbatim.** What you pass replaces the signature line too, and Serena writes it at the member's indentation. `insert_before_symbol` and `insert_after_symbol` write the body exactly as given, including at column 0: indent those lines yourself.
- **`get_symbols_overview` before adding** a component, parameter or enum value in a folder, so the new one matches its neighbours.
- **Symbol operations see C# only.** `find_implementations` finds a C# subclass such as `H1 : HeadingBase`, but a component that implements an interface through `@implements IHaveTitle` in `.razor` is invisible to it — it answers `[]`, not an error. `rename_symbol` and `find_referencing_symbols` miss markup for the same reason.
- **Do not bother with `mcp2cli daemon`.** It keeps a connection warm for a *named config*, and even then calls stay at roughly 0.3s because this server's `streamable-http` transport is stateless; the `--url` form used here has no config to daemonise.
- **Stop the server** when the session is done: `kill -- -"$(cat /tmp/serena-http.pid)"`, which ends the process group `setsid` created. It does not stop by itself, and the next session should start its own rather than reuse a stale port.

Verified in this repo against scratch types: `get_symbols_overview`, `find_symbol`, `find_referencing_symbols`, `get_diagnostics_for_file`, `rename_symbol` (declaration and call site both updated), `replace_symbol_body`, `insert_before_symbol`, `insert_after_symbol`, and `safe_delete_symbol` both refusing a referenced member and deleting an unreferenced one.

Grep and file reads remain correct for markup, CSS, `CHANGELOG.md`, `README.md`, story files and workflow YAML, and for text that has no symbol at all.

## When the tools are absent

The symbol tools exist only in a session whose client read `.agents/mcp.json` and approved the server, or that starts the server itself, so a session without them is not a reason to stop and not a reason to improvise.

- **Freebuff reaches servers through a gateway.** Its docs describe an agent-facing pair — `search_mcp_tools` to find a tool, `call_mcp_tool` to invoke it — rather than `find_symbol` appearing in the tool list by name. Freebuff also reads `../.agents/mcp.json` and `~/.agents/mcp.json` after this one, later files winning, so a global entry can override the project's. If neither gateway tool is in your list, that chat has no MCP.
- **A missing client is not a missing install.** `uvx --from serena-agent serena --version` tells you whether the server can run at all, and installing `uv` is what makes that check possible; neither puts the tools on your list, because the list comes from the client. Say which client is missing them.
- **Diagnose the server, do not stand in for it.** Probing the configured command by hand — `initialize` and `tools/list` over stdio — is worth doing when a client does not show the server, because it separates a bad config from a client that never read it. Building a substitute is not: no ad-hoc wrapper script, no hand-driving Roslyn for individual tasks, no treating the probe's tool names as tools you can call. Use `mcp2cli` against the server, which is documented above, rather than growing a new client.
- **A slow call is not an absent one.** Ten seconds on the first `find_symbol` is Roslyn loading the solution, not a failure; give it the ten seconds rather than falling back to grep mid-task.
