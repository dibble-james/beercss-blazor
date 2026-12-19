namespace BeerCss.Blazor.Components.Dialogs;

using BlazorComponentUtilities;
using Microsoft.AspNetCore.Components;

/// <summary>
/// The behaviour shared by the dialog components that a <see cref="DialogProvider"/> holds:
/// opening and closing through the provider, the shared overlay and the dialog's trailing options.
/// </summary>
public abstract class Dialog : ComponentBase
{
    private bool isOpen;

    /// <summary>
    /// The dialog's body. The provider wraps it in a <c>div</c> unless <see cref="RawContent"/> is
    /// set.
    /// </summary>
    [Parameter, EditorRequired]
    public required RenderFragment Content { get; set; }

    /// <summary>
    /// Opens the dialog while true. Changing it adds or removes the dialog from its provider and
    /// shows or hides the shared overlay.
    /// </summary>
    [Parameter]
    public bool Open { get; set; }

    /// <summary>
    /// Adds BeerCSS's <c>blur</c> to the shared overlay while this dialog is open, for the site's
    /// custom-overlay dialog. Off by default.
    /// </summary>
    [Parameter]
    public bool OverlayBlur { get; set; }

    /// <summary>
    /// Renders <see cref="Content"/> directly inside the dialog, without the provider's wrapping
    /// <c>div</c>. This is for a dialog whose own markup starts with its header or list, such as the
    /// navigation drawer. Off by default, so existing dialogs keep their wrapper.
    /// </summary>
    [Parameter]
    public bool RawContent { get; set; }

    /// <summary>
    /// Adds BeerCSS's <c>no-space</c> to the dialog's action <c>nav</c>, which keeps the two action
    /// buttons beside each other. Off by default.
    /// </summary>
    [Parameter]
    public bool NavNoSpace { get; set; }

    /// <summary>
    /// Drops the provider's <c>large-space</c> from the dialog title, for the site's plain title
    /// <c>h5</c>. Off by default, so existing dialogs keep the spacing class.
    /// </summary>
    [Parameter]
    public bool TitleNoSpace { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object> AdditionalAttributes { get; set; } = new Dictionary<string, object>();

    public virtual CssBuilder CssClass => new CssBuilder()
        .AddClass("active", this.Open)
        .AddClassFromAttributes(this.AdditionalAttributes);

    [CascadingParameter]
    public DialogProvider? Provider { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        if (this.Provider is null)
        {
            throw new InvalidOperationException("Dialog used without a parent DialogProvider");
        }

        if (this.Open && this.isOpen != this.Open)
        {
            this.isOpen = true;
            await this.Provider.AddDialog(this);
        }
        else if (!this.Open && this.isOpen != this.Open)
        {
            this.isOpen = false;
            await this.Provider.RemoveDialog(this);
        }
    }
}