namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;

/// <summary>
/// An <c>img</c> with BeerCSS's media classes: <see cref="Size"/> crops the image into its box,
/// <see cref="Responsive"/> fills its container's width, <see cref="EmptyState"/> is the placeholder
/// size, and <see cref="Round"/>, <see cref="Circle"/>, <see cref="Square"/> and
/// <see cref="TopRound"/> shape its corners. <see cref="MaxInlineSize"/> fits and caps the image
/// while keeping its aspect ratio. Other attributes such as <c>id</c>, <c>loading</c> and
/// <c>class</c> pass through to the <c>img</c>.
/// </summary>
public partial class Image : IHaveRounding
{
}
