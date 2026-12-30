# Changelog

Additive releases, apart from the removals listed under 0.4.0: nothing else is removed or renamed between
minor versions, and existing shorthand parameters keep working.

## 0.5.0 — 2026-12-28

Pinned BeerCSS 5.0.3 scoped assets in the package, with `<Beer>` loading them by default, a scoped-only setup and updated docs.

### BeerCSS assets

- **Bundled scoped build.** `BeerCss.Blazor` now ships `beer.scoped.min.css`, `beer.min.js`, the 38 SVG masks and `material-symbols-outlined.woff2` from npm `beercss@5.0.3` as Razor Class Library static web assets under `_content/BeerCss.Blazor/beer/`. The outlined icon font is bundled; the rounded, sharp and subset faces still fall back to the pinned jsDelivr URLs. `<Beer>` loads the bundled copy by default: it adds the stylesheet to the page head with `<HeadContent>` in its own CSS layer and imports `beer.min.js` from a JS file next to the component after the first render. `AutoLoad` is `true` by default; set it to `false` when the host page loads the files itself. Pages rendered without Blazor interactivity get the stylesheet but not the script.
- **Scoped only.** The docs now say plainly that the unscoped BeerCSS build is not supported, because `<Beer>` renders the `.beer` root the scoped selectors target, and warn hosts not to load the bundled copy and an external copy together.
- **External CDN and libman.** README and Getting started show the jsDelivr URLs pinned to `beercss@5.0.3` with SHA-384 SRI hashes, and a `libman.json` example that restores the scoped files; both set `AutoLoad="false"` on `<Beer>` so the bundled copy is not loaded.
- **Notice.** The BeerCSS MIT notice sits in `BeerCss.Blazor/wwwroot/beer/LICENSE` and ships in the NuGet package under `staticwebassets/beer/LICENSE`; the project `LICENSE` is unchanged.

### BeerCSS script

- **No shared DOM writes.** `TextField`, `NumberField`, `DateField`, `SearchField` (both inputs) and `TextArea` render `placeholder=" "` by default: `TextField`, `NumberField`, `DateField` and `TextArea` keep a caller's placeholder or use `" "` for an empty one, and `SearchField` does the same on both inputs. `beer.min.js` leaves the attribute alone. The `FileField` and `ColorField` mirror inputs no longer render `value`; the script fills them. `FileField.FileName` is still set by the change handler and is not rendered.
- **Docs and notes.** New "BeerCSS script and Blazor" docs page with the ownership table and accepted limits. Component XML docs note the script-owned elements, and README and Getting started link to the page.
- **Browser checks.** A Playwright behaviour spec pins the consumer-facing rules with the `<Beer>`-loaded `beer.min.js`: `<Beer Mode>` root class, indeterminate `Progress` without `value`, `Slider` track update on user input, the `Button` and `Chip` `.ripple-js` child added on press or Space and removed when its animation ends, and `BeerMode.System`.

### Theming

- **`BeerMode.System`** — `<Beer Mode="BeerMode.System">` follows the operating system's `prefers-color-scheme`, switching between `Theme` and `DarkTheme` (or the built-in `BeerTheme.Dark`) live as the preference changes. The component writes both palettes and a `prefers-color-scheme: dark` media query into the page head, so it works without JavaScript, including on static pages. The root renders the `system` class; `<Beer>` also repeats BeerCSS's dark blur and progress-image rules under the media query so the system dark mode matches explicit `BeerMode.Dark`.
- **`BeerTheme.GetTheme()`** — a second overload takes a `darkTheme`, so `GetTheme(BeerMode.System, brandDark)` can write both palettes of a branded pair. The existing `GetTheme(mode)` signature and its output for `Light` and `Dark` are unchanged; for `System` it falls back to `BeerTheme.Dark`.

## 0.4.0 — 2026-12-21

The helper contract, dark mode, the home page rebuilt from components, and the documented removals.

### The helper contract

`Color`, `TextColor`, `PaletteColor`, `Elevation`, `Rounding`, `Size`, `Spacing`, `MarginSize` and
`HeightSize` are each declared once, on an interface in `BeerCss.Blazor.Common` (`IHaveColor`, `IHaveTextColor`,
`IHaveElevation`, `IHaveRounding`, `IHaveSize`, `IHaveSpacing`, `IHaveMarginSize`,
`IHaveHeightSize`, `IHavePaletteColor`). A component lists the interfaces it takes on its `.razor.cs`
partial, and a
source generator supplies the named `[Parameter]`, its doc and its class. Apart from `Grid.Space`, no
parameter changed its name, values or default, and no component loses a helper it had. A caller's
`class` still merges.

- **Root element.** The class joins the component's own classes on its root element. `Snackbar`,
  `Padding`, `Spacer` and `Divider` gained the merge in this release, so a `class` on any of them now
  renders; before, it compiled and was dropped.
- **Order.** Families join in this order after the component's own classes: `TextColor`, `Color`,
  `Rounding`, `Elevation`, `Size`, `Spacing`, `MarginSize`, `HeightSize`, `PaletteColor`. The set of
  classes is
  unchanged; the order inside `class` can move.
- **Inner `input`.** A field renders Blazor's `InputBase`, which writes the component's attributes on
  the inner `input` as well as on the field. The merged class — the caller's `class` plus the family
  variants — is now kept out of those attributes: `[RootClassOnly]` on the nine fields makes the
  generator write it to a `RootClass` property, and the field's markup puts that on the element that
  carries its own class. Every other attribute still reaches the `input`. `Slider` puts the class on
  its `label`, beside `slider`. The class used to reach the `input` too: before the `Size` and
  `Rounding` helpers the merge was on the field only, and then it was on both.

### Added

- **`Spacing`** — `Grid`, `List`, `Spacer` and `Table` take the spacing helper from `IHaveSpacing`,
  and `Spacing` has `Precedence = 60`, so it joins after `Size`. The parameter keeps its values and
  its default: `List` and `Spacer` keep their hand-written `Spacing = Space.None` and `Table` and
  `Grid` keep the `Space.Small` default, so every component renders the class it did before. `List`
  and `Spacer` now capture a caller's attributes, so a `class` renders on their root element.
  `Tooltip` and `Divider` keep their own: a tooltip's spacing class belongs on its popup `div`, not
  on the button, and a divider's `small`, `medium` and `large` are `hr` rules, not `space` classes.
