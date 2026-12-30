---
$attribute: CustomPage("BeerCSS script and Blazor")
---

# BeerCSS script and Blazor

BeerCSS 5.0.3 ships a script, `beer.min.js`, that changes a few page elements after they render. Blazor keeps its own view of the page, so each shared element has one owner: Blazor owns what a component renders, and `beer.min.js` owns only what the wrapper leaves to it.

## How the script loads

`<Beer>` loads the bundled scoped stylesheet and `beer.min.js` by default (`AutoLoad="true"`). `<HeadContent>` adds the stylesheet to the page head in the `beer` CSS layer, and `Beer.razor.js` imports `beer.min.js` after the first render. Set `AutoLoad="false"` when the host page loads BeerCSS itself, for example from the bundled files, the CDN or libman. Pages rendered without Blazor interactivity get the stylesheet but no script from `<Beer>`; add the module `<script>` to the host page for those pages.

Load `beer.min.js` once: do not load the bundled copy and an external copy together. The wrapper supports the scoped BeerCSS build only; the unscoped build is not supported.

## Ownership table

| Component | Element and write | Owner | Evidence |
|---|---|---|---|
| `<Beer>` | Adds `light` or `dark` to `<body>` when the script loads and `body` has neither class | Script; ignored by the scoped CSS, which has no `body` selector | Probed in browser |
| `<Beer>` | `.beer` root mode class (`light`, `dark` or `system`) and the palette in the page head | Blazor | Probed in browser |
| `<Beer>` | Loads the scoped stylesheet into the page head and imports `beer.min.js` after the first render while `AutoLoad` is on | Blazor | Source; the script ran in the probes |
| `Progress` | `value` attribute (omitted when no percentage is set) and `max="100"` | Blazor | Probed in browser; bUnit |
| `Progress` | Inline `--_value` on `<progress>`, outside Chrome for Windows, Linux and Android | Script | Probed in browser: macOS Chrome user agent writes `--_value: 0` on the circle; Linux Chromium writes nothing |
| `Slider` | Whole inline style of `label.slider`: `--_start`, `--_end`, `--_value1`, `--_value2` | Script | Probed in browser: the default story writes `--_value1: '10'`; ArrowRight updates it to `'11'` |
| `TextField`, `NumberField`, `DateField`, `SearchField` | `placeholder=" "` when the input has none | Blazor renders it by default: `TextField`, `NumberField` and `DateField` keep a caller's placeholder, and `SearchField` does the same on both inputs. The script leaves it alone | Probed in browser; bUnit |
| `NumberField` | Empty number input `value` property set to `""` at setup | Script | From source |
| `TextArea` | `placeholder=" "` when the textarea has none | Blazor renders it by default when the caller gives no placeholder or an empty one; the script leaves it alone | Probed in browser; bUnit |
| `TextArea` | Inline `block-size` after setup and each input, outside Chrome for Windows, Linux and Android | Script | Probed in browser: Linux Chromium has no inline style; macOS Chrome user agent gets `block-size: 30px` |
| `FileField` | `change` listener on the file input | Script | From source |
| `FileField` | Mirror `value` property (names joined with `", "`) and `readOnly = true` | Script | Probed in browser: the mirror has no `value` attribute and shows the chosen name after file selection |
| `FileField` | Mirror `readonly` attribute and `placeholder=" "` | Blazor renders both; the script also sets `readOnly` to `true` | Probed in browser; bUnit |
| `ColorField` | `change` listener on the colour input | Script | From source |
| `ColorField` | Mirror `value` property copied from the colour input and `readOnly = true` | Script | Probed in browser: the mirror has no `value` attribute and shows `#6750a4` |
| `ColorField` | Mirror `readonly` attribute and `placeholder=" "` | Blazor renders both; the script also sets `readOnly` to `true` | Probed in browser; bUnit |
| `SelectField` | `placeholder` property (`" "`) on focus and blur; no `placeholder` attribute | Script | Probed in browser: after focus and blur `select.placeholder` is `" "` and the attribute is absent |
| `Button`, `Chip` with `Ripple` | Appends a `.ripple-js` child element on pointer press or Space key and removes it on `animationend` | Script | Probed in browser |
| `Button`, `Chip` with `Wave`; `ListItem` with `Wave` | None; `wave` is a CSS-only animation | CSS | From source; `ListItem` has no script write |
| `Menu`, dialogs, snackbars, pages | None; the components render no `data-ui`, so the script's `[data-ui]` handlers apply only to raw markup | Blazor | From source; 2026-12-27 check |

Evidence: **probed in browser** means checked in Chromium with the bundled scoped files and `beer.min.js`. Field rows and the `SelectField` row were probed on 2026-12-30 with the storybook stories, in default Linux Chromium and a macOS Chrome user agent. The `Button` and `Chip` ripple row was probed on 2026-12-30 with their `Wave and ripple` stories: a pointer press on the `Ripple` control added a `.ripple-js` child, which the script removed after the 600 ms animation, and the Space key added the same child. The `Progress` and `Slider` rows and the `<Beer Mode>` root class were checked on 2026-12-27 and again on 2026-12-30; the `body` mode class was probed on 2026-12-27. **From source** means read from the bundled BeerCSS 5.0.3 `beer.min.js`. **bUnit** means the component markup test in `BeerCss.Blazor.Tests`.

## What Blazor and the script each own

- The field components render `placeholder=" "` by default: `TextField`, `NumberField` and `DateField` keep a caller's placeholder or use `" "` for an empty one, and `SearchField` does the same on both inputs. The script leaves that attribute alone.
- `FileField` and `ColorField` render their read-only mirror inputs without a `value` attribute. The script fills the mirrors and clears them. `FileField.FileName` is still set by the change handler for callers; it is not rendered.
- `Button` and `Chip` with `Ripple` accept the script's `.ripple-js` child, which removes itself when its animation ends. `Wave` and `ListItem` have no script write.
- The `<Beer>` root's mode class and the page-head styles belong to Blazor. The `light` or `dark` class the script puts on `<body>` is script-owned and ignored by the scoped CSS.

## Accepted limits

- **`<Beer Mode>` and `<Beer AutoLoad>`** — `<Beer Mode>` owns `.beer`; the script's `<body>` class does not change it. `<Beer>` loads `beer.min.js` only on interactive pages; a static page gets the stylesheet but no script. With `AutoLoad="false"`, the host page loads the script.
- **`Slider`** — the track variables depend on the rendered input width. A value changed in code can lag until the next user input or DOM insertion. The script replaces the whole inline style of `label.slider`.
- **Indeterminate `Progress`** — `value` stays omitted, so assistive technology sees an indeterminate bar. On macOS Chrome and other browsers outside Chrome for Windows, Linux and Android, the script writes inline `--_value: 0` over the stylesheet's fallback of 50, so an indeterminate circle can show empty. Accepted.
- **`FileField` and `ColorField` mirrors** — the script owns the mirror values. A `ColorField` value changed in code can wait for the next script run before the mirror shows it.
- **`TextArea` height** — script-owned inline `block-size`, written only outside Chrome for Windows, Linux and Android. Chrome for Windows, Linux and Android gets no height write.
- **Caller `style` on `TextArea` or `Progress`** — the script adds its own inline style on the same element. A later Blazor re-render that changes the caller's `style` replaces the whole style attribute; the script's part returns on the next script run.
- **`SelectField`** — the script sets a `placeholder` property on the select on focus and blur. It adds no attribute, so the markup does not change.
