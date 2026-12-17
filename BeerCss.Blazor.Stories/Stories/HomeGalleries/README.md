# Home gallery stories

Each showcase section of [beercss.com](https://www.beercss.com) has one story here, and that story
is the only copy of the section's markup. The build copies the markup into a component that
`HomeDemo` renders, so the gallery on the page and the story in the storybook are the same markup,
and the story's **Show code** prints it.

## The convention

- One file per section: `Stories/HomeGalleries/<Section>.stories.razor`, with kind
  `Home Galleries/<Section>`.
- The section markup sits in the single `<Template>` of the single `<Story>`. The `<Template>` and
  `</Template>` tags each sit alone on their own line.
- The state the markup uses (the picked variant, the docs link) sits in
  `<Section>GalleryBase.razor` beside the story, in namespace
  `BeerCss.Blazor.Stories.HomeGalleries`. The story adds `@inherits <Section>GalleryBase`.
- The build copies the lines between `<Template>` and `</Template>`, plus the story's `@using`
  and `@inherits` lines, into `BeerCss.Blazor.Stories.Generated.<Section>Gallery`. `HomeDemo`
  renders `<Section>Gallery />`.
- The heading's chip links to the section's docs page:
  `/?path=/docs/home-galleries-<section>--docs`, with `target="_top"` so the link leaves the canvas.
- The markup is real markup. A class the library defines comes from a wrapper, never from a
  hand-written `class`, unless it is one of the allowed exceptions below.

## Allowed exceptions

These are the only hand-written BeerCSS classes or class strings in the stories. Each is either on
a raw element that has no matching wrapper, or passed through a wrapper's own class hook.

| Story | Markup | Why it stays |
| --- | --- | --- |
| `Dialogs.stories.razor` | `span.max` | No wrapper renders a plain inline `span` with `max`. |
| `Toolbars.stories.razor` | `class="active"` on the picked toolbar anchor | No wrapper renders a plain `a` without `link` or route-aware matching. |
| `Typography.stories.razor` | `div.wrap` | `Row` adds `row` and `Align` adds alignment classes, so neither renders a bare `div.wrap`. |
| `Cards.stories.razor`, `Menus.stories.razor` | `video` classes (`circle large`, `responsive small`, `responsive medium`, `responsive`, `small-width`) and SVG mountain classes (`circle large fill`, `responsive small fill`, `responsive medium fill`, `responsive fill`) | The media module has no `video` or `svg` wrapper; the root README says they stay plain markup. |
| `Tables.stories.razor` | `ScrollCssClass="small-height surface"` | This is `Table`'s own class hook for its `div.scroll`, not a raw `class` attribute. |

The home page logo's `active` in `HomeDemo.razor` is the same kind of exception and is documented
in the root README.

## Limits

The copy is a text copy, and the generator does not parse Razor or check the story. It copies the
lines between the `<Template>` and `</Template>` line pair and the story's `@using` and `@inherits`
lines. It does not read `@code` blocks.

- The `<Template>` and `</Template>` tags must sit alone on their own lines. The generator takes
  the first `<Template>` line and the first `</Template>` line after it. If it finds no such pair,
  it writes no component for that story, so `HomeDemo`'s `<Section>Gallery />` reference fails to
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
