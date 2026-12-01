namespace BeerCss.Blazor.Tests;

using Bunit;
using BeerCss.Blazor.Components;
using Xunit;

/// <summary>
/// The lifecycle <c>Snackbar</c> and <c>SnackbarProvider</c> share, which the visual suite cannot
/// reach: its story captures an open snackbar and nothing else. These cover the two paths to
/// <see cref="Snackbar.Close"/> — the provider's timeout and the click — and the parameter guard.
/// </summary>
public sealed class SnackbarTests : BunitContext
{
    /// <summary>The one-second window <c>Close</c> waits before removing the snackbar.</summary>
    private static readonly TimeSpan CloseWindow = TimeSpan.FromSeconds(1);

    /// <summary>Long enough for the close window plus scheduling slack, short enough to fail fast.</summary>
    private static readonly TimeSpan WaitLimit = CloseWindow + TimeSpan.FromSeconds(9);

    private IRenderedComponent<SnackbarProvider> RenderSnackbar(TimeSpan timeout) =>
        Render<SnackbarProvider>(provider => provider.AddChildContent<Snackbar>(snackbar => snackbar
            .AddChildContent("Mmmm... Snacks...")
            .Add(x => x.Timeout, timeout)));

    [Fact]
    public void RendersTheSnackbarOpen()
    {
        var cut = RenderSnackbar(TimeSpan.FromMinutes(5));

        var snackbar = cut.WaitForElement(".snackbar", WaitLimit);

        Assert.Equal("active snackbar", snackbar.ClassName);
        Assert.Equal("Mmmm... Snacks...", snackbar.TextContent);
    }

    [Fact]
    public void NegativeTimeoutFailsNamingTheParameter()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => RenderSnackbar(TimeSpan.FromSeconds(-1)));

        Assert.Equal("Timeout", exception.ParamName);
    }

    [Fact]
    public async Task ClickingRemovesTheSnackbar()
    {
        var cut = RenderSnackbar(TimeSpan.FromMinutes(5));
        var snackbar = cut.WaitForElement(".snackbar", WaitLimit);

        snackbar.Click();

        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".snackbar")), WaitLimit);
        await Task.CompletedTask;
    }

    [Fact]
    public void ClickingCancelsThePendingTimeout()
    {
        var cut = RenderSnackbar(TimeSpan.FromMinutes(5));
        var snackbar = cut.FindComponent<Snackbar>().Instance;

        Assert.False(snackbar.CloseRequested.IsCancellationRequested);

        cut.WaitForElement(".snackbar", WaitLimit).Click();

        Assert.True(snackbar.CloseRequested.IsCancellationRequested);
    }

    [Fact]
    public async Task CloseIsIdempotent()
    {
        var cut = RenderSnackbar(TimeSpan.FromMinutes(5));
        var snackbar = cut.FindComponent<Snackbar>().Instance;
        cut.WaitForElement(".snackbar", WaitLimit);

        Task first = null!, second = null!;
        await cut.InvokeAsync(() => first = snackbar.Close());
        await cut.InvokeAsync(() => second = snackbar.Close());

        // One close, not two: the second caller is handed the task the first one started.
        Assert.Same(first, second);
        await cut.InvokeAsync(() => first);

        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".snackbar")), WaitLimit);
    }

    [Fact]
    public void TimeoutRemovesTheSnackbarWithoutAClick()
    {
        var cut = RenderSnackbar(TimeSpan.FromMilliseconds(50));

        cut.WaitForElement(".snackbar", WaitLimit);
        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".snackbar")), WaitLimit);
    }
}
