namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// A BeerCSS table bound to a list of rows: <see cref="Rows"/> and <see cref="ItemTemplate"/> render
/// the body, optional <see cref="Header"/> and <see cref="Footer"/> render the header and footer
/// rows, and <see cref="Stripes"/>, <see cref="Border"/>, <see cref="Fixed"/>, <see cref="Align"/>
/// and <see cref="Scroll"/> shape it. Its spacing comes from the spacing helper and defaults to
/// <see cref="Space.Small"/>.
/// </summary>
public partial class Table<TRow> : IHaveSpacing
{
}
