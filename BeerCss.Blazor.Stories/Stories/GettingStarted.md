---
$attribute: CustomPage("Getting started")
---

# Getting started

## Installation

Grab the package from NuGet [![NuGet Version](https://img.shields.io/nuget/v/BeerCss.Blazor)](https://www.nuget.org/packages/BeerCss.Blazor).

Install the BeerCSS CSS and JavaScript files into your app in your favourite way (CDN, libman and so on).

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

The wrapper targets **BeerCSS 5.0.3**, the version the demo vendors under `wwwroot/beer/dist/cdn`. Use the 5.0.3 assets: the `Rounding` side values (`NoRoundLeft`, `NoRoundRight`) rely on the order v5 emits its rounding classes in.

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

BeerCSS 5.0.3 can load only the modules a page uses. `beer.loader.js` fetches the modules named in its own query string, from the folders next to itself:

```html
<script type="module" src="beer/dist/cdn/beer.loader.js?settings=global,light,reset&elements=button,field,typography,media&helpers=form"></script>
```

The demo's `wwwroot/modules.html` is a form built that way, and the storybook shows it as the [Modules story](iframe.html?id=examples-modules--loading&viewMode=story). It asks for three settings modules, the button, field, typography and media elements, and the form helper — which is where `round`, `circle`, `square` and `border` live — so:

| What | Size |
|---|---|
| The 9 module files that page asks for | 23,876 B |
| `beer.loader.js` | 10,429 B |
| All-in-one: `beer.scoped.min.css` + `beer.min.js` | 106,949 B |
| Every module, `.min.css` and `.min.js` | 110,356 B |

The last row is the caveat: loading everything is larger than the bundle, so modules only pay off for a page that needs a few elements. **The all-in-one bundle stays the default** — link `beer.scoped.min.css` and load `beer.min.js`, as the demo's `iframe.html` does. Reach for the loader when a page needs a small subset.

`media.min.css` sizes `<img>`, `<svg>` and `<video>` elements through the `tiny`–`extra`, `responsive` and `empty-state` classes. `<Image>` covers the `img` half of that, below, while `<svg>` and `<video>` have no wrapper type, so those are written as plain markup in your own components. Its `round`, `circle` and `square` modifiers only take effect with the form helper loaded, which is where those border-radius rules are. The [Media story](iframe.html?id=examples-media--elements&viewMode=story) renders those plain elements on their own canvas, so the visual suite covers them.

`libman.json` vendors those nine files plus `helpers/margin.min.css`, which `<Margin>` needs, so a module added to the query string needs its files added there too. The margin module is published under `helpers/`, not `elements/` — `elements/margin.min.css` is a 404.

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
