namespace BlogKrafter.Components.Admin;

/// <summary>A badge reading Draft, Scheduled, or Published.</summary>
public partial class StateBadge
{
    /// <summary>The state the badge shows.</summary>
    [Parameter]
    public PostState State { get; set; }

    [Inject]
    private IStringLocalizer L { get; set; } = default!;

    private string Label => State switch
    {
        PostState.Published => L[BlogKrafterStrings.Common.Published],
        PostState.Scheduled => L[BlogKrafterStrings.Common.Scheduled],
        _ => L[BlogKrafterStrings.Common.Draft],
    };

    private string CssClass => State switch
    {
        PostState.Published => "nf-badge-success",
        PostState.Scheduled => "nf-badge-info",
        _ => "nf-badge-muted",
    };
}