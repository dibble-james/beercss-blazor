---
$attribute: CustomPage("Getting started")
---

# Getting started

## Installation

Grab the package from NuGet [![NuGet Version](https://img.shields.io/nuget/v/BeerCss.Blazor)](https://www.nuget.org/packages/BeerCss.Blazor).

The package ships the pinned BeerCSS 5.0.3 scoped build as static web assets. The package does not auto-load them; add the stylesheet and module script to your host page:

```html
<link rel="stylesheet" href="_content/BeerCss.Blazor/beer/beer.scoped.min.css" />
<script type="module" src="_content/BeerCss.Blazor/beer/beer.min.js"></script>
```

In a Razor host with `MapStaticAssets()` (for example a .NET 10 Blazor Web App), use `@Assets` so the files get their content hash:

```razor
<link rel="stylesheet" href="@Assets["_content/BeerCss.Blazor/beer/beer.scoped.min.css"]" />
<script type="module" src="@Assets["_content/BeerCss.Blazor/beer/beer.min.js"]"></script>
```

Add the namespaces to your `_Imports.razor`:

```razor
@using BeerCss.Blazor.Components
@using BeerCss.Blazor.Common
```

Add the root component to your `_MainLayout.razor`:

```razor
@inherits LayoutComponentBase
<Beer>
    @Body
</Beer>
```

## BeerCSS version

The wrapper targets **BeerCSS 5.0.3** and supports the **scoped** build only: unscoped BeerCSS CSS is not supported. `<Beer>` renders the `.beer` root the scoped selectors target. Use the 5.0.3 assets: the `Rounding` side values (`NoRoundLeft`, `NoRoundRight`) rely on the order v5 emits its rounding classes in.

### External CDN

To load BeerCSS yourself instead of using the bundled copy, pin jsDelivr to `beercss@5.0.3` and verify the files with SRI:

```html
<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/beercss@5.0.3/dist/cdn/beer.scoped.min.css" integrity="sha384-6FjgBPRNQK5nxyciHdoyukmcO9oVTltfGqQlNQPmoOl2rR9Xvxuw9mZ6UY4Sl5zd" crossorigin="anonymous" />
<script type="module" src="https://cdn.jsdelivr.net/npm/beercss@5.0.3/dist/cdn/beer.min.js" integrity="sha384-7xZPd8qp8XUHrLKlKeZKr5yHcqeQ0Juz7GLT0AOsAIMhtHNqKJg5bfFCj782KnFh" crossorigin="anonymous"></script>
```

Load BeerCSS once. Do not load the bundled copy and an external copy together — one scoped stylesheet and one `beer.min.js`. The bundled assets include the outlined Material Symbols font; the rounded, sharp and subset icon faces still fall back to the pinned jsDelivr URLs.

### libman

To fetch the scoped files with [LibMan](https://learn.microsoft.com/aspnet/core/client-side/libman/), pin `beercss@5.0.3` in `libman.json`:

```json
{
  "version": "3.0",
  "defaultProvider": "jsdelivr",
  "libraries": [
    {
      "library": "beercss@5.0.3",
      "destination": "wwwroot/lib/beercss",
      "files": [
        "dist/cdn/beer.scoped.min.css",
        "dist/cdn/beer.min.js",
        "dist/cdn/*.svg",
        "dist/cdn/material-symbols-outlined.woff2"
      ]
    }
  ]
}
```

`libman restore` saves the files under `wwwroot/lib/beercss/dist/cdn/`. Link the stylesheet and load the module script from there:

```html
<link rel="stylesheet" href="lib/beercss/dist/cdn/beer.scoped.min.css" />
<script type="module" src="lib/beercss/dist/cdn/beer.min.js"></script>
```

The stylesheet reads the SVG masks and the outlined icon font from the same folder; the rounded, sharp and subset icon faces still fall back to the pinned jsDelivr URLs. With `MapStaticAssets()`, use `@Assets["lib/beercss/dist/cdn/beer.scoped.min.css"]` and `@Assets["lib/beercss/dist/cdn/beer.min.js"]` as above.

### Nav-group markup

v5 rounds the buttons inside a `nav.group` itself, so the ones in the middle no longer carry `no-round`:

```html
<nav class="group">
  <button class="left-round">Button</button>
  <button>Button</button>
  <button>Button</button>
  <button class="right-round">Button</button>
</nav>
```

`Group` renders the `nav.group` already, so only the buttons change: round the outer edges and leave the middle ones alone.

```razor
<Group Connected>
    <Button Rounding="Rounding.LeftRound">Left</Button>
    <Button>Middle</Button>
    <Button Rounding="Rounding.RightRound">Right</Button>
</Group>
```

For fully square corners, every button takes `no-round`, and the outer two keep the side that stays rounded — `Rounding.NoRoundLeft` and `Rounding.NoRoundRight` do exactly that.

## Modules

BeerCSS 5.0.3 can load only the modules a page uses. `beer.loader.js` fetches the modules named in its own query string, from the folders next to itself. The package ships only the all-in-one scoped bundle, so vendor the loader and module files from `beercss@5.0.3` when you use modules:

```html
<script type="module" src="beer/dist/cdn/beer.loader.js?settings=global,light,reset&elements=button,field,typography,media&helpers=form&scoped=true"></script>
```

The `&scoped=true` query makes the loader fetch the `*.scoped.min.css` module files. The page content must sit inside a `.beer` root (or `<beer-css>`), the root the scoped selectors target:

```html
<div class="beer light">
    ...
</div>
```

Do not load the all-in-one bundle (`beer.scoped.min.css` and `beer.min.js`) on the same page as the loader.

The demo's `wwwroot/modules.html` is a form built that way, and the storybook shows it as the [Modules story](iframe.html?id=examples-modules--loading&viewMode=story). Its content sits in a `.beer light` root, and the stories project vendors the loader with the matching scoped module files. It asks for three settings modules, the button, field, typography and media elements, and the form helper — which is where `round`, `circle`, `square` and `border` live — so:

| What | Size |
|---|---|
| The scoped module files that page asks for | 24,303 B |
| `beer.loader.js` | 10,429 B |
| All-in-one: `beer.scoped.min.css` + `beer.min.js` | 106,949 B |
| Every scoped module, `.scoped.min.css` and `.min.js` | 111,680 B |

The last row is the caveat: loading everything is larger than the bundled scoped build, so modules only pay off for a page that needs a few elements. **The all-in-one bundle stays the default** — link the bundled `beer.scoped.min.css` and load `beer.min.js`, as the demo's `iframe.html` does from `_content/BeerCss.Blazor/beer/`. Reach for the loader when a page needs a small subset.

`media.scoped.min.css` sizes `<img>`, `<svg>` and `<video>` elements through the `tiny`–`extra`, `responsive` and `empty-state` classes. `<Image>` covers the `img` half of that, below, while `<svg>` and `<video>` have no wrapper type, so those are written as plain markup in your own components. Its `round`, `circle` and `square` modifiers only take effect with the form helper loaded, which is where those border-radius rules are. The [Media story](iframe.html?id=examples-media--elements&viewMode=story) renders those plain elements on their own canvas, so the visual suite covers them.

`libman.json` in the stories project lists exactly those scoped module files plus `beer.loader.js`. A module added to the query string needs its `*.scoped.min.css` file (and `.min.js` if the loader has JS for it) added there too. The scoped module files are published beside the unscoped ones in `beercss@5.0.3`'s `dist/cdn/`. The margin module is published under `helpers/`, not `elements/` — `elements/margin.min.css` is a 404 — and is part of the all-in-one bundle, so the demo does not vendor it separately.

## Icons

`Icon` renders the Material Symbols ligature you put inside it, optionally filled or sized:

```razor
<Icon>home</Icon>
<Icon Fill Size="Size.Large">home</Icon>
```

Icons from another font, such as Font Awesome, are given by class instead — the class has to land on the `i`, so the ligature inside is only a fallback:

```razor
<Icon class="fa-solid fa-user">person</Icon>
```

A `Badge` goes inside the icon and takes the corner, which needs `position: relative` on the icon:

```razor
<Icon style="position: relative">
    notifications
    <Badge>3</Badge>
</Icon>
```

A mark no ligature draws — a brand mark — is given as its SVG outline in `Path`, and the icon draws it in
an `svg` beside the content the icon holds. That content is where a `Badge` sits, so an outlined mark can
carry a badge as a ligature icon can. The component writes the outline twice: as the path's `d` attribute
and as the CSS `d` property in its `style`. The scoped BeerCSS build opens with
`:is(.beer, beer-css) * { all: revert }`, and `all` resets the property the attribute maps to, so the
attribute alone leaves the shape empty. Write the outline once and it draws:

```razor
<Icon Path="GitHubMark" />

@code {
    private const string GitHubMark = "M12,2A10,10 0 0,0 2,12…";
}
```

`ViewBox` is the coordinate system the outline is drawn in. It defaults to the 24 × 24 square BeerCSS's own
icons use.

A mark in a link styled as a button — beercss.com's own shape for its GitHub mark — is a `Button` with
`Href`. That renders an `a` carrying the button classes instead of a `button`, and every other anchor
attribute passes through:

```razor
<Button Transparent Circle Href="https://github.com/beercss/beercss" aria-label="GitHub">
    <Icon Path="GitHubMark" />
</Button>
```

## Images

`Image` renders the `img` element with BeerCSS's media classes:

```razor
<Image Src="logo.png" Alt="BeerCSS" MaxInlineSize="32rem" />
<Image Src="avatar.png" Alt="Ada" Size="Size.Large" Circle />
<Image Src="photo.jpg" Alt="A beer" Responsive Size="Size.Medium" Round />
```

`Size` is the box the image is cropped into — `tiny` 2rem, `small` 2.5rem, `medium` 3rem, `large` 3.5rem and `extra` 4rem — and left unset it adds no class, so the image keeps the size of its file. `Responsive` fills the container's width with the height `Size` names, `EmptyState` is BeerCSS's 24rem placeholder width, and `Round`, `Circle`, `Square` and `TopRound` are the corner classes. `MaxInlineSize` fits the image to its container and caps the width while keeping the file's aspect ratio, which is the one sizing the media module has no class for.

Everything else — `id`, `loading`, `class` — passes through to the `img`, which is how the home page's logo keeps the site's `active` state class.
