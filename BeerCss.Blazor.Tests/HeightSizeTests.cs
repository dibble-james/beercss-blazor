namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The height helper <c>Align</c> takes from <c>IHaveHeightSize</c>: the parameter the generator
/// writes, every class it adds, the caller's <c>class</c> beside it, and one copy after a second
/// render. <c>HeightSize.Default</c> leaves the height alone, so it adds no class.
/// </summary>
public sealed class HeightSizeTests : BunitContext
{
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Text");

    private static readonly (HeightSize Value, string Class)[] Values =
    [
        (HeightSize.Small, "small-height"),
        (HeightSize.Medium, "medium-height"),
        (HeightSize.Large, "large-height"),
    ];

    [Fact]
    public void AlignTakesTheHeightHelper()
    {
        foreach (var (value, className) in Values)
        {
            var element = Render<Align>(builder => builder
                    .Add(x => x.ChildContent, Text)
                    .Add(x => x.Height, value))
                .Find("div");

            Assert.Contains(className, element.ClassList);
        }

        var plain = Render<Align>(builder => builder.Add(x => x.ChildContent, Text)).Find("div");

        Assert.All(Values, entry => Assert.DoesNotContain(entry.Class, plain.ClassList));

        var withCallerClass = Render<Align>(builder => builder
                .Add(x => x.ChildContent, Text)
                .Add(x => x.Height, HeightSize.Medium)
                .Add(x => x.TextColor, TextColor.Black)
                .AddUnmatched("class", "border"))
            .Find("div");

        Assert.Contains("border", withCallerClass.ClassList);
        Assert.Contains("black-text", withCallerClass.ClassList);
        Assert.Contains("medium-height", withCallerClass.ClassList);

        var cut = Render<Align>(builder => builder
            .Add(x => x.ChildContent, Text)
            .Add(x => x.Height, HeightSize.Medium));

        cut.Render();

        Assert.Single(cut.Find("div").ClassList, className => className == "medium-height");
    }
}
