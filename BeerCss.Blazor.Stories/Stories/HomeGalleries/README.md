# Home gallery stories

Each showcase section of [beercss.com](https://www.beercss.com) has one story here, and that story
is the only copy of the section's markup. The build copies the markup into a component that
`HomeDemo` renders, so the gallery on the page and the story in the storybook are the same markup,
and the story's **Show code** prints it.

## The convention

- One file per section: `Stories/HomeGalleries/<Section>.stories.razor`, with kind
  `Home Galleries/<Section>`.
- The section markup sits in the single `<Template>` of the single `<Story>`.
- The state the markup uses (the picked variant, the docs link) sits in that story's `@code` block.
- The build copies the `<Template>` body and every `@code` block into
  `BeerCss.Blazor.Stories.Generated.<Section>Gallery`. `HomeDemo` renders `<Section>Gallery />`.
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

The copy is a text copy, and the generator does not parse Razor. It counts tags and skips over
strings and comments. These rules are checked at build time, and a story that breaks one fails the
build with a `BCG` error that names the file:

| Code | Rule |
| --- | --- |
| BCG001 | Exactly one `<Template>` and one `</Template>`. |
| BCG002 | The `<Template>` is not empty. |
| BCG003 | The template does not read `context.*`. The page copy has no story arguments. |
| BCG004 | Every `@code` block is closed. Braces inside strings, character literals and comments do not count. |
| BCG005 | The file has a `[Stories]` attribute and a `<Stories>` element. |

Other limits to know:

- The template and its `@code` copy into a plain component. A story parameter that the template
  reads without a default reaches the page copy as its default value, so give each one a default.
- Razor comments (`@* … *@`) are removed before the template is found, so a comment may name
  `<Template>` or `@code`.
- A section that needs a parameter the library does not have waits for its gap issue. Do not
  hand-write a BeerCSS class to get around the gap unless it is added to the allowed exceptions
  table above.