- **`MarginSize`** — `Margin` takes the margin helper from `IHaveMarginSize`, and `MarginSize` has
  `Precedence = 70`. The parameter keeps its name `Size`, its values and the `MarginSize.Default`
  default, and the default adds no class.
- **`HeightSize`** — `Align` takes the height helper from `IHaveHeightSize`, and `HeightSize` has
  `Precedence = 80`, so it joins after the `TextColor` that `Align` already takes. The parameter keeps
  its name `Height`, its values and the `HeightSize.Default` default, and the default adds no class.
- **`Align.BlockSize` and `Align.Margin`** — two CSS lengths for the one size and the one offset the
  helper classes cannot name: `block-size` and the `margin` shorthand. The height helpers stop at
  36rem and the margin classes have no negative form, so the home page's one-viewport band and its
  6rem upward pull were inline styles in the story. Both are left out when unset, and a caller's
  `style` merges beside them rather than being dropped, the way `Image.MaxInlineSize` already does.
- **`PaletteColor`** — the palette beside the theme colours: nineteen hues in ten shades each,
  `Amber1` through `Yellow10`, one value per class. `Button`, `Card`, `Chip`, `Menu`, `Padding`,
  `Snackbar`, `Split`, `StepperButton` and `Align` take it from `IHavePaletteColor` as `Palette`, and
  `PaletteColor.Default` adds no class. The value is the stylesheet's class name, so
  `Palette="PaletteColor.Yellow4"` renders `yellow4` and `Palette="PaletteColor.BlueGrey10"` renders
  `blue-grey10`. The enum is the whole list, so no value names a class BeerCSS has no rule for; a
  number cast in from outside it renders nothing. It has `Precedence = 90`, so it joins after
  `HeightSize`. The home page's hero band now takes its colour from `Align.Palette` instead of a raw
  `class`, so the story's last raw colour class is gone.
- **`Icon.Path` and `Icon.ViewBox`** — an icon can draw a mark no ligature has: `Path` is the SVG
  outline of one shape, `ViewBox` its coordinate system and 24 × 24 by default. The icon renders the
  `svg` beside the content it holds, which is where a `Badge` sits, so an outlined mark can carry a
  badge too. It writes the outline twice, as the path's `d` attribute and as the CSS `d` property in its
  `style`, because the scoped BeerCSS build opens with `:is(.beer, beer-css) * { all: revert }` and
  `all` resets the property the attribute maps to; the caller writes the outline once. Both are left
  out when unset, so a ligature icon renders what it did. The home page's GitHub mark is an `Icon`
  with a `Path` now, inside a `Button` with `Href`, so the story's last inline shape is gone.
- **`AppBar.Floating`** — the fixed header a page floats its toolbar in: a `header.fixed` with the
  caller's `ChildContent` inside the `margin` wrapper, and `Transparent`, `CenterAlign` and `Min` for
  beercss.com's three modifiers. The page's own bar — `Headline`, `BackUri`, `IconUri`, and the
  `header` or `footer` region `Position` chooses — is built from those parameters, so none of them
  applies in this mode. The home page's top bar is an `AppBar` now, so the story no longer
  hand-writes a `header` or a `margin` div.
- **`AppBar.Fill`, `AppBar.Color` and custom content** — a non-floating `AppBar` can take its own
  `ChildContent`, which replaces the built-in nav and renders directly inside the `header` or
  `footer`. `Fill` adds BeerCSS's `fill`, and `Color` comes from `IHaveColor`; a custom bar's default
  has no colour class, while the built-in bar keeps its `primary-container` unless either replaces
  it. `Fill` is off by default and `Color` defaults to `Color.Default`, so existing app bars render
  what they did.
- **`Heading.Max`** — headings take BeerCSS's `max`, which stretches them across the free space of
  a flex row. Off by default.
- **`Padding.Small`** — `Padding` takes BeerCSS's `small-padding` instead of its default `padding`.
  Off by default, so an ordinary `Padding` renders what it did.
- **`Menu` popup content and helpers** — `MenuContent` replaces `MenuItems` for a popup whose items
  are not plain menu items, and `MenuItems` is optional when it is set. `Unstyled` drops the
  trigger's `button` class, `PopupColor` paints the popup without painting the trigger, `Min` adds
  the docked popup size, and `NoWrap` controls the popup's width and defaults on. `Nested` renders
  only the popup, for a menu inside another menu's content. Every default leaves an existing
  menu's markup as it was.
- **`Button.Link`** — adds BeerCSS's `link` style to a button, for the text-only dialog actions.
  Off by default.
- **Dialog helpers** — `Default.FullScreen` adds BeerCSS's `max`; `Dialog.OverlayBlur` adds `blur` to
  the shared overlay; `Dialog.NavNoSpace` adds `no-space` to the action `nav`; `Dialog.TitleNoSpace`
  drops the title's `large-space`; and `Dialog.RawContent` renders content directly inside the
  dialog without the provider's wrapper. Every default leaves an existing dialog's markup as it
  was.
- **`ListItem`** — wraps a list row as an `li` with `Wave` and `Rounding`, so the site's
  `wave round` navigation-drawer rows come from a component.
- **Snackbar helpers** — `Snackbar.Top` adds BeerCSS's `top` position, and `Snackbar.OnClose` runs
  once after a snackbar finishes closing. Both defaults leave an existing snackbar as it was.
- **`Color.InverseSurface` and `TextColor.InversePrimary`** — add `inverse-surface` and
  `inverse-primary-text`, for the site's snackbar triggers and action link.
- **A caller's `class` on `Padding` and `Divider`** — both now capture unmatched attributes and merge
  them, so a `class` renders on the root element. Before, an extra attribute could not render.
  `Padding` and `Divider` keep their own class beside it.
