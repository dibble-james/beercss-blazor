# visual-tests

Screenshots every story in `BeerCss.Blazor.Stories` and compares it with a baseline, so a BeerCSS or
component change shows up as a reviewable image diff instead of something nobody notices.

This is a [Playwright](https://playwright.dev) project: `npx playwright test` is the whole harness.

## Run it

```bash
cd visual-tests
npm install                          # once
npx playwright install chromium      # once; needs the browser's system libraries on Linux
npx playwright test
```

On Linux the browser also needs its system libraries
(`npx playwright install-deps chromium`, which needs root) and at least one installed font — with no
fonts, text renders with zero height and every story looks empty.

The run publishes the app itself: `scripts/serve-demo.mjs` runs
`dotnet publish BeerCss.Blazor.Stories -c Release -o ../.demo-publish` and serves the published
`wwwroot` with `http-server` on `127.0.0.1:4173`, which Playwright starts and stops around the suite.
It shells out to `dotnet` on the `PATH` (or `DOTNET_HOST_PATH` when set), so a .NET 10 SDK has to be
available.

### The story list

`stories.json` is the test matrix: every story the app contains, with the id that addresses it on its
canvas and the `[Stories("Kind")]` group it belongs to. Nothing parses the story sources.

`scripts/story-index.mjs` writes it the way the app builds its own sidebar: it opens the demo in
headless Chromium and calls `window.BlazingStory.getStoryIndex()`, keeping the entries the app reports
as type `story`. That API works in the published app from Blazing Story `1.0.0-preview.98`, where its
response survives IL trimming.

Every run writes it. `global.setup.mjs` asks the app for the index after Playwright has started the
demo and before it collects the test files, so a local run, a pull request and a baseline dispatch are
all measured against the stories the app actually contains. Nothing is committed: the file is
gitignored, because a copy in the tree could only ever disagree with the app it is supposed to
describe.

Nothing outside a run writes it, so a fresh clone has no catalog until the suite has run once. That is
the cost of having one writer: editor test discovery and `npx playwright test --list` load the specs
without running the setup hook, so both need a run to have happened, and the missing file says so.

### Just one component

```bash
BEERCSS_STORY=components-card--default npx playwright test
```

`BEERCSS_STORY` takes a comma-separated list of story ids (the ids are the baseline file names).

### Against a demo you already have running

```bash
BEERCSS_DEMO_URL=http://127.0.0.1:5080 npx playwright test
```

That skips publishing and serving entirely.

## How a story is captured

Each story is one test against its isolated canvas (`/iframe.html?id=<story id>&viewMode=story`) in a
fresh browser context: viewport 1280×800, `deviceScaleFactor: 1`, light colour scheme,
`reducedMotion: reduce`, locale `en-US`, timezone UTC. Chromium runs with
`--disable-lcd-text --force-color-profile=srgb --font-render-hinting=none --hide-scrollbars` so text is
antialiased in grayscale and colour is not subject to a display profile.

Each story is captured once per profile in the matrix in `support/captures.ts`. The canonical
`default` profile covers every story at 1280×800. A further profile names the `[Stories("Kind")]`
groups it covers, so a story is captured once per profile that covers it: `narrow` (390×844, whole
scrollable page) exists for layout-critical kinds and covers `Components/Inputs/Text`, so those
stories have a `<story id>--narrow.png` baseline beside their canonical one. A kind that has not
opted in adds no captures and no baselines.

The `dark` and `full-dark` profiles pass `theme=dark` to the canvas. A story that renders a
`BeerMode.System` root (`div.beer.system`) ignores that query and follows the browser, so those
captures also emulate `prefers-color-scheme: dark` for it; explicit dark stories keep the light
system preference.

### Page stories are captured full-page

The canonical 1280×800 capture only shows the fold, and `Gallery/Home` and each `Gallery/*` section
story are pages rather than components, so they are split by profile instead of by content:
`full` and `full-dark` capture the whole scrollable page at 1280 wide, one per mode, and cover
`Gallery/Home` and the 41 Gallery section kinds. That keeps one story for the page — the sections stay
in the order the site has them, which is the point of the comparison — while every section below
the fold is still captured. The page is given a scrollable canvas by the storybook layout's
`<main>`; if it ever stops growing, the full-page captures come back 800px tall and fail on size.

Before the capture the test waits for the Blazor app to render, for `document.fonts.ready`, and for
Blazing Story's `window.BlazingStory.readyView()`, which resolves once the canvas has rendered and its
opening backdrop transition has finished — so nothing here reads the app's internal ready class or its
`.default-background` element. The app only awaits fonts and stylesheets on its manager page, not on a
canvas, which is why `document.fonts.ready` stays.

It then freezes what no stylesheet can: `<video>`/`<audio>` elements are paused and rewound (the shapes
story embeds an autoplaying video), and an SVG used as a `mask-image` or `background-image` that still
contains SMIL animation is replaced with a copy minus those elements, at its first frame (the same story
masks with a `loading-indicator.svg` whose path is morphed by `<animate>`). CSS animations and
transitions are disabled, and the caret hidden, by the screenshot options (`animations: 'disabled'`,
`caret: 'hide'`) rather than by an injected stylesheet.

A file input has no value until a file is chosen, and BeerCSS's field shows nothing until `beer.js`
mirrors the chosen names into the read-only text input beside the hidden input. So the kinds listed in
`support/files.ts` have a sample file selected with `setInputFiles` before the capture, and the test
waits until the field shows its name: a `FileField` story captures a field with a file in it, not an
empty one. A kind that is not listed keeps its untouched, empty state.

Playwright then retries the screenshot until two consecutive captures match, so a frame taken
mid-render can never become a baseline.

If a story id does not resolve, the canvas shows "Couldn't find story matching …" and the test fails
naming the story rather than capturing an empty image: every story renders inside the layout's
`<Beer>` root, and its absence is treated as a catalog bug. The same goes for a component that
throws — Blazor's error banner (`#blazor-error-ui`) replaces it while the root survives — so a
visible banner fails the test naming the story, and a crash can never be captured as a baseline.

## Baselines

`baselines/<story id>.png` for the canonical profile, and `baselines/<story id>--<profile>.png` for
any other: `support/captures.ts` builds the name and `snapshotPathTemplate` in
`playwright.config.ts` only adds the extension. A failure writes the actual, expected and diff images
under `test-results/`.

Comparison uses Playwright's own image comparison: per-pixel colour tolerance `threshold: 0.2` in
YIQ space, and at most `maxDiffPixelRatio: 0.001` of the canvas may differ — about 1000 pixels on a
1280×800 page. Faint antialiasing drift passes; a recoloured component, or any change to the image
size, fails.

**The canonical baselines come from a manual run of the `Visual tests` workflow**, not from
`--update-snapshots` on your machine. Chromium's rendering depends on the OS, the font stack and the
browser build, so a capture from a developer machine (macOS, Windows, or a Linux box with different
fonts) is not a valid baseline and will fail the pull request run.

To accept a change, or to seed a new story:

1. Run the `Visual tests` workflow. It executes `npx playwright test --update-snapshots=all` and
   uploads the resulting PNGs as the `baselines` artifact. A dispatch runs the version of the
   workflow on the ref you give it, so point it at the branch that has your stories
   (`gh workflow run visual.yml --ref <branch>`); the Actions "Run workflow" button only appears once
   the workflow is on `main`. The capture mode is `all`, not the flag's default `changed`: in
   `changed` mode a capture is only written when it misses the comparison's tolerance, so a small
   change — a file name appearing in a field — would pass and silently keep the old baseline.
2. Download the artifact, review the images, and commit them under `visual-tests/baselines/`. The
   artifact carries every capture whose bytes changed, which includes the sub-tolerance antialiasing
   drift the comparison deliberately ignores, so commit only the images the change is about.
3. Explain in the pull request why the rendering changed.

A dispatch rewrites the baselines it captures but does not delete anything, so an orphaned PNG comes
along in the artifact — see below.

### Renamed or deleted stories

Baselines are only compared with stories that exist, so a renamed or deleted story would leave a PNG
behind that silently approves an old rendering. `tests/baselines.spec.ts` fails the run and names
every orphaned baseline; delete those PNGs.
