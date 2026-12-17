namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Common;
using BeerCss.Blazor.Components.Dialogs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Xunit;

/// <summary>
/// The state a dialog moves through, which no story can show: the visual suite captures an open
/// dialog, never the parameter change that opens or closes it, the provider's list behind it, or the
/// overlay that list decides to render.
/// </summary>
public sealed class DialogTests : BunitContext
{
    /// <summary>Long enough for a parameters-set round trip, short enough to fail fast.</summary>
    private static readonly TimeSpan WaitLimit = TimeSpan.FromSeconds(5);

    private static RenderFragment Text(string value) => builder => builder.AddContent(0, value);

    private IRenderedComponent<DialogProvider> RenderProvider(RenderFragment content) =>
        Render<DialogProvider>(provider => provider.AddChildContent(content));

    private static int BuildDefault(
        RenderTreeBuilder builder,
        int sequence,
        bool open,
        RenderFragment? nav = null,
        bool fullScreen = false,
        bool overlayBlur = false,
        bool navNoSpace = false,
        bool titleNoSpace = false)
    {
        builder.OpenComponent<Default>(sequence++);
        builder.AddAttribute(sequence++, nameof(Default.Open), open);
        builder.AddAttribute(sequence++, nameof(Default.Title), Text("I am title"));
        builder.AddAttribute(sequence++, nameof(Default.Content), Text("I am dialog content"));
        builder.AddAttribute(sequence++, nameof(Default.FullScreen), fullScreen);
        builder.AddAttribute(sequence++, nameof(Default.OverlayBlur), overlayBlur);
        builder.AddAttribute(sequence++, nameof(Default.NavNoSpace), navNoSpace);
        builder.AddAttribute(sequence++, nameof(Default.TitleNoSpace), titleNoSpace);

        if (nav is not null)
        {
            builder.AddAttribute(sequence++, nameof(Default.Nav), nav);
        }

        builder.CloseComponent();
        return sequence;
    }

    private static int BuildModal(RenderTreeBuilder builder, int sequence, bool open, bool fullScreen)
    {
        builder.OpenComponent<Modal>(sequence++);
        builder.AddAttribute(sequence++, nameof(Modal.Open), open);
        builder.AddAttribute(sequence++, nameof(Modal.Title), Text("I am title"));
        builder.AddAttribute(sequence++, nameof(Modal.Content), Text("I am dialog content"));
        builder.AddAttribute(sequence++, nameof(Modal.FullScreen), fullScreen);
        builder.CloseComponent();
        return sequence;
    }

    private static int BuildSheet(RenderTreeBuilder builder, int sequence, bool open, Direction direction)
    {
        builder.OpenComponent<Sheet>(sequence++);
        builder.AddAttribute(sequence++, nameof(Sheet.Open), open);
        builder.AddAttribute(sequence++, nameof(Sheet.Content), Text("I am dialog content"));
        builder.AddAttribute(sequence++, nameof(Sheet.Direction), direction);
        builder.CloseComponent();
        return sequence;
    }

    [Fact]
    public void ClosedDialogRendersNothing()
    {
        var cut = RenderProvider(builder => BuildDefault(builder, 0, open: false));

        Assert.Empty(cut.FindAll("dialog"));
        Assert.Empty(cut.FindAll(".overlay"));
    }

    [Fact]
    public void OpenDialogRendersItsChrome()
    {
        var cut = RenderProvider(builder => BuildDefault(builder, 0, open: true, nav: Text("Me do")));

        var dialog = cut.WaitForElement("dialog", WaitLimit);

        // `active` is what BeerCSS shows and hides the dialog with: the element is only in the DOM
        // while the provider holds it, so the class and the element arrive together.
        Assert.Contains("active", dialog.ClassList);
        Assert.Equal("I am title", dialog.QuerySelector("h5")?.TextContent);
        Assert.Equal("I am dialog content", dialog.QuerySelector("div")?.TextContent);
        Assert.Equal("Me do", dialog.QuerySelector("nav")?.TextContent);
        Assert.Single(cut.FindAll(".overlay"));
    }