- **`Size`** — `Button`, `Chip`, `Icon`, `Menu` and the nine inputs (`ColorField`, `DateField`,
  `FileField`, `NumberField`, `SearchField`, `SelectField`, `Slider`, `TextArea`, `TextField`) take
  the size helper from `IHaveSize`. The parameter keeps its name, values and `Size.Medium` default,
  and the default adds no class. `Slider` keeps its hand-written `Size = Size.Tiny` default, so it
  stays the thin track. The generated class joins at the end of the component's own classes, so the
  rendered `class` order moves on a component that also takes `Color`, `Rounding` or `Elevation`; the
  set of classes is the same. `Image` and `Progress` keep their own `Size`: an image's `medium` is a
  class of its own, and a progress bar has rules for `small`, `medium` and `large` only, with no class
  drawing the `small` height.
- **`Elevation`** — `Button`, `Chip` and `Menu` take the elevation helper from `IHaveElevation`. The
  parameter keeps its name, values and `Elevation.NoElevate` default, and the default adds no class.
  The generated class joins at the end of the component's own classes, so the rendered `class` order
  moves on a component that also takes `Size`; the set of classes is the same.
- **`Rounding.SmallRound` and the four corner pairs** — `small-round` is BeerCSS's 0.5rem corner,
  and `LeftTopRound`, `LeftBottomRound`, `RightTopRound` and `RightBottomRound` emit the two-class
  pairs the site draws — `left-round top-round` and its three mirrors. The pairs round the two
  adjacent corners they name and leave the opposite corner at the shared 0.5rem, which is what the
  classes do on beercss.com's FABs and icon buttons. `Rounding.Default` still adds no class.
- **`Rounding`** — `Button`, `Card` and the eight fields (`ColorField`, `DateField`, `FileField`,
  `NumberField`, `SearchField`, `SelectField`, `TextArea`, `TextField`) take the corner-rounding
  helper from `IHaveRounding`. The parameter keeps its name, values and `Rounding.Default` default,
  and the default adds no class. `SearchField` keeps its hand-written `Rounding = Rounding.Round`
  default, so it stays fully rounded. The generated class joins at the end of the component's own
  classes, so the rendered `class` order moves on a component that also takes `Size` or `Elevation`;
  the set of classes is the same.
- **`Color`** — `Button`, `Chip`, `Card`, `Menu`, `Snackbar`, `Split` and `StepperButton` take the
  colour helper from `IHaveColor`. The parameter keeps its name, values and `Color.Default` default,
  and the default adds no class. `Snackbar` and `StepperButton` now capture a caller's unmatched
  attributes, so a `class` on either renders: `Snackbar` puts it on the provider's `div`, and
  `StepperButton` on its `button`. Before, an extra attribute on either was an error.
- **`Color`** — four tonal values, `PrimaryContainer`, `SecondaryContainer`, `TertiaryContainer`
  and `ErrorContainer`, each emitting BeerCSS's `-container` class. The four fills are unchanged:
  `Color.Primary` still renders `primary`. `Padding` takes `Color`, `TextColor` and `Rounding`
  from their families, so the home story's colour swatches are components — a `padding` div with a
  container or text colour and `round` — instead of hand-written `div`s.
- **`TextColor`** — `Button` takes the text-colour helper for the first time, so a button that needs
  `white-text` no longer has to pass a raw `class`. `Align`'s parameter keeps its name, values and
  default. Both now get it from `IHaveTextColor`, and the default adds no class.
- **`TextColor` palette hues** — the nineteen palette hues, `Amber` through `Yellow`, now have a text
  value too: `TextColor.LightGreen` renders `light-green-text` and `TextColor.Orange` renders
  `orange-text`. BeerCSS styles `.orange` and `.orange10` alike, so the plain hue is the class the
  stylesheet has and the shade list stays on `PaletteColor`. `Badge`, `Icon` and `Progress` take
  `TextColor` from `IHaveTextColor`, which is how the home galleries tint them; `TextColor.Default`
  adds no class.
- **`Badge.Color`** — the badges gallery offers `primary`, `secondary` and `tertiary`, and `Badge`
  emitted none of them. It takes the colour helper from `IHaveColor`, so `Color.Primary` is
  `primary` and `Color.PrimaryContainer` is `primary-container`. The default adds no class.
- **`Badge.Rounding`** — badges take the corner-rounding helper from `IHaveRounding`, so
  `Rounding="NoRound"` paints the square badge the badges gallery shows beside the default one.
  `Rounding.Default` adds no class.
- **`BadgePosition`** — the placement `Badge.Position` takes now: `Default` adds no class, `Top`
  (the default), `Bottom`, `Left` and `Right` write the single side class, and `TopLeft`,
  `TopRight`, `BottomLeft` and `BottomRight` write the two side classes the site's
  `updatePosition` writes, such as `bottom left`. See `### Removed` for the type change.
- **`Color` border colours** — `PrimaryBorder`, `SecondaryBorder`, `TertiaryBorder` and
  `ErrorBorder` emit BeerCSS's `-border` classes beside the fills and containers. The badges
  gallery uses them with `TextColor` on its border badges, the way the site's
  `updateElementColor` paints a border badge `primary-border` and `primary-text`.
- **`Progress.Max`** — BeerCSS's `max` stretches a bar across its container. A bool, like `Circle` and
  `Wavy`, so the default markup is unchanged.
- **`Tabs.Min` and `Tabs.Max`** — the strip that shrinks to its links, or spans its container. Both
  join the strip's own class list, and both are left out by default.
- **`Table.Fixed`, `TableCell.Min` and `TableHeader.Min`** — `fixed` holds the first row's column
  widths so a longer later row does not move them. `TableCell` (`td`) and `TableHeader` (`th`) are the
  two new cell wrappers; their `Min` adds BeerCSS's `min` to the cell, which shrinks the first column
  to its content and keeps it on one line. All are left out by default.
- **`Toolbar.Fill`, `Toolbar.Color`, `Toolbar.Elevation` and `Toolbar.Min`** — the toolbars gallery
  offers `fill`, the container colours, the four elevations and the docked size. `Fill` and `Min`
  are bools, and the other two come from `IHaveColor` and `IHaveElevation`, so
  `Color="Color.PrimaryContainer"` renders `primary-container` and
  `Elevation="Elevation.SmallElevate"` renders `small-elevate`. The default toolbar is still
  `nav.toolbar` alone.
