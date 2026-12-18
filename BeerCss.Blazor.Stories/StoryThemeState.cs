namespace BeerCss.Blazor.Stories;

using BeerCss.Blazor.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

/// <summary>
/// The light or dark mode shared by the story layout and the home story. The choice is saved in
/// browser storage, so it survives a reload and applies to every story in the same browser.
/// </summary>
public sealed class StoryThemeState
{
    private Task? _initialization;
    private IJSRuntime? _js;

    /// <summary>The mode currently rendered by the layout and the home story.</summary>
    public BeerMode Mode { get; private set; } = BeerMode.Light;

    /// <summary>Raised after <see cref="Mode"/> changes.</summary>
    public event Action? Changed;

    /// <summary>Loads the URL mode once, or the saved browser choice when the URL has no mode.</summary>
    public Task InitializeAsync(IJSRuntime js, NavigationManager navigation)
    {
        _js = js;
        return _initialization ??= InitializeCoreAsync(js, navigation);
    }

    /// <summary>Changes the mode and saves the choice in browser storage.</summary>
    public async Task SetModeAsync(BeerMode mode)
    {
        Mode = mode;
        Changed?.Invoke();

        if (_js is null)
        {
            return;
        }

        try
        {
            await _js.InvokeVoidAsync("homeStory.saveDark", mode == BeerMode.Dark);
        }
        catch (JSException)
        {
        }
        catch (OperationCanceledException)
        {
        }
    }

    /// <summary>Switches between light and dark mode.</summary>
    public Task ToggleAsync() =>
        SetModeAsync(Mode == BeerMode.Dark ? BeerMode.Light : BeerMode.Dark);

    private async Task InitializeCoreAsync(IJSRuntime js, NavigationManager navigation)
    {
        var queryMode = StoryQuery.TryReadMode(navigation);
        if (queryMode is not null)
        {
            Mode = queryMode.Value;
            return;
        }

        try
        {
            var stored = await js.InvokeAsync<bool?>("homeStory.getStoredDark");
            if (stored is not null)
            {
                Mode = stored.Value ? BeerMode.Dark : BeerMode.Light;
            }
        }
        catch (JSException)
        {
        }
        catch (OperationCanceledException)
        {
        }
    }
}
