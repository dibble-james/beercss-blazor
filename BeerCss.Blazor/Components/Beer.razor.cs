namespace BeerCss.Blazor.Components;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

/// <summary>
/// The app's root: renders BeerCSS's page grid with an optional navigation rail and app bar,
/// paints the selected palette into the page and cascades it to its content. <see cref="Mode"/>
/// defaults to <see cref="BeerMode.Light"/>; with <see cref="BeerMode.Dark"/>, <see cref="DarkTheme"/>
/// is the palette, falling back to the built-in <see cref="BeerTheme.Dark"/>. <see cref="BeerMode.System"/>
/// follows the operating system's <c>prefers-color-scheme</c> between the same two palettes. With
/// <see cref="AutoLoad"/> on (the default) the component also adds the bundled scoped stylesheet to
/// the page head and imports <c>beer.min.js</c> after the first render.
/// </summary>
public partial class Beer : IAsyncDisposable
{
    [Inject]
    private IJSRuntime JS { get; set; } = default!;

    private IJSObjectReference? _module;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender || !AutoLoad)
        {
            return;
        }

        _module = await JS.InvokeAsync<IJSObjectReference>(
            "import", "./_content/BeerCss.Blazor/Components/Beer.razor.js");
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is null)
        {
            return;
        }

        try
        {
            await _module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
        }
        finally
        {
            GC.SuppressFinalize(this);
        }
    }
}