- **`Menu.Group`, `Menu.SmallSpace` and `Menu.Circle`** — the three classes a FAB's menu draws.
  `Group` drops the popup's own surface, shadow and minimum width so it can hold connected buttons,
  `SmallSpace` sets the 0.25rem gap between its items, and `Circle` rounds the button that opens it.
  With `Size="Size.Extra"` that button is the site's `extra circle`. The popup already carries
  `no-wrap`; all three are off by default, so a menu that asks for none renders what it did.
- **`Rounding.TopRound` and `Rounding.BottomRound`** — the two-sided corner helpers: `top-round`
  rounds both top corners and `bottom-round` both bottom corners. They join `Rounding` beside the four
  corner pairs the Buttons gallery needed.
- **`Chip.Rounding`, `Chip.Direction` and `Chip.Medium`** — the chip's round, vertical and medium
  classes. `Chip` takes the corner-rounding helper from `IHaveRounding`, so `Rounding="Round"` paints
  `round`; `Direction` is an `Orientation`, and `Vertical` paints `vertical` while `Horizontal` adds
  nothing; `Medium` paints `medium`, because the size helper's `Size.Medium` is its no-class default
  and the chip's base size is the 2rem small one. All three are off by default.
- **`Image.TopRound`** — rounds an image's top corners with BeerCSS's `top-round`, which a responsive
  image inside a round card uses so its top follows the card's corners. Off by default.
- **`Position.Row`, `Position.Right`, `Position.Shadow`, `Position.TextColor` and
  `Position.Rounding`** — `Position` now draws the site's overlays: `Row` adds `row`, `Right` pins
  the box to the inline-end edge beside the usual `Left`, and `Shadow` takes a `ShadowSide` (`Top`,
  `Bottom`, `Left` or `Right`) for BeerCSS's gradient shadow helpers `top-shadow` and so on. The
  component also takes the text colour and rounding helpers from `IHaveTextColor` and
  `IHaveRounding`, so an overlay can be `white-text` and `bottom-round` from parameters. Every new
  parameter defaults to no class.
- **`Button.Direction`** — an `Orientation`: `Vertical` paints `vertical`, the class that stacks a
  button's icon over its label, and `Horizontal` adds nothing. It reaches the `a` a button with
  `Href` renders too. Off by default, so a button that asks for neither renders what it did.
- **`Table.Align`, `Tabs.Align` and `Toolbar.Direction`** — the three controls a gallery could not
  reach. `Table.Align` and `Tabs.Align` take a `HorizontalPosition` and paint `center-align` or
  `right-align` on the one place the site writes it: the `table`, and the strip. `Table.Align` leaves
  `HorizontalPosition.Left` alone, because a table is left-aligned to begin with; `Tabs.Align` is
  nullable, because an unset strip spreads its links across its width, so every value paints a class,
  `Left` included. `Toolbar.Direction` takes an `Orientation`: `Vertical` paints `vertical`, the bar
  that stacks its controls and hides their labels, and `Horizontal` adds nothing.
- **`Navigation.Color`, `Navigation.Size` and `Navigation.Spacing`** — navigations take the colour,
  size and spacing helpers from `IHaveColor`, `IHaveSize` and `IHaveSpacing`, so a tabbed bar is
  `nav.tabbed primary-container small` from parameters and the badges gallery's row is
  `nav.wrap.large-space` from `Spacing="Space.Large"`. `Navigation` keeps its `Align` and `Wrap`
  parameters, its colour and size defaults add no class, and its spacing defaults to the new
  `Space.Default`, which adds no class and keeps the nav's own gap. `Grid` and `Table` keep their
  `Space.Small` default, and `List` and `Spacer` their `Space.None`.
- **`Navigation.Vertical`** — navigations take BeerCSS's `vertical`, which stacks their items in a
  column the way the Fieldsets gallery's vertical checkbox and radio rows do. It is off by default,
  so a navigation that asks for none renders what it did.
- **`Stepper.Fill` and `StepperButton.Fill`** — `Stepper.Fill` adds BeerCSS's `fill` to every step's
  button, and `StepperButton.Fill` adds it to one button directly. Both are off by default, so an
  existing stepper renders the `circle small` button it did.
- **`Tooltip.Round` and `Tooltip.Wrapped`** — `Tooltip.Round` draws the trigger as BeerCSS's text
  chip, `chip round`, instead of the icon-only `chip circle`. `Tooltip.Wrapped` renders the trigger
  button and the tooltip as siblings inside a `div`, the way the site draws its wrapped and rich
  tooltips so a tooltip can hold a button of its own. Both are off by default, so an existing
  tooltip renders what it did.
- **`SideContent.SmallWidth` and `IHaveHeightSize`** — `SideContent` now takes BeerCSS's height
  helper from `IHaveHeightSize`, so `Height="HeightSize.Small"` paints `small-height`, and
  `SmallWidth` adds `small-width`. Both default to off, so an existing side panel renders what it did.
- **`Color` neutral and inverse values** — `SurfaceDim`, `SurfaceBright`, `SurfaceVariant`,
  `Surface`, `Background`, the five `SurfaceContainerLowest`–`SurfaceContainerHighest` steps and
  `InversePrimary` emit the matching neutral and inverse classes, so the Colors gallery's panels
  are `Padding` components. Existing values keep their classes and the default adds none.
- **`PaletteColor` plain hues, black and white** — `Amber` through `Yellow` emit the hue's own
  class (`red` beside `red6`) and `Black` and `White` emit `black` and `white`, so the Colors
  gallery's swatches are unstyled circle buttons. Every existing shade keeps its class and
  `PaletteColor.Default` adds none.
