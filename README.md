# BeerCss.Blazor

A Blazor wrapper for [BeerCSS](https://www.beercss.com/), the Material Design CSS library.

Source is available on [GitHub](https://github.com/dibble-james/beercss-blazor).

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

## Modules

BeerCSS 5.0.3 can load only the modules a page uses through `beer.loader.js`. The package ships only the all-in-one scoped bundle, so vendor the loader and module files from `beercss@5.0.3`. Add `&scoped=true` so the loader fetches the `*.scoped.min.css` files, and put the page content inside a `.beer` root (or `<beer-css>`):

```html
<script type="module" src="beer/dist/cdn/beer.loader.js?settings=global,light,reset&elements=button,field,typography,media&helpers=form&scoped=true"></script>
```

```html
<div class="beer light">
    <!-- page content -->
</div>
```

Do not load the all-in-one bundle (`beer.scoped.min.css` and `beer.min.js`) on the same page as the loader. See [Getting started](https://dibble-james.github.io/beercss-blazor/?path=/custom/getting-started) for the full modules example and file sizes.

## Documentation

The storybook is the documentation: <https://dibble-james.github.io/beercss-blazor/>.

- [Getting started](https://dibble-james.github.io/beercss-blazor/?path=/custom/getting-started): installation, BeerCSS version, modules, icons and images.
- [Theming guide](https://dibble-james.github.io/beercss-blazor/?path=/custom/theming-guide): modes, palettes and `prefers-color-scheme`.
- [Helper classes](https://dibble-james.github.io/beercss-blazor/?path=/custom/helper-classes): the shared helper parameters and their rules.
- [Component pages](https://dibble-james.github.io/beercss-blazor/): one playground story per component, with its parameters on the Docs tab.
- [Gallery](https://dibble-james.github.io/beercss-blazor/?path=/story/gallery-app-bars--app-bars): beercss.com's showcase sections, built from the components.

See [the changelog](CHANGELOG.md) for what each release adds.
