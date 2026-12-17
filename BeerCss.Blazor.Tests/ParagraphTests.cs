namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components.Typography;
using Microsoft.AspNetCore.Components;
using Xunit;

/// <summary>
/// The paragraph wrapper: BeerCSS's formatting helpers, the three text sizes and the line heights
/// the Typography gallery shows. Every default adds no class, so a plain paragraph renders what it
/// did, and a caller's class and attributes stay on the rendered <c>p</c>.
/// </summary>
public sealed class ParagraphTests : BunitContext
{
    private static readonly RenderFragment Text = builder => builder.AddContent(0, "Text");

    private IRenderedComponent<Paragraph> RenderParagraph(
        Action<ComponentParameterCollectionBuilder<Paragraph>>? extra = null) =>
        Render<Paragraph>(paragraph =>
        {
            paragraph.Add(x => x.ChildContent, Text);
            extra?.Invoke(paragraph);
        });

    [Fact]
    public void DefaultRendersAParagraphWithNoClass()
    {
        var paragraph = RenderParagraph().Find("p");

        Assert.Empty(paragraph.ClassList);
        Assert.Equal("Text", paragraph.TextContent.Trim());
    }

    [Fact]
    public void FormattingHelpersAddTheirClasses()
    {
        var paragraph = RenderParagraph(p => p
                .Add(x => x.Italic, true)
                .Add(x => x.Bold, true)
                .Add(x => x.Underline, true)
                .Add(x => x.Overline, true)
                .Add(x => x.Upper, true)
                .Add(x => x.Lower, true)
                .Add(x => x.Capitalize, true))
            .Find("p");

        Assert.Contains("italic", paragraph.ClassList);
        Assert.Contains("bold", paragraph.ClassList);
        Assert.Contains("underline", paragraph.ClassList);
        Assert.Contains("overline", paragraph.ClassList);
        Assert.Contains("upper", paragraph.ClassList);
        Assert.Contains("lower", paragraph.ClassList);
        Assert.Contains("capitalize", paragraph.ClassList);
    }

    [Theory]
    [InlineData(TextSize.Small, "small-text")]
    [InlineData(TextSize.Medium, "medium-text")]
    [InlineData(TextSize.Large, "large-text")]
    public void SizeAddsItsClass(TextSize size, string expected)
    {
        var paragraph = RenderParagraph(p => p.Add(x => x.Size, size)).Find("p");

        Assert.Contains(expected, paragraph.ClassList);
        Assert.Single(paragraph.ClassList);
    }

    [Fact]
    public void DefaultSizeAddsNoClass()
    {
        var paragraph = RenderParagraph(p => p.Add(x => x.Size, TextSize.Default)).Find("p");

        Assert.Empty(paragraph.ClassList);
    }

    [Theory]
    [InlineData(LineHeight.NoLine, "no-line")]
    [InlineData(LineHeight.Tiny, "tiny-line")]
    [InlineData(LineHeight.Small, "small-line")]
    [InlineData(LineHeight.Medium, "medium-line")]
    [InlineData(LineHeight.Large, "large-line")]
    [InlineData(LineHeight.Extra, "extra-line")]
    public void LineHeightAddsItsClass(LineHeight lineHeight, string expected)
    {
        var paragraph = RenderParagraph(p => p.Add(x => x.LineHeight, lineHeight)).Find("p");

        Assert.Contains(expected, paragraph.ClassList);
        Assert.Single(paragraph.ClassList);
    }

    [Fact]
    public void DefaultLineHeightAddsNoClass()
    {
        var paragraph = RenderParagraph(p => p.Add(x => x.LineHeight, LineHeight.Default)).Find("p");

        Assert.Empty(paragraph.ClassList);
    }

    [Fact]
    public void TheCallersClassAndAttributesStayOnTheParagraph()
    {
        var paragraph = RenderParagraph(p => p
                .Add(x => x.Italic, true)
                .Add(x => x.Size, TextSize.Large)
                .Add(x => x.LineHeight, LineHeight.Medium)
                .AddUnmatched("class", "border")
                .AddUnmatched("aria-hidden", "true"))
            .Find("p");

        Assert.Contains("italic", paragraph.ClassList);
        Assert.Contains("large-text", paragraph.ClassList);
        Assert.Contains("medium-line", paragraph.ClassList);
        Assert.Contains("border", paragraph.ClassList);
        Assert.Equal("true", paragraph.GetAttribute("aria-hidden"));
    }
}