- **`Paragraph`** — a wrapper for `<p>` with BeerCSS's typography helpers: the formatting flags
  `Italic`, `Bold`, `Underline`, `Overline`, `Upper`, `Lower` and `Capitalize`; `Size` from the new
  `TextSize` enum (`Small`, `Medium`, `Large`, emitting `small-text`, `medium-text` and
  `large-text`); and `LineHeight` from the new `LineHeight` enum (`NoLine`, `Tiny`, `Small`,
  `Medium`, `Large`, `Extra`, emitting `no-line` through `extra-line`). Every default adds no class,
  and a caller's `class` merges. The Typography gallery draws its formatting and line-spacing
  samples with it.
- **`Heading.Large`** — headings take BeerCSS's `large` scale variant, beside `Small`. Off by
  default, so an existing heading renders what it did. The Typography gallery's size radios use it.
- **`Expansion.Border`** — adds BeerCSS's `border` to the expansion's `details`. Off by default,
  so an existing expansion renders what it did.
- **`Menu.Rounding`** — `Menu` takes the corner-rounding helper from `IHaveRounding`, so the
  trigger can be `right-round` without a raw class. `Rounding.Default` adds no class.
- **`Navigation` forms and helpers** — `Navigation` takes `Rounding` from `IHaveRounding`, and its
  `Fill`, `Border`, `Tabbed`, `Group`, `Toolbar`, `Connected`, `Split`, `Horizontal`, `NoWrap`,
  `Max`, `Left`, `Right`, `Top` and `Bottom` flags add BeerCSS's matching classes. Every flag is
  off by default and `Rounding.Default` adds no class, so an existing navigation renders what it
  did.
- **`Spacer.Max`, `Button.Active` and `ListItem.Active`** — the remaining Home gallery classes now
  come from wrappers. `Spacer.Max` adds BeerCSS's `max` to a flex spacer, and `Spacer` now takes
  optional `ChildContent` to wrap content in that spacer; with `Spacer`'s default `Space.None`,
  pass `Spacing="Space.Default"` when only `max` is wanted. `Button.Active` adds
  BeerCSS's `active` state class to a button or its anchor, and `ListItem.Active` adds it to a list
  row. Every parameter is off by default, so existing markup is unchanged.
- **`[Variant]`** — a helper interface now says what the generator should write:
  `[Variant(nameof(TextColor), Precedence = 10)]`. The named property supplies the parameter's name,
  type and doc comment, and `Precedence` fixes the order the classes join. The generator no longer
  keeps a table of families, so a new family is an interface and nothing else. `BSC001` is a build
  error when the attribute names a property the interface does not have.

### Removed

- **`Grid.Space`** — renamed to `Spacing`, so a grid spells the spacing family the same way as `List`,
  `Table` and `Spacer`. The class it renders is the same, but the attribute name is not: a `Space`
  attribute on a grid is now an unmatched attribute that renders as an attribute named `space` and
  does nothing, so delete it when you upgrade.
- **`Tabs.Direction`'s type** — it took a `Direction` (`Left`, `Right`, `Top` or `Bottom`) and wrote
  the class on each tab's page, where BeerCSS has no rule, so no value did anything. It takes an
  `Orientation` now and writes `vertical` on each link, which is where the stylesheet stacks an icon
  over its label; `Horizontal` adds nothing. A `Direction` value on `Tabs` is a build error.
- **`Badge.Position`'s type** — it took a `Direction` (`Default`, `Top`, `Bottom`, `Left` or
  `Right`), which has no way to name a corner. It takes a `BadgePosition` now, whose `Top`, `Bottom`,
  `Left` and `Right` values render the same classes as before, plus the four corners and `Default`.
  `Top` is still the default and still emits `top`, so the default markup is unchanged. A
  `Direction` value on `Badge` is a build error.
- **`Round`** — the bool shorthand on `Card` and the seven fields is gone, and so is
  `RoundingExtensions.Resolve`. `Rounding="Round"` was already the full spelling, and the bool could
  only say round or nothing, so the value covers it. A `Round` attribute on those eight components is
  now a build error.
- **`Wave`** and **`Ripple`** — the two wrapper components are gone. They added their class by rewriting
  the one literal element inside them, so they could never wrap `Button`, `Chip` or any other component;
  the class was the whole feature. Use the new parameters below, or put `class="wave"` / `class="ripple"`
  on the element yourself.
- **`Card`** and **`Menu`** — two emitted classes BeerCSS never defines are gone: `Card` added
  `clickable` when `OnClick` had a delegate, and `Menu` added `docked` when `Docked` was set. Neither
  the 5.0.3 nor the 3.13.1 stylesheet or script mentions either class, so the class did nothing. The
  rendered markup no longer carries them, and `Card.OnClick` still handles the click while
  `Menu.Docked` is still a parameter, but neither adds a class; if you styled or tested against one,
  put `class="clickable"` or `class="docked"` on the component yourself. `Modal` is the exception:
  `modal` has no stylesheet rule either, but the script reads it on a `dialog` and opens the dialog
  with `showModal()` rather than `show()`, so the class is what makes it a modal — Escape and the
  backdrop cannot close it — and it stays.

### Fixes

- **`Chip`** — its children were wrapped in a `span`. A `Badge` positions itself against its nearest
  positioned ancestor, so it placed itself on that `span` instead of the chip: the badge of a
  `chip circle` was drawn outside the chip and lost. The children are written straight into the chip,
  the way beercss.com writes them, and the badge sits on the chip. The markup of every chip changes
  with it.
- **`Navigation`** — unmatched attributes such as `id` were captured into `AdditionalAttributes`
  and then dropped because the `nav` rendered only its class; they reach the `nav` now. The badges
  gallery uses it for the site's `default-badges` and `inline-badges` ids.
- **`Button`** — a `Button` with `Href` rendered its classes on the `a` but dropped every other
  attribute, so a link styled as a button lost `aria-label`, `target` and `rel`. The unmatched
  attributes now reach the `a`, without the `type` and `disabled` the `button` carries, and `class`
  stays the merged one. A `Button` without `Href` renders the markup it did. This is what lets the
  home page's GitHub mark be a `Button` with `Href` holding an `Icon`, instead of a hand-written `a`.