    [Fact]
    public void ClosingRemovesTheDialogAndTheOverlay()
    {
        var open = true;
        var cut = RenderProvider(builder => BuildDefault(builder, 0, open));
        cut.WaitForElement("dialog", WaitLimit);

        // No new parameters: re-rendering the provider re-invokes its ChildContent, which builds the
        // dialog again with `open` now false, and that is what removes it from the provider's list.
        open = false;
        cut.Render(parameters => { });

        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll("dialog")), WaitLimit);
        Assert.Empty(cut.FindAll(".overlay"));
    }

    [Fact]
    public void OpenDialogsShareOneOverlay()
    {
        var cut = RenderProvider(builder =>
        {
            var sequence = BuildDefault(builder, 0, open: true);
            BuildModal(builder, sequence, open: true, fullScreen: false);
        });

        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("dialog").Count), WaitLimit);

        // The overlay belongs to the provider, not the dialog, so two open dialogs still dim the
        // page once.
        Assert.Single(cut.FindAll(".overlay"));
    }

    [Fact]
    public void ModalCarriesItsClassButNotMax()
    {
        var cut = RenderProvider(builder => BuildModal(builder, 0, open: true, fullScreen: false));

        var dialog = cut.WaitForElement("dialog", WaitLimit);

        // No stylesheet rule defines `modal`, but BeerCSS's script reads it to open the dialog
        // with `showModal()`, so a modal carries the class even when it is not full screen.
        Assert.Contains("modal", dialog.ClassList);
        Assert.DoesNotContain("max", dialog.ClassList);
    }

    [Fact]
    public void FullScreenModalAddsMax()
    {
        var cut = RenderProvider(builder => BuildModal(builder, 0, open: true, fullScreen: true));

        var dialog = cut.WaitForElement("dialog", WaitLimit);

        Assert.Contains("modal", dialog.ClassList);
        Assert.Contains("max", dialog.ClassList);
    }

    [Fact]
    public void SheetCarriesItsDirection()
    {
        var cut = RenderProvider(builder => BuildSheet(builder, 0, open: true, direction: Direction.Left));

        var dialog = cut.WaitForElement("dialog", WaitLimit);

        Assert.Contains("left", dialog.ClassList);
    }

    [Fact]
    public void FullScreenDefaultAddsMax()
    {
        var cut = RenderProvider(builder => BuildDefault(builder, 0, open: true, fullScreen: true));

        var dialog = cut.WaitForElement("dialog", WaitLimit);

        Assert.Contains("max", dialog.ClassList);
    }

    [Fact]
    public void OverlayIsNotBlurredByDefault()
    {
        var cut = RenderProvider(builder => BuildDefault(builder, 0, open: true));
        cut.WaitForElement(".overlay", WaitLimit);

        Assert.DoesNotContain("blur", cut.Find(".overlay").ClassList);
    }

    [Fact]
    public void OverlayBlurAddsBlurToTheSharedOverlay()
    {
        var cut = RenderProvider(builder => BuildDefault(builder, 0, open: true, overlayBlur: true));
        cut.WaitForElement(".overlay", WaitLimit);

        Assert.Contains("blur", cut.Find(".overlay").ClassList);
    }

    [Fact]
    public void TitleNoSpaceRemovesTheLargeSpaceFromTheTitle()
    {
        var cut = RenderProvider(builder => BuildDefault(builder, 0, open: true, titleNoSpace: true));
        var title = cut.WaitForElement("dialog h5", WaitLimit);

        Assert.DoesNotContain("large-space", title.ClassList);
    }

    [Fact]
    public void NavNoSpaceAddsNoSpaceToTheActionNav()
    {
        var cut = RenderProvider(builder => BuildDefault(builder, 0, open: true, nav: Text("Me do"), navNoSpace: true));
        var nav = cut.WaitForElement("dialog nav", WaitLimit);

        Assert.Contains("right-align", nav.ClassList);
        Assert.Contains("no-space", nav.ClassList);
    }

    [Fact]
    public void RawContentRendersWithoutTheProvidersWrapper()
    {
        var cut = RenderProvider(builder =>
        {
            builder.OpenComponent<Sheet>(0);
            builder.AddAttribute(1, nameof(Sheet.Open), true);
            builder.AddAttribute(2, nameof(Sheet.RawContent), true);
            builder.AddAttribute(3, nameof(Sheet.Content), Text("Raw content"));
            builder.CloseComponent();
        });

        var dialog = cut.WaitForElement("dialog", WaitLimit);

        Assert.Empty(dialog.QuerySelectorAll("div"));
        Assert.Equal("Raw content", dialog.TextContent);
    }

    [Fact]
    public void DialogWithoutAProviderFails()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            Render<Default>(dialog => dialog
                .Add(x => x.Title, Text("I am title"))
                .Add(x => x.Content, Text("I am dialog content"))));

        Assert.Contains("DialogProvider", exception.Message);
    }
}
