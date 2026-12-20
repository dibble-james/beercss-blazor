# Gallery stories

Each showcase section of [beercss.com](https://www.beercss.com) has one story here, and that story
is the only copy of the section's markup. The build copies the markup into a component that
`GalleryDemo` renders, so the gallery on the page and the story in the storybook are the same markup,
and the story's **Show code** prints it.

`Stories/Home.stories.razor` is the `Gallery/Home` story: it renders `GalleryDemo`, the whole page that
composes every section. It stays outside `Stories/Gallery/`, so the build does not copy its markup.

## The convention

- One file per section: `Stories/Gallery/<Section>.stories.razor`, with kind
  `Gallery/<Section>`.
- The section markup sits in the single `<Template>` of the single `<Story>`. The `<Template>` and
  `</Template>` tags each sit alone on their own line.
- The state the markup uses (the picked variant, the docs link) sits in
  `<Section>GalleryBase.razor` beside the story, in namespace
  `BeerCss.Blazor.Stories.Gallery`. The story adds `@inherits <Section>GalleryBase`.
- The build copies the lines between `<Template>` and `</Template>`, plus the story's `@using`
  and `@inherits` lines, into `BeerCss.Blazor.Stories.Generated.<Section>Gallery`. `GalleryDemo`
  renders `<Section>Gallery />`.
- The heading's chip links to the section's docs page:
  `/?path=/docs/gallery-<section>--docs`, with `target="_top"` so the link leaves the canvas.
- The markup is real markup. A class the library defines comes from a wrapper, never from a
  hand-written `class`, unless it is one of the allowed exceptions below.

## Allowed exceptions

These are the only hand-written BeerCSS classes or class strings in the stories. Each is either on
a raw element that has no matching wrapper, or passed through a wrapper's own class hook.

| Story | Markup | Why it stays |
| --- | --- | --- |
| `Dialogs.stories.razor` | `span.max` | No wrapper renders a plain inline `span` with `max`. |
| `Toolbars.stories.razor` | `class="active"` on the picked toolbar anchor; `class="m l"` on `Navigation` and `Toolbar`, `class="tiny-space"` on `Navigation`, `class="auto-width"` on `Toolbar`; raw empty `div` siblings and the `<div>Video</div>` label | No wrapper renders a plain `a` without `link` or route-aware matching, the breakpoint visibility helpers, `tiny-space` and `auto-width` are not wrapper parameters, and the site's docked/labelled markup keeps those empty divs and div label. `auto-width` lets a wrapped `Toolbar` shrink inside its flex row so its controls wrap instead of clipping. |
| `Badges.stories.razor` | `style="padding-inline-end: 2rem"` on the common badges `Navigation` | The corner badge overhangs the row's last item and no wrapper sets one-side padding; the trailing room keeps the badge inside the page without moving the items at wide widths. |
| `Typography.stories.razor` | `div.wrap` | `Row` adds `row` and `Align` adds alignment classes, so neither renders a bare `div.wrap`. |
| `Cards.stories.razor`, `Media.stories.razor`, `Menus.stories.razor`, `Shapes.stories.razor` | raw `video` and `svg` class lists: size and corner classes (`tiny`, `small`, `medium`, `large`, `extra`, `circle`, `round`, `left-round`, `right-round`, `top-round`, `bottom-round`, `top-round left-round`, `bottom-round right-round`), `responsive`, `small-width`, and `fill`/`primary` on the SVG mountain | The media module has no `video` or `svg` wrapper; the storybook's Getting started guide says they stay plain markup. |
| `Shapes.stories.razor` | raw `<img>`, `<video>` and `<button class="responsive">` inside the shape samples, the `no-margin` class hook on the default-shapes `Navigation`, and the scoped `@media (max-width: 64rem)` rule giving the rotated shape horizontal margins | `Shape` rewrites one literal element, so its inner media stays literal markup; `Navigation` has no `no-margin` parameter; the rotated shape's bounding box extends past its layout box and `Shape` sets `margin: 0 !important`, so only a scoped rule can reserve room on narrow widths. |
| `Layouts.stories.razor` | raw `<article>` classes (`small-round padding border medium no-padding`, `border medium no-padding` plus align classes, `small scroll`, `medium middle-align center-align`), non-fixed `<article>`/`<header class="fixed">`/`<footer class="fixed">`, `H5 class="no-margin"`, `TextField class="max"`, `Card NavCss="right-align"`, the `blur`/`small-blur`/`large-blur`/`left-shadow`/`top-shadow`/`bottom-shadow`/`right-shadow`/`white-text` class hooks on `AppBar`, `Card`, `Button` and `Chip`, and the scoped `@media (max-width: 23rem)` rule setting `min-inline-size: 0` on `#empty-state article > div` and `#empty-state .field` | No wrapper renders these layout card, scrolled-panel or empty-state shapes, `Card` has no navigation alignment parameter, and the blur and shadow helpers are not parameters on those wrappers; the empty-state search row's field and inner block keep their automatic flex minimum width, so they cannot shrink inside the centered card at phone widths. |
| `Checkboxes.stories.razor`, `Radios.stories.razor`, `Switches.stories.razor` | `div.field.middle-align` (and `invalid`) around grouped controls, and `<output class="invalid">` beside ungrouped helper/error output | No wrapper renders a field around several checkboxes, radios or switches, nor a bare invalid `output` outside a single input wrapper. |
| `Directions.stories.razor` | `div.tabs` and the `active`/`vertical` classes on its three anchors; `class="auto-width"` on the connected `Navigation` group; and the scoped `@media (max-width: 23rem)` rule reducing `#direction .tabs > a` inline padding | No wrapper renders a bare tab strip without tab panels; no wrapper sets `auto-width`, which lets the wrapped group shrink inside the wrapping row so its own buttons wrap instead of overflowing; and BeerCSS's tab links keep their inline padding, so the three links exceed the narrow content width with no wrapper parameter for tab padding. |
| `Responsive.stories.razor` | `class="s"`, `class="m l"`, `class="m"`, `class="s l"`, `class="l"`, `class="s m"` on `Button` | BeerCSS's breakpoint visibility helpers have no `Button` parameter. |
| `Scrolls.stories.razor` | `class="small-width"` on `Card` | This is `Card`'s class hook for its `article`, the same one the Scroll component story uses; `Card` has no `SmallWidth` parameter. |
| `Search.stories.razor` | `div.field large prefix round fill`, `menu` classes (`min`, `max`, `no-wrap left`), `li.transparent`, and `Icon class="front"` | No wrapper renders the static search field with its history menu; `SearchField` is the interactive results component, not this markup. |
| `Grids.stories.razor` | `<style>#grids .grid>*{border:.0625rem solid var(--outline)}</style>` and the scoped `@media (max-width: 23rem)` rule lowering `--_gap` on the grid | The site gives the gallery's grid cells a scoped hairline border that no wrapper parameter paints; at phone widths the twelve-track gaps alone exceed the content width and `Grid` has no responsive spacing parameter. |
| `Icons.stories.razor` | hidden sprite `div#svg-sample` with `<svg style="display:none">`, `g` and `path`; the second SVG row's raw `svg` and `use`; `Icon class="fa-regular fa-circle-user"` and `Icon class="mdi mdi-account-circle-outline"`; `<style>#icons .fa-regular{font-family:var(--_fa-family)!important}</style>` | No wrapper renders the hidden SVG sprite or a `<use>` reference, and the Font Awesome and Pictogrammers libraries are font class hooks on a plain `i`. The scoped BeerCSS `i` rule is more specific than `.fa-regular`, so the scope needs the font-family override to draw the Font Awesome glyphs. |
| `Sliders.stories.razor` | `class="center-align"` on `Column`; `class="no-margin"` on the field-element `EditForm`; raw two-input and custom slider markup (`div.slider` with `small`/`medium`/`large`/`extra`/`vertical` size or direction classes and `orange-text`/`green-text` color classes, `span.tooltip`, `span.tooltip bottom`, `div.small-width small-height round fill`, `div.slider max`, `div.slider max vertical`); the raw `div.field middle-align prefix suffix` with its `div.slider`; `Navigation class="top-align"`; and the scoped `@media` rule lowering `--_gap` on `#sliders .grid.large-space` at narrow widths | `Slider` has one range input and its own field wrapper — plain rows use `Slider` with `NoField` — `Column` has no alignment parameter, `EditForm` has no margin parameter, `Navigation` has no `top-align` parameter, and `Grid` has no responsive spacing parameter for the large-space gaps that alone exceed the narrow content width. |
| `Tables.stories.razor` | `ScrollCssClass` carrying `small-height` plus the picked `surface`/`primary`/`secondary`/`tertiary` colour, and the scoped `@media` rule lowering `--_gap` on `#tables .grid.large-space` at narrow widths | This is `Table`'s own class hook for its `div.scroll`, not a raw `class` attribute; `Grid` has no responsive spacing parameter for the large-space gaps that alone exceed the narrow content width. |
| `Tabs.stories.razor` | raw `<p class="space"></p>` above the tab groups, and the scoped `@media (max-width: 23rem)` rule reducing `#tabs .tabs > a` inline padding | The site uses a paragraph for this gap; a `Spacer` renders a `div`, which loses the paragraph's top and bottom margins and moves the tab groups up 24px. BeerCSS's tab links keep their inline padding, so the three icon/image tabs exceed the narrow content width with no wrapper parameter for tab padding. |

The home page logo's `active` and the phone-width mobile bar gap rule in `GalleryDemo.razor` are the
same kind of exception and are documented in the comment there.

## Limits

The copy is a text copy, and the generator does not parse Razor or check the story. It copies the
lines between the `<Template>` and `</Template>` line pair and the story's `@using` and `@inherits`
lines. It does not read `@code` blocks.

- The `<Template>` and `</Template>` tags must sit alone on their own lines. The generator takes
  the first `<Template>` line and the first `</Template>` line after it. If it finds no such pair,
  it writes no component for that story, so `GalleryDemo`'s `<Section>Gallery />` reference fails to
  compile.
- `@code` is not copied. State that the markup reads belongs in `<Section>GalleryBase`, which both
  the story and its generated page component inherit.
- Only the story's `@using` and `@inherits` lines are copied, so the page component gets the same
  usings and base class as the story.
- The page copy has no story arguments. Do not read `context.*` inside a `<Template>`.
- Because the copy is line-based, a standalone `<Template>` or `</Template>` line, or an `@using`
  or `@inherits` line, inside a Razor comment is treated as real.
- A section that needs a parameter the library does not have waits for its gap issue. Do not
  hand-write a BeerCSS class to get around the gap unless it is added to the allowed exceptions
  table above.