- **Fields** — a helper class on a field no longer reaches the inner `input`. The generator writes the
  caller's `class` and the variants to a `RootClass` property for a field, and leaves `class` out of
  the `AdditionalAttributes` that `InputBase` writes on the `input`, so a `Rounding="Round"` field no
  longer rounds its own input. All nine inputs keep every helper class on their field element, the
  caller's `class` and the other unmatched attributes still behave as before, and a second render
  does not stack a class. `Slider` carries its merged class on the `label`, where `slider` already
  sits.
- **`AppBar`** — the bar's icon was an overlay: an absolutely positioned link, shifted 2.5rem left of a
  zero-width `div.icon`, so the logo was drawn against the bar's left edge; its 4rem image with a 5px
  top margin made the bar taller and hung out of it; and in a bar with a `BackUri` that surface-coloured
  circle landed on the arrow — hiding it and taking the clicks meant for it. The logo is now the bar's
  mark: `div.icon` is out of the flow and centred on the nav's midpoint on both axes, its link is a
  plain block, the image is 2.5rem so the 3.5rem surface circle stays inside BeerCSS's 4rem bar, and
  the `Headline` is a title left-aligned after the back button instead of text centred in whatever
  space the leading controls left over. Every app bar story's baselines moved with it.
- **`Chip`** — rendered `button` instead of `chip`, so the chip's own rules never ran and `<Chip>` was a
  second `<Button>`: `fill`, `border`, `transparent`, the two sizes and the elevation were all being
  read by the button component. It renders `chip` now, and the markup inside (prefix icon, text, suffix
  icon) is unchanged. The class is the only thing that moved, so the chip's appearance changes with it.
- **`FileField`** — the text input beside the hidden file input was an editable `InputText` bound to
  the component's own `FileName`, so the markup offered a name the caller could type while the file
  input still held the file that was picked; `beer.js` set `readOnly` on it anyway. It is the
  read-only twin `ColorField` renders now — `<input type="text" readonly>` — with no binding and no
  `onchange` handler, which is what the script already expected to find there. The field is still
  empty until a file is chosen, because the script clears the twin when the file input holds no
  files, so the `FileField` markup is the only thing that changes and its baselines stay as they are.
- **`Group`**, **`Split`**, **`Tooltip`**, **`AppBar`** and **`Table`** — a caller's `class` replaced
  the component's own classes. Each wrote `class="@CssClass"` before `@attributes`, and the `class`
  inside that dictionary is the caller's raw string, so the later attribute won:
  `<Group class="border">` rendered `border` alone, with no `group`; `Split` lost `group split`,
  `Tooltip` lost `chip circle`, `AppBar` lost `primary-container`, and `Table` lost `stripes` and
  `border` on both tables it renders — the plain one and the one inside its `div.scroll`. The five now
  write `@attributes` first and `class` last, like the other components, so the caller's classes sit
  beside the component's. A caller who passes no `class` sees no difference.
- **`Menu`** — `bottom` is keyed on `VerticalPosition.Bottom` rather than `Top`, so the default
  `Vertical` emits the class it has always meant to and `Top` emits only `top`. `docked` is gone, in
  `### Removed` above.
- **`Slider`** — `Disabled` never reached the input: the guard only ran when the attribute was already
  present, and then threw on `Add`. `Disabled` now sets `disabled` and clearing it removes the
  attribute. `EditContext` is also null-conditional, like `TextField`, so a slider rendered outside an
  `EditForm` no longer throws.
- **`Switch`**, **`DateField`**, **`NumberField`** and **`SelectField`** — each called
  `EditContext.IsValid` unconditionally while rendering, so any of them outside an `EditForm` threw and
  took the page with it. They are null-conditional now, matching `TextField`: with no form there is no
  validation output, and the input renders. Each has a `No EditForm` story so the case is captured.
- **`Snackbar`** — dismissing one closed it twice and left its timeout running. The provider renders a
  click handler that calls `Close()`, and its own timer calls it again, so a click re-ran the
  one-second delay and removed an entry that was already gone, while the first close could not stop
  the timer: every dismissed snackbar kept a live `Task.Delay` for the rest of its `Timeout`, and on
  Blazor Server that timer belonged to a circuit that might already be gone. `Close()` now runs the
  cancel, delay and removal once and hands every later caller the same task, and the provider's
  timeout waits on a token the snackbar cancels, so a click ends the timer instead of letting it fire
  later while the final render still follows the removal. `Timeout` is validated where it is set: a
  negative value throws `ArgumentOutOfRangeException` naming the parameter rather than failing inside
  `Task.Delay` afterwards. The rendered markup is unchanged.
- **`Stepper`** — an unsorted `Steps` array put the dividers in the wrong places: each step was
  compared to `Steps[^1]`, the last item of the array as the caller passed it, instead of the last
  step drawn. With `[3, 1, 2]` the steps rendered 1, 2, 3 but the dividers landed after 1 and after 3,
  leaving 2 joined to 3 by nothing and a rule trailing the last circle. The order and the dividers now
  come from the same ordered sequence, so only the last step drawn goes without one.

### Components

- **`AppBar`** — `Position` renders the bar on the page's `<footer>` instead of its `<header>`, which
  is where BeerCSS puts the bottom app bar; it takes the same `Headline`, `BackUri` and `IconUri`.
  `AppBarPosition.Top` is the default and the markup it renders is unchanged, so the existing
  baselines stay as they are.
- **`ColorField`** — a hex colour string bound to BeerCSS's colour field. The stylesheet hides the
  colour input (`opacity: 0`, stretched over the field) and the script copies its value into the text
  input that follows, so the component renders both: the field is the picker's click target and the
  read-only text input shows the value. It takes the label, help text, prefix, suffix, size,
  rounding, `Disabled` and validation output the other fields have.
- **`Column`** — the grid cell `Grid` had no wrapper for: `Small`, `Medium` and `Large` take the span
  at each breakpoint (1 to 12) and render BeerCSS's `s12 m6 l3` classes, so a responsive column no
  longer means a hand-written `<div class="s12 m6 l3">`. A breakpoint left unset renders no class for
  it, a caller's `class` is kept beside the spans, and a span outside 1 to 12 throws instead of
  emitting a class BeerCSS has no rule for.
