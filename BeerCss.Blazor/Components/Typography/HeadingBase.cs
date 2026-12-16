namespace BeerCss.Blazor.Components.Typography;

using BeerCss.Blazor.Common;
using BlazorComponentUtilities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

/// <summary>
/// The parameters, the class building and the element rendering shared by <see cref="Heading"/> and
/// the <c>H1</c>–<c>H6</c> wrappers. A subclass only says which scale it renders and, if it can
/// change element, which element is being rendered; this type owns the surface and the
/// <c>h{level}</c>/<c>small</c>/alignment classes, so no subclass reaches into another to get them.
/// </summary>
public abstract class HeadingBase : ComponentBase
{
    /// <summary>
    /// The heading scale the rendered element's tag implies, 1 to 6: the default for
    /// <see cref="Scale"/>.
    /// </summary>
    protected abstract int HeadingLevel { get; }

    /// <summary>
    /// The element being rendered. The <c>h{level}</c> size class is only added when this is not the
    /// native heading for <see cref="Scale"/>, because the native tag is already sized by the tag
    /// itself. Defaults to the native heading for <see cref="HeadingLevel"/>.
    /// </summary>
    protected virtual string Element => $"h{HeadingLevel}";

    /// <summary>
    /// The type scale to render, 1 to 6, when the tag's own scale is not the one wanted:
    /// <c>&lt;H2 Scale="5"&gt;</c> renders <c>&lt;h2 class="h5"&gt;</c>. The class is only added
    /// when the element is not the native tag for that scale, so setting the value the tag already
    /// implies changes nothing.
    /// </summary>
    [Parameter]
    public int? Scale { get; set; }

    /// <summary>
    /// BeerCSS's heading alignment, <c>middle-align</c> or <c>center-align</c>.
    /// </summary>
    [Parameter]
    public HeadingAlignment Alignment { get; set; } = HeadingAlignment.Default;

    /// <summary>
    /// Renders the <c>small</c> variant of the heading scale.
    /// </summary>
    [Parameter]
    public bool Small { get; set; }

    /// <summary>
    /// Renders the <c>large</c> variant of the heading scale.
    /// </summary>
    [Parameter]
    public bool Large { get; set; }

    /// <summary>
    /// Stretches the heading across the free space of its flex row, BeerCSS's <c>max</c>. Off by
    /// default.
    /// </summary>
    [Parameter]
    public bool Max { get; set; }

    [Parameter, EditorRequired]
    public required RenderFragment ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object> AdditionalAttributes { get; set; } = new Dictionary<string, Object>();

    /// <summary>
    /// The scale whose <c>h{level}</c> class the element needs: <see cref="Scale"/> when set,
    /// otherwise the scale its tag implies.
    /// </summary>
    protected int EffectiveScale => Scale ?? HeadingLevel;

    /// <summary>
    /// The class for the element named by <see cref="Element"/>, including any <c>class</c> the
    /// caller passed.
    /// </summary>
    protected CssBuilder CssClass => new CssBuilder()
        .AddClass($"h{EffectiveScale}", Element != $"h{EffectiveScale}")
        .AddClass("max", Max)
        .AddClass(Alignment.ToCssClass())
        .AddClass("small", Small)
        .AddClass("large", Large)
        .AddClassFromAttributes(AdditionalAttributes);

    protected override void OnParametersSet()
    {
        if (Scale is < 1 or > 6)
        {
            throw new ArgumentOutOfRangeException(nameof(Scale), Scale, "Heading.Scale must be between 1 and 6.");
        }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0006:Do not use RenderTree types", Justification = "The heading components render the element their subclass chooses.")]
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        base.BuildRenderTree(builder);

        builder.OpenElement(0, Element);
        builder.AddMultipleAttributes(1, AdditionalAttributes);
        builder.AddAttribute(2, "class", CssClass);
        builder.AddContent(3, ChildContent);
        builder.CloseElement();
    }
}
