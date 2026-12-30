namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components.Inputs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Xunit;

/// <summary>
/// The file field: BeerCSS's <c>field</c> around Blazor's <c>InputFile</c> with the read-only text
/// input that mirrors the file name. The tests cover both inputs, the file name mirror, the change
/// handler, the flag classes, the markup order and the progress state.
/// </summary>
public sealed class FileFieldTests : BunitContext
{
    private static readonly RenderFragment Prefix = Fragment("prefix");
    private static readonly RenderFragment Suffix = Fragment("suffix");
    private static readonly string[] FieldClasses = ["field", "fill", "border", "prefix", "suffix", "label"];
    private static readonly string[] FieldChildren = ["span", "input", "input", "label", "output", "span"];

    private static RenderFragment Fragment(string text) => builder =>
    {
        builder.OpenElement(0, "span");
        builder.AddContent(1, text);
        builder.CloseElement();
    };

    private sealed class FakeFile(string name) : IBrowserFile
    {
        public string Name { get; } = name;
        public DateTimeOffset LastModified => DateTimeOffset.UnixEpoch;
        public long Size => 0;
        public string ContentType => "application/octet-stream";
        public Stream OpenReadStream(long maxAllowedSize = 512000, CancellationToken cancellationToken = default) =>
            Stream.Null;
    }

    private IRenderedComponent<FileField> RenderField(
        Action<ComponentParameterCollectionBuilder<FileField>>? extra = null) =>
        Render<FileField>(field => extra?.Invoke(field));

    [Fact]
    public void RendersAFileInputAndAReadOnlyMirror()
    {
        var cut = RenderField();
        var root = cut.Find("div");

        Assert.Equal(["field"], root.ClassList);

        var inputs = cut.FindAll("input");
        Assert.Equal(2, inputs.Count);
        Assert.Equal("file", inputs[0].GetAttribute("type"));
        Assert.Equal("text", inputs[1].GetAttribute("type"));
        Assert.True(inputs[1].HasAttribute("readonly"));
        Assert.Equal(" ", inputs[1].GetAttribute("placeholder"));
        Assert.False(inputs[1].HasAttribute("value"));
        Assert.Empty(cut.FindAll("label"));
        Assert.Empty(cut.FindAll("output"));
    }

    [Fact]
    public async Task ChoosingAFileSetsFileNameAndRaisesOnFileChanged()
    {
        InputFileChangeEventArgs? raised = null;
        var cut = RenderField(field => field.Add(
            x => x.OnFileChanged,
            EventCallback.Factory.Create<InputFileChangeEventArgs>(this, args => { raised = args; })));

        await cut.InvokeAsync(() => cut.Instance.OnChange.InvokeAsync(
            new InputFileChangeEventArgs([new FakeFile("report.pdf")])));
        cut.Render();

        Assert.Equal("report.pdf", cut.Instance.FileName);
        Assert.NotNull(raised);
        Assert.Equal("report.pdf", raised!.File.Name);
        Assert.False(cut.FindAll("input")[1].HasAttribute("value"));
    }

    [Fact]
    public void FlagsAddTheirClassesAndMarkupInOrder()
    {
        var cut = RenderField(field => field
            .Add(x => x.Fill, true)
            .Add(x => x.Border, true)
            .Add(x => x.Label, "Report")
            .Add(x => x.HelpText, "A PDF file")
            .Add(x => x.Prefix, Prefix)
            .Add(x => x.Suffix, Suffix));

        var root = cut.Find("div");

        foreach (var className in FieldClasses)
        {
            Assert.Contains(className, root.ClassList);
        }

        Assert.Equal(
            FieldChildren,
            root.Children.Select(child => child.TagName.ToLowerInvariant()));
        Assert.Equal("Report", root.Children[3].TextContent.Trim());
        Assert.Equal("A PDF file", root.Children[4].TextContent.Trim());
    }

    [Fact]
    public void InProgressShowsAProgressCircleInPlaceOfThePrefix()
    {
        var cut = RenderField(field => field
            .Add(x => x.Prefix, Prefix)
            .Add(x => x.Suffix, Suffix)
            .Add(x => x.InProgress, true));

        var root = cut.Find("div");

        Assert.Contains("prefix", root.ClassList);
        Assert.Equal("progress", root.Children[0].TagName.ToLowerInvariant());
        Assert.Contains("circle", root.Children[0].ClassList);
        Assert.DoesNotContain("prefix", root.TextContent);
        Assert.Contains("suffix", root.TextContent);
    }
}