- **`Heading`** and **`H1`**–**`H6`** — `Scale` takes the type scale to render, 1 to 6, so a tag
  can carry another level's size: `<H2 Scale="5">` renders `<h2 class="h5">`, and the class is
  only added when the element is not the native tag for that scale, so the default markup is
  unchanged. `Alignment` adds BeerCSS's `middle-align` or `center-align`. The home story's hero and
  section titles are these components now instead of raw headings.
- **`Navigation`** and **`Row`** — `Wrap` adds BeerCSS's `wrap` to the `nav` and the `div.row`, so a
  row of buttons or chips flows onto another line at narrow widths instead of overflowing. It is off
  by default, so the existing baselines stay as they are, and the home story's demo rows use it
  instead of a hand-written `class="wrap"`.
- **`Link`** — an anchor carrying BeerCSS's `link` class, for the inline links in body copy:
  `Href` sets the destination, the child content is the text, and every other anchor attribute —
  `target`, `rel`, `aria-label` — passes through untouched. The home story's Github line uses it
  instead of a hand-written `class="link"`.
- **`Align`** — `TextColor` renders BeerCSS's text-colour helpers (`black-text`, `white-text` and
  the four theme colours) and `Height` its three height helpers (`small-height` 12rem,
  `medium-height` 24rem, `large-height` 36rem). Both default to no class, so an `Align` that asks
  for neither renders what it did. The home story's hero is two of these now — the site's
  `black-text middle-align center-align` block and the logo's `medium-height` wrapper — instead of
  hand-written classes.
- **`Image`** — the `img` element with BeerCSS's media classes, which the README called the one element
  with no wrapper: `Size` is the `tiny`–`extra` box (`medium` is a size of its own here, not the
  no-class default the other components make it), `Responsive`, `EmptyState`, `Round`, `Circle` and
  `Square` are the module's other classes, and `MaxInlineSize` fits the image to its container and
  caps its width while keeping the file's aspect ratio, which the module has no class for. `Src` and
  `Alt` are the two attributes every `img` needs and everything else passes through, so the home
  page's logo is `<Image id="logo" class="active" MaxInlineSize="32rem" />` instead of an `<img>`
  with an inline size. `active` stays a caller attribute: it is BeerCSS's background-and-text state
  class, not an image helper.
- **`Fieldset`** — groups fields inside a native `fieldset`, with a `legend` when `Legend` is
  supplied and none when it is not; an empty legend would still be drawn in the fieldset's top
  border. BeerCSS has no helper for either element and no disabled or helper-text rule, so the
  component adds no class and has no `Disabled` or `HelpText` parameter. A `disabled` attribute in
  the markup still disables the fields inside it, because that is the element's own behaviour, and a
  `class` reaches the element untouched.
- **`Menu`** — `Active` renders BeerCSS's `active` class, the state Beer's JavaScript toggles on click,
  so a menu can be open when it renders. The two new menu stories use it to show the bottom and top
  placements side by side. `PopupRoom` is the room an open popup needs: BeerCSS positions the `menu`
  absolutely, so it is drawn outside the button's box and over whatever follows, and the component
  leaves that room in the flow as a `margin-block-end` below the button — `margin-block-start` when
  `Vertical` is `Top`, the side the popup opens towards — written only while the menu is `Active`. It
  takes any CSS length rather than a size, because the popup's height is the item count's worth, and
  a caller's own `style` is merged beside it. The home page's menu is one of these instead of a
  wrapped 12rem `padding-block-end`, and a third menu story shows the room it leaves.
- **`Button`** — `Unstyled` drops BeerCSS's `button` class, so the element keeps only the classes the
  other parameters ask for, and `Square` adds the module's `square`. A rail's header control is the
  site's chip — the shape helpers with no button rules — so the home story's Get started button is one
  of these instead of a hand-written `<button>`. Both are off by default, so an ordinary `Button`
  renders the markup it did. `Href` puts the same classes on an `a` instead of a `button`, which is
  the anchor-as-button shape beercss.com uses for its GitHub mark, so a link that looks like a button
  no longer needs a hand-written `class="button …"`.
- **`Button`** and **`Chip`** — `Wave` and `Ripple`, each with a speed: `WaveSpeed` and `RippleSpeed` take
  `Speed.Default` (no prefix), `Speed.Slow` (`slow-`) or `Speed.Fast` (`fast-`), the three BeerCSS ships.
- **`NavBar`** — `BottomContent` gives the mobile bar its own items instead of the rail's, which is
  what beercss.com's home page needs: its rail is the index of sections and its bar is five
  destinations. `Expanded` starts the rail at BeerCSS's `max` — the wide rail with its labels —
  instead of the `min` the header's button expands it from, `Scroll` keeps an index taller than the
  viewport inside the rail, and unmatched attributes land on the rail, so a page can give it the `id`
  its script looks for. The home page's chrome is one of these instead of a drawer of eight unrelated
  links, and the page's own floating header is a `Toolbar` pill inside that header rather than an
  `AppBar`.

### Rendering change

- **`<Beer>`** now renders `light` on its root element, and **`BeerTheme.GetTheme()`** also writes the
document background from `--background` and `color-scheme: light`. BeerCSS paints its surface from a
base rule that a `:not(.light,.dark)` rule cancels, so the page behind the component was never painted:
the area around and below the content was the browser's canvas. It is now `--surface`, which for the
built-in light palette is `#fdf8fd` rather than white.

  The shift is small enough to sit below the visual gate's per-pixel tolerance, so no committed
  baseline moved: the comparison cannot demonstrate this one, and the change shows up on a
  page whose own background differs from the surface. `color-scheme` also brings the native pieces
  Blazor does not draw — the page scrollbar, the `Switch` checkbox, range inputs — into the light
  scheme explicitly instead of leaving it unset.

- **`BeerTheme.GetTheme()`** writes its tokens twice, at `:root` and at `.beer.light`. BeerCSS defines
the same token names at element scope, which outranks `:root`, so a consumer palette would otherwise be
replaced by the built-in one for everything inside the component. The output is a superset of what it
wrote before.

