# BeerCss.Blazor

Here we have a Blazor wrapper for the amazing [BeerCSS](https://www.beercss.com/) Material UI CSS library.

Source is available on [Github](https://github.com/dibble-james/beercss-blazor)

## Installation
Grab the package from Nuget [![NuGet Version](https://img.shields.io/nuget/v/BeerCss.Blazor)](https://www.nuget.org/packages/BeerCss.Blazor)

Install the BeerCss CSS & Javascript files into your app in your favourite style (CDN, libman etc...)

Soak your app with beer (AKA add the namespace your your `_Imports.razor` and the root component to your `_MainLayout.razor`)

```razor
@using BeerCss.Blazor.Components
@using BeerCss.Blazor.Common
```

```razor
@inherits LayoutComponentBase
<Beer>
    @Body
</Beer>
```

Check out [the docs](https://dibble-james.github.io/beercss-blazor/) for the available components, and [the changelog](CHANGELOG.md) for what each release adds.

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

The demo's [`modules.html`](BeerCss.Blazor.Stories/wwwroot/modules.html) is a form built that way, and the storybook shows it as the `Modules` story. It asks for three settings modules, the button, field, typography and media elements, and the form helper — which is where `round`, `circle`, `square` and `border` live — so:

| What | Size |
|---|---|
| The 9 module files that page asks for | 23,876 B |
| `beer.loader.js` | 10,429 B |
| All-in-one: `beer.scoped.min.css` + `beer.min.js` | 106,949 B |
| Every module, `.min.css` and `.min.js` | 110,356 B |

The last row is the caveat: loading everything is larger than the bundle, so modules only pay off for a page that needs a few elements. **The all-in-one bundle stays the default** — link `beer.scoped.min.css` and load `beer.min.js`, as the demo's `iframe.html` does. Reach for the loader when a page needs a small subset.

`media.min.css` sizes `<img>`, `<svg>` and `<video>` elements through the `tiny`–`extra`, `responsive` and `empty-state` classes. `<Image>` covers the `img` half of that, below, while `<svg>` and `<video>` have no wrapper type, so those are written as plain markup in your own components. Its `round`, `circle` and `square` modifiers only take effect with the form helper loaded, which is where those border-radius rules are. The `Media` story renders those plain elements on their own canvas, so the visual suite covers them.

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

## Modes and theming

`<Beer>` takes a palette and says which variant of it to render:

```razor
<Beer Mode="BeerMode.Dark">
    @Body
</Beer>
```

`Mode` defaults to `Light`. The component renders `light` or `dark` on its root element, paints the page
background from the palette and writes the matching `color-scheme`, so the page scrollbar and the native
controls Blazor does not draw follow the mode too.

A `BeerTheme` is one palette, not a mode. For a branded dark mode, supply both; leaving `DarkTheme` out
falls back to the built-in `BeerTheme.Dark`, so `Mode="Dark"` alone always renders something coherent:

```razor
<Beer Mode="_mode" Theme="Brand.Light" DarkTheme="Brand.Dark">
    @Body
</Beer>
```

### Following the operating system

There is no automatic mode, on purpose. BeerCSS's dark mode is the `dark` class, and the stylesheet it
ships has no `prefers-color-scheme` rules at all — supporting them here would mean reimplementing
them. Read the preference yourself and set `Mode`:

```razor
@inject IJSRuntime JS

<Beer Mode="_mode">@Body</Beer>

@code {
    private BeerMode _mode = BeerMode.Light;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;

        var dark = await JS.InvokeAsync<bool>(
            "matchMedia", "(prefers-color-scheme: dark)");

        _mode = dark ? BeerMode.Dark : BeerMode.Light;
        StateHasChanged();
    }
}
```

`matchMedia` above is the browser's own call, so a one-line wrapper that invokes
`window.matchMedia(media).matches` is enough; rerender when you want to react to the preference
changing.

## Components

### Helper classes

The helper parameters share one contract. Each family is an interface in `BeerCss.Blazor.Common` —
`IHaveColor`, `IHaveTextColor`, `IHaveElevation`, `IHaveRounding`, `IHaveSize`, `IHaveSpacing`,
`IHaveMarginSize`, `IHaveHeightSize`, `IHavePaletteColor` — and a component lists the ones it takes on
its `.razor.cs`
partial. A source generator supplies the named `[Parameter]`, its doc and its class, so the helper is
typed, checked at compile time and visible to IntelliSense. A component that does not list the
interface does not take the helper.

Three rules hold for every family:

- **The root element.** The class joins the component's own classes on its root element, beside a
  caller's `class`. `Snackbar`, `Padding`, `Spacer` and `Divider` gained that merge in 0.4.0; before,
  a `class` on any of them compiled but did not render. A field is different: Blazor's `InputBase`
  writes the component's attributes on the inner `input` too, so a field keeps its merged class on
  its own element and leaves `class` out of the attributes the `input` gets. Every other attribute
  still reaches the `input`. `Slider` puts the class on its `label`, where `slider` sits; every other
  field puts it on its `div`.
- **A default adds no class.** `Color.Default`, `Size.Medium`, `Elevation.NoElevate`,
  `Rounding.Default`, `MarginSize.Default`, `HeightSize.Default` and `PaletteColor.Default` draw
  nothing.
- **The order is fixed, the string is not.** Families join in this order after the component's own
  classes: `TextColor`, `Color`, `Rounding`, `Elevation`, `Size`, `Spacing`, `MarginSize`,
  `HeightSize`, `PaletteColor`. The set of classes is stable; the string in `class` can change between
  releases, so
  do not match on it.

Corner rounding on badges, buttons, cards, chips, list items, menus, navigations, positions and the eight fields is a `Rounding` value — `Round`, `NoRound`, `SmallRound`, `LeftRound`, `RightRound`, the four corner pairs (`LeftTopRound`, `LeftBottomRound`, `RightTopRound`, `RightBottomRound`), `TopRound`, `BottomRound`, `NoRoundLeft`, `NoRoundRight` — from `IHaveRounding`, and `Rounding.Default` adds no class. The older `Round` bool is gone: `Rounding="Round"` is the only spelling.

Elevation on buttons, chips, menus and toolbars is an `Elevation` value — `SmallElevate`, `MediumElevate`, `LargeElevate` — from `IHaveElevation`, and `Elevation.NoElevate` adds no class.

Size on buttons, chips, icons, menus, navigations and the nine inputs is a `Size` value — `Tiny`, `Small`, `Medium`, `Large`, `Extra` — from `IHaveSize`, and `Size.Medium` adds no class except where the base element has its own size, as on `Image` and `Shape`. `Slider` defaults to `Size.Tiny`, so it stays the thin 1rem track; `Slider.Medium` adds the `medium` class for its 2.5rem track, which the size helper cannot name. A chip's base size is the 2rem small one, so `Chip.Medium` adds the `medium` class the size helper cannot name, `Chip.Circle` adds `circle` for the round icon chip, and `Chip.Direction` is an `Orientation` whose `Vertical` adds `vertical` for an icon over the label.

`TextColor` on badges, icons, positions and progress bars is a `TextColor` value — `Black`, `White`,
`Primary`, `Secondary`, `Tertiary`, `Error`, `InversePrimary` — from `IHaveTextColor`, and `TextColor.Default` adds no class. It also names the nineteen palette hues, `Amber` through `Yellow`, which paint the hue's text class: `TextColor.LightGreen` renders `light-green-text`. That is how BeerCSS's own galleries tint an icon or a progress bar, so those colours are values and not raw classes.

`Badge` also takes `Color` and `TextColor`, so a badge is `primary` or `primary-container` without a raw class, and a border badge is `primary-border` with `primary-text`. Its `Position` is a `BadgePosition`: `Default` adds no class, `Top` (the default), `Bottom`, `Left` and `Right` add their side, and the four corners (`TopLeft`, `TopRight`, `BottomLeft`, `BottomRight`) write both side classes, such as `bottom left`. `Position` takes `Row` for a row of children, `Right` to pin the box to the inline-end edge beside its `Left` level, and `Shadow` from `ShadowSide` — `Top`, `Bottom`, `Left` or `Right` — for BeerCSS's gradient shadow helpers; all add no class by default. `Toolbar` takes `Color` and `Elevation`, `Fill` for the filled bar, and `Min` to shrink the bar to its content: `Color="Color.PrimaryContainer"` with `Fill` is BeerCSS's coloured toolbar, and `Min` is its `min` class, and `Direction` is an `Orientation` whose `Vertical` adds `vertical` to stack its controls. `Stepper` takes `Fill`, which passes BeerCSS's `fill` to each step's `StepperButton`; `StepperButton` also takes `Fill` directly. Both default off. `Tooltip` takes `Round` for the text chip, `chip round`, instead of the default `chip circle`, and `Wrapped` for a button and tooltip that sit side by side inside a `div`, as the wrapped and rich tooltips do. Both default off. `Navigation` takes `Color`, `Size`, `Spacing` and `Rounding`, and its `Fill`, `Border`, `Tabbed`, `Group`, `Toolbar`, `Connected`, `Split`, `Horizontal`, `NoWrap`, `Max` and `Left`, `Right`, `Top`, `Bottom` flags add BeerCSS's matching classes; `Vertical` stacks its items in a column. `Expansion` takes `Border` for BeerCSS's `border`. `Progress` takes `TextColor` and `Max`, and `Tabs` takes `Min` and `Max` for the strip that shrinks to its links or spans its container, `Align` from `HorizontalPosition` (`Left`, `Center` and `Right` add `left-align`, `center-align` or `right-align`, and unset spreads its links), and `Direction` from `Orientation` (`Vertical` adds `vertical` to each link). `Table` takes `Fixed` to hold the first row's column widths and `Align` from `HorizontalPosition` (`Center` adds `center-align`, `Right` adds `right-align`, `Left` adds nothing). `TableCell.Min` and `TableHeader.Min` add BeerCSS's `min` to a body cell or a header and footer cell. `ScrollCssClass` is its class hook for the `div.scroll` wrapper that `Scroll` renders. `Tab` takes `Align` from `HorizontalPosition` (`Left`, `Center` and `Right` add `left`, `center` or `right` to its page, and unset adds nothing). `SelectField` takes `NoArrow` to leave off its `arrow_drop_down` icon, and `Slider` takes `NoField` to render the bare slider label without the field wrapper. All default off.

`SideContent` takes `Height` from `IHaveHeightSize` and `SmallWidth` for BeerCSS's `small-width`, beside its own `Padding` and `Direction`; all default to no class. `Spacer` takes `Max` for BeerCSS's `max` in a flex row, and optional `ChildContent` to wrap content inside it; pass `Spacing="Space.Default"` with it to leave out the spacer's default `no-space`. `Button` takes `Direction` from `Orientation` (`Vertical` adds `vertical` for an icon over its label), and `Button` and `ListItem` take `Active` for BeerCSS's `active` state class. `ListItem` takes `Rounding` from `IHaveRounding`. All default off.

`Paragraph` wraps a `p` with BeerCSS's typography helpers: the formatting flags `Italic`, `Bold`, `Underline`, `Overline`, `Upper`, `Lower` and `Capitalize`; `Size` from a `TextSize` value — `Default`, `Small`, `Medium`, `Large` — which emits `small-text`, `medium-text` and `large-text`; and `LineHeight` from a `LineHeight` value — `Default`, `NoLine`, `Tiny`, `Small`, `Medium`, `Large`, `Extra` — which emits `no-line` through `extra-line`. Every default adds no class. Headings also take `Large` for BeerCSS's `large` scale variant, beside `Small`.

Spacing on grids, lists, navigations, spacers and tables is a `Space` value — `Default`, `Small`, `None`, `Medium`, `Large` — from `IHaveSpacing`. `Default` adds no class. `Grid` and `Table` default to `Small`, `List` and `Spacer` to `None`, and `Navigation` to `Default`, which keeps its own gap. `Grid` calls its parameter `Spacing`; `Tooltip` and `Divider` keep their own, because a tooltip's spacing class belongs to its popup and a divider's sizes are `hr` rules.

`Margin` takes a `MarginSize` value — `Default`, `None`, `Tiny`, `Small`, `Large` — from `IHaveMarginSize`, and `Align` takes a `HeightSize` value — `Default`, `Small`, `Medium`, `Large` — from `IHaveHeightSize`. Both defaults add no class.

`Palette` takes a `PaletteColor` value — one of BeerCSS's nineteen palette hues in ten shades each, `Amber1` through `Yellow10`, and each plain hue class plus `Black` and `White` — from `IHavePaletteColor`, and `PaletteColor.Default` adds no class. The value is the stylesheet's own class name: `Palette="PaletteColor.Yellow4"` renders `yellow4`, `Palette="PaletteColor.BlueGrey10"` renders `blue-grey10` and `Palette="PaletteColor.Red"` renders `red`. Every value has a rule, and the enum is the whole list, so the parameter cannot name a class BeerCSS does not define. `Button`, `Card`, `Chip`, `Menu`, `Padding`, `Snackbar`, `Split`, `StepperButton` and `Align` take it. Palette colours are the tonal shades beside the theme colours, not a replacement for them: `Color` paints the theme's own `primary` and its containers, `Palette` paints a shade the theme does not name.

`Color` also names BeerCSS's four tonal container colours — `PrimaryContainer`, `SecondaryContainer`, `TertiaryContainer` and `ErrorContainer` — the four border colours (`PrimaryBorder`, `SecondaryBorder`, `TertiaryBorder` and `ErrorBorder`) that emit `primary-border` and its siblings, beside the four fills, the neutral surfaces (`SurfaceDim`, `SurfaceBright`, `SurfaceVariant`, `Surface`, `Background` and the five `SurfaceContainer` steps), `InverseSurface` and `InversePrimary`, so a container, border, neutral or inverse colour is a value and not a raw class. `Padding` takes `Color`, `TextColor` and `Rounding` from their families, so a panel that is padding, a colour and a corner radius is one component instead of a hand-written `div`.

`Align` also takes `BlockSize` and `Margin`, which write a CSS length where no class exists. `BlockSize` sets `block-size` and `Margin` sets the `margin` shorthand, so `BlockSize="100vh"` with `Margin="-6rem 0 0 0"` is a one-viewport band pulled up by 6rem — a size the three height helpers stop short of, and an offset the margin classes have no negative form for. Both are left out when unset, and a caller's own `style` merges beside them rather than being dropped.

### App bars

`AppBar` is the top app bar by default — `<header class="primary-container"><nav>` — and the bottom app
bar when `Position` is `AppBarPosition.Bottom`, which renders the same bar, with the same `Headline`,
`BackUri` and `IconUri`, on the page's `<footer>`:

```razor
<AppBar Position="AppBarPosition.Bottom" Headline="MyApp" IconUri="/favicon.png" />
```

`BackUri` and `IconUri` can be given together: the back button takes the left of the bar, `Headline` is
a title left-aligned after it, and `IconUri` is the bar's mark — the logo is centred in the bar on both
axes, out of the row of controls, so neither the button nor the title can push it off centre.

Only the element changes. BeerCSS gives `header` and `footer` their own rows in the page grid, with
`footer` below `main` and a taller minimum height, so the placement is the element rather than a class
the component could add. The bottom navigation is a different thing: it is `<NavBar>`'s `nav.bottom`,
the row below the footer.

`Floating` renders the other shell BeerCSS gives a page: a fixed `header` that lies over the content,
with the caller's own bar inside its `margin` wrapper. `Transparent`, `CenterAlign` and `Min` add the
three modifiers beercss.com's header carries:

```razor
<AppBar Floating Transparent CenterAlign Min>
    <Toolbar Min Color="Color.Primary" Elevation="Elevation.SmallElevate">…</Toolbar>
</AppBar>
```

This bar is the caller's, so the app bar's own parameters do not apply in this mode: `Headline`,
`BackUri` and `IconUri` build the page's nav, and `Position` chooses its `header` or `footer` region.
A floating bar always renders the `header`, with no `primary-container` fill.

A non-floating bar also accepts its own `ChildContent`, which replaces the built-in nav and renders
directly inside the `header` or `footer` — a bar with several buttons, or a heading under the nav.
`Color` comes from `IHaveColor` and `Fill` adds BeerCSS's `fill`; a custom bar starts with no colour
class, while the built-in bar keeps its `primary-container` unless `Fill` or `Color` replaces it.

`Padding` takes `Small` for BeerCSS's `small-padding` and `Large` for `large-padding` instead of
`padding`, `BackgroundImage` for a centred cover background, and headings take `Max` for BeerCSS's
`max`. All default to off, so existing markup stays the same. `Image` takes `Rounding` for the side
corner classes and `SmallWidth`/`SmallHeight` for the sizing helpers.

### Nav bars

`NavBar` is both navigations BeerCSS builds from one component: the rail the page grid sets beside
`main` — `nav.m.l.left`, with a header whose button expands it — and the mobile bar below it,
`nav.s.bottom`. `ChildContent` is the rail's items, and the bar shows them too unless `BottomContent`
gives it a list of its own, which is how beercss.com's home page has an index of sections above and
five destinations below:

```razor
<NavBar Scroll Expanded Header="_railHeader">
    <ChildContent>
        <a href="#buttons"><i>widgets</i><span>Buttons</span></a>
    </ChildContent>
    <BottomContent>
        <a href="#begin"><i>home</i><span>Install</span></a>
    </BottomContent>
</NavBar>
```

`Expanded` starts the rail at BeerCSS's `max` — the wide rail with its labels — instead of the `min`
the header's button expands it from, and `Scroll` keeps an index taller than the viewport inside it.
Both are the rail's alone: the bar has one shape. Unmatched attributes land on the rail, which is
where a page's `id` belongs.

### Shape

`Shape` adds its class by rewriting the one literal element you put inside it:

```razor
<Shape ShapeType="@ShapeTypes.Puffy" Size="Size.Medium"><div></div></Shape>
```

`Size` is nullable: unset adds no size class (the bare 3.5rem shape), while `Small`, `Medium`, `Large` and `Extra` add their matching classes, including `medium` for the 4.5rem shape. `Transparent`, `Max`, `SmallWidth`, `SmallHeight` and `MediumSpace` add their matching classes; all default off.

The element has to arrive as markup, because there is nothing else to rewrite: a child component is a
frame with no markup of its own, and an element built with `OpenElement` is element frames rather than
markup. Both throw an `InvalidOperationException` naming the component and the class it wanted, as does
plain text; a fragment built with `AddMarkupContent` works. The class goes on the first top-level element,
so keep exactly one in there; put the class on the element yourself when you cannot:

```razor
<div class="medium shape puffy"></div>
```

`Shape` is the only component that rewrites its child. `Wave` and `Ripple` are parameters on `Button` and
`Chip` — `Wave`, `WaveSpeed`, `Ripple`, `RippleSpeed` — and a class on anything else: `<a class="wave">`.

### Fieldsets

`Fieldset` groups fields inside a native `fieldset`, with a `legend` when `Legend` is supplied and
none when it is not:

```razor
<Fieldset Legend="Contact details">
    <TextField @bind-Value="_first" Label="First name" />
    <TextField @bind-Value="_last" Label="Last name" />
</Fieldset>
```

BeerCSS styles the two elements and nothing else: its summary lists no helper for `fieldset` or
`legend`, and the 5.0.3 stylesheet only gives the fieldset its border, padding and rounding, pulls
the legend into that border and drops the top margin of the element after it. So `Fieldset` adds no
class, and there is no `Disabled` or `HelpText` parameter — neither has a rule, and a `disabled`
attribute is native HTML that disables the controls inside the fieldset. Attach `class` or
`disabled` in the markup, where both reach the element.

### Date fields

`DateField` is the field around the `input` that `InputDate<TValue>` builds, so it renders all four
`InputDateType` values: `Date` (`type="date"`, the default), `DateTimeLocal`
(`type="datetime-local"`), `Month` (`type="month"`) and `Time` (`type="time"`). The label, help
text, prefix, suffix and validation output are the ones every other field gets:

```razor
<DateField TValue="TimeOnly" Type="InputDateType.Time" @bind-Value="_start" Label="Start" />
```

`TValue` is one of the types `InputDate<TValue>` accepts — `DateTime`, `DateTimeOffset`,
`DateOnly`, `TimeOnly` — or a nullable form of one of them. `TimeSpan` is not one of them, and the
field throws for it: a time input binds to a `TimeOnly`.

### Colour fields

`ColorField` binds a hex colour string to BeerCSS's colour field:

```razor
<ColorField @bind-Value="_brand" Label="Brand colour" HelpText="Any hex value." />
```

A BeerCSS colour field is two inputs, and the component renders both: the `input type="color"` that
opens the picker, and the read-only text input after it that shows the value. The 5.0.3 stylesheet
hides the colour input — `opacity: 0`, stretched across the field — so the field itself is the click
target and the native swatch is never drawn, and `beer.js` copies the chosen value into that text
input. Leave the second one out and the field shows nothing at all. The label, help text, prefix,
suffix, size, rounding and validation output are the ones every other field gets, and `Disabled`
sets `disabled`, which is what dims the field.

### Menus

`Menu` is the button with its `menu` popup, the items given as `MenuItems` — a `LinkMenuItem` navigates,
an `ActionMenuItem` runs its delegate:

```razor
<Menu Active PopupRoom="12rem" MenuItems="_items">
    <span>Menu</span>
</Menu>
```

BeerCSS positions the popup absolutely, so an open one is drawn outside the button's box, over whatever
follows it. `PopupRoom` leaves that room in the flow — a `margin-block-end` below the button, or a
`margin-block-start` when `Vertical` is `Top`, the side the popup opens towards — and is only written
while the menu is `Active`, because a closed popup takes no space. It takes any CSS length, since how
tall the popup is depends on how many items it holds. `Active` itself is BeerCSS's `active` class, the
state `beer.js` toggles on click, so a menu can be open before anyone has clicked it; a menu with
neither renders closed and reserves nothing.

A menu whose popup is not a list of `MenuItem`s takes `MenuContent`, which replaces `MenuItems`.
`Unstyled` drops the trigger's `button` class, `PopupColor` paints the popup without painting the
trigger, `Rounding` rounds the trigger, `Min` adds the docked popup size, and `NoWrap` controls the popup's width and defaults on.
A menu nested inside another menu's content uses `Nested`, which renders only the popup and takes
the same popup parameters, including `PopupColor`.

### Dialogs

`DialogProvider` holds the dialogs. `Default` and `Modal` take `Title`, `Content` and an optional
`Nav`; `Modal` is the modal dialog, and both take `FullScreen` for BeerCSS's `max`. `Sheet` takes a
`Direction`, and `RawContent` lets a dialog's own heading, body and action nav sit directly inside
the dialog without the provider's wrapping `div`. `OverlayBlur` adds `blur` to the shared overlay,
`NavNoSpace` keeps the action buttons beside each other with `no-space`, and `TitleNoSpace` drops
the provider's spacing class from the title.

`Button.Link` adds BeerCSS's `link` style, and `ListItem` wraps a list row with `Wave`,
`Rounding` and `Active` for the site's `wave round` drawer rows and selected menu row.

### Snackbars

`Snackbar.Top` adds BeerCSS's `top` position, which moves the snackbar to the top of the screen.
`Snackbar.OnClose` runs once after the timeout, a click or `Close` finishes closing it, so a caller
can mount a fresh snackbar the next time it is shown. Its default is unchanged.

### Coverage

The checklist below is checked against the `Pages/Home` story in the storybook. It rebuilds
[beercss.com](https://www.beercss.com) from components, following the site's section order: the
site's chrome (navigation rail, mobile bar and floating toolbar pill), hero, navigations, buttons,
FABs and split buttons, badges, cards, checkboxes, chips, lists and expansions, directions,
layouts, media, pages, progress, radios, responsive helpers, scrolls, search, selects, shapes,
sliders, spaces, steppers, switches, tables, tabs, textareas, tooltips, fieldsets and fields, menu,
the three dialogs, the snackbars, typography, colours, containers, grid and the two app bars — so anything the page needs that the wrappers cannot express shows up as hand-written
BeerCSS markup in that story, each case listed in the gallery README.

The page follows the live markup. The hero is an `Align` with `TextColor.Black`, and the logo's
`medium-height` wrapper is an `Align` with `Height="HeightSize.Medium"`, so neither the hero's
text colour and alignment nor the logo's height is hand-written. The site's yellow band is the hero
itself: `Palette="PaletteColor.Yellow4"`, with `BlockSize="100vh"` and `Margin="-6rem 0 0 0"` for the size
and offset of the empty `absolute` band the site paints behind it, kept on the hero so the section
stays in the flow. The rail
and the mobile bar are one `NavBar`: the rail carries this page's own index of its sections, and the bar
the site's five destinations (Install, Explore, Top, Bottom and Code). Its header's Get started control
is a `Button` with `Unstyled`, `Square` and `Rounding="Round"`, which is the site's chip: the shape
helpers without the `button` class. The page's top bar is an `AppBar` with `Floating`, `Transparent`,
`CenterAlign` and `Min` — the site's fixed header — holding the `Toolbar` pill as its child. The headings are
`H2` and `H3` with the site's `Scale` and `Alignment` (`h5`/`h6` and `middle-align`/`center-align`),
not raw elements, and the Github line is a `Link`, not a hand-written `class="link"`. The logo is an
`Image` whose `MaxInlineSize="32rem"` is the width beercss.com's own stylesheet gives it, so the story
carries no inline size; it passes `active` through as the site does. The open menu's popup room is
`PopupRoom`, so the section needs no padded wrapper. The rest of the page is components too, including
the inputs the fieldsets do not cover — `Checkbox`, `Radio`, `SelectField`, `Slider`, `Switch` and
`TextArea` — the `Modal` and `Sheet` beside the default dialog, and the colour and container
sections.

The only hand-written BeerCSS left in `HomeDemo` itself is `active` on the logo, the site's state
class, and the raw `dialog`, `header` and `nav` elements of the Colors and Explore dialogs. The hero's yellow band is `Align.Palette`, its size and offset are `Align.BlockSize` and
`Align.Margin`, and the top bar is `AppBar.Floating` holding a `Toolbar` with `Color`, `Elevation`
and `Min`. The generated gallery stories use `Spacer.Max` with `Spacing="Space.Default"`,
`Button.Active` and `ListItem.Active`, and keep only the exceptions listed in the
[gallery README](BeerCss.Blazor.Stories/Stories/HomeGalleries/README.md): `span.max` in the drawer,
`div.wrap` in Typography, `active` on the picked toolbar anchor, raw video and SVG cells, the
layout card and blur/shadow hooks, grouped field rows, responsive breakpoint hooks, raw search and
slider markup, and `Table.ScrollCssClass` on the scrolling table. The new gallery wrappers take
`Checkbox.Size`/`Icon`, `Radio.Size`/`Icon`, `Image.Rounding`/`SmallWidth`/`SmallHeight`,
`Padding.Large`/`BackgroundImage`, `Page` id/class attributes, `Slider.Inset`/`IndicatorBottom`/`Medium`,
`Position.Color` and `Shape.Size`/`Transparent`/`Max`/`SmallWidth`/`SmallHeight`/`MediumSpace`, so those
classes come from wrappers and the gallery state needs only the documented exceptions. The colour swatches are `Padding` components
with `Color`, `TextColor` and `Rounding`, so `primary-container` and `primary-text` are values
there, not classes.
The pill's GitHub mark is an `Icon` with a `Path` inside a `Button` with `Href`, so the shape is written
once and the story holds no hand-written `svg`, `path` or `style`. The Media story's
triangle is still an inline `svg`, because that story renders the media module's own elements rather
than icons, and it carries its outline the same way. The pill's mode
button shows the icon without switching anything: the canvas takes its mode from the URL.

- [x] Align
- [x] Appbar
  - [x] Top
  - [x] Bottom
- [x] Badge
- [x] Buttons
  - [x] FAB
  - [x] Standard
  - [x] Group
  - [x] Split
- [x] Card
- [x] Chip
- [x] Dialogs
- [x] Divider
- [x] Expansion
- [x] Fieldset
- [x] Grid
  - [x] Column
- [x] Icon
- [x] Image
- [x] Inputs
  - [x] Checkbox
  - [x] ColorField
  - [x] DateField
  - [x] Radio
- [x] Link
- [x] List
- [x] Margin
- [x] Menu
- [x] NavBar
- [x] Navigation
- [x] Overlay
- [x] Padding
- [x] Page
- [x] Position
- [x] Progress
- [x] Row
- [x] Scroll
- [x] Shapes
  - [x] Shape components
- [x] SideContent
- [x] Snackbar
- [x] Spacer
- [x] Stepper
- [x] Table
- [x] Tabs
- [x] Toolbar
- [x] Tooltip
- [x] Typography
  - [x] Heading
  - [x] H1–H6
  - [x] Paragraph
- [x] Waves
  - [x] Wave components

### Home gallery stories

The showcase sections of beercss.com's home page are built once, inside the story that shows them,
and the home page renders a copy of that story's template. The convention and its limits are in
[Stories/HomeGalleries/README.md](BeerCss.Blazor.Stories/Stories/HomeGalleries/README.md).