- **`<Beer>` dark blur panels** — the scoped BeerCSS build nests its `.dark [class*=blur]` rule under
`:is(.beer, beer-css)`, so the mode class on the root element did not count as an ancestor of a blurred
element and dark blur panels kept their light background. `<Beer>` now repeats the dark background rule
against `.beer.dark`, matching the unscoped BeerCSS stylesheet.

### Diagnostics

- **`Shape`**, **`Wave`** and **`Ripple`** — a `ChildContent` the class injector cannot rewrite now fails
  with an `InvalidOperationException` that names the component, the constraint and the class to write by
  hand, instead of the `NullReferenceException` or `ArgumentOutOfRangeException` thrown while slicing a
  frame that has no markup. A child component, an element built with `OpenElement`, text and an empty
  child are all covered; the supported case, one literal element, renders exactly as before.
  The start tag is scanned with quoted attribute values skipped, so a `>` inside one no longer ends the tag
  early, and `class` is matched as an attribute name rather than any substring, so `data-class` is left
  alone.

### Theming

- **`BeerMode`** — `Light` (the default) or `Dark`. There is deliberately no automatic mode: BeerCSS's
dark mode is the `dark` class and the styleheet it ships has no `prefers-color-scheme` rules, so
following the operating system would mean this library reimplementing them. The README shows the query
to write if you want it now.
- **`<Beer>`** — `Mode` and an optional `DarkTheme`. The component renders `light` or `dark` on its root
and writes the matching `color-scheme`, so the scrollbar and the native controls Blazor does not draw
follow the mode. `DarkTheme` left out falls back to the built-in `BeerTheme.Dark`: `<Beer Mode="Dark">`
works on its own, and a branded light palette never gets the dark class over light tokens.
- **`BeerTheme.GetTheme()`** — takes an optional `BeerMode` so it writes `.beer.dark` and
`color-scheme: dark` for a dark palette. Existing source calls compile and render unchanged, but the
method signature changed: a precompiled caller must be rebuilt against 0.4.0.

A `BeerTheme` is one palette, not a mode: a branded dark mode means supplying both.

### Visual tests

Every story is now captured in dark as well as light — `--dark` beside the existing `--narrow`
suffix — and the two modes run as separate jobs, so a dark-only regression fails its own check.

The story list is read from the app instead of the story sources: the suite asks
`window.BlazingStory.getStoryIndex()` in headless Chromium and writes `visual-tests/stories.json` from
the answer before it collects its tests, so the matrix is always the app's own inventory. The catalog
is no longer committed: it is written by the run and gitignored, since a copy in the tree could only
disagree with the app. A checkout therefore gets one the first time the suite runs, which is also what
the tooling that reads the specs without running them — editor test discovery, `playwright test
--list` — needs. This needs Blazing Story `1.0.0-preview.98`, the release that keeps the index API
working in a trimmed published app.

The capture waits on the same API's `window.BlazingStory.readyView()` instead of the app's internal
`_blazing_story_ready_for_visible` class and `.default-background` element, and the stylesheet the
suite injected to disable animations and carets is gone: the screenshot options already do that. No
committed baseline moved.

## 0.3.1 — 2026-11-27

A patch release: two components stop writing to the consumer's output. No public API is added,
removed or renamed, and nothing renders differently.

### Fixes

- **`Shape`**, **`Wave`** and **`Ripple`** — `CssClassInjector` printed the first opening tag of its
  child content on every render, so an application using any of the three wrote markup such as
  `<div class="medium">` into its own stdout, or its browser console under WebAssembly. The call is
  gone; the injected markup is built from the same values afterwards.
- **`Snackbar`** — `OnAfterRenderAsync` printed `Making a snack` on every render rather than only the
  first. The line is gone; the provider check and the first-render registration are unchanged.

## 0.3.0 — 2026-11-27

Six components, full `Shape` coverage, the media loader option and corrected documentation.

### Components

- **`Checkbox`** and **`Radio`** — labelled inputs that render the BeerCSS field markup for you.
- **`Badge`** — `Position` (`Direction.Top` by default), plus `Border`, `Circle`, `Square`, `Min` and
  `None`.
- **`Icon`** — the five sizes, the `Fill` variant, and content that is either a Material Symbols
  ligature or a class such as `fa-solid fa-user`; a `Badge` can sit inside the icon.
- **`Overlay`** — `Active`. An inactive overlay stays in the document with no opacity and no
  `visibility`, so it never catches a click.
- **`Margin`** — `MarginSize`: `Default` (the 1rem a bare `.margin` already applies, so no class),
  `None`, `Tiny`, `Small` and `Large`. BeerCSS 5.0.3 has no `medium-margin` or `extra-margin`.

### Shape

- `Shape.ShapeType` is a `string`, and `ShapeTypes` lists every mask name 5.0.3 ships.
  `ShapeTypes.LeafClover8` keeps upstream's `leaft-clover8` selector typo, because the constant has
  to match the class.
- `Shape.Size` and `Shape.Rotate`; `Rotation` adds `Rotate`, `Fast` and `Slow`.
- `Size.Small` adds no class on a shape: there is no `.shape.small` rule upstream.

### Modules

- `media` joined the loader query, and the demo page shows the five sizes, `round`/`circle`/`square`,
  an inline SVG, a `responsive` image and an `empty-state` placeholder. Media has no wrapper type:
  `media.min.css` sizes plain `img`, `svg` and `video` elements, and its three shape modifiers only
  take effect with the form helper loaded.
- `Margin` needs `helpers/margin.min.css`; `elements/margin.min.css` is a 404 in 5.0.3, so the module
  is vendored from `helpers/`.
- The demo's modular page asks for 9 module files, 23,876 B, against 106,949 B for the all-in-one
  bundle. The bundle stays the default.

### Docs and tests

- README corrected for 5.0.3: the `nav.group` markup, the `Rounding` side values, the module table
  with the 110,356 B all-modules figure, the bundle caveat, and the media caveat.
- Every new public member has a story, and the visual suite gained baselines for the six components,
  the shape sizes and the media elements.
