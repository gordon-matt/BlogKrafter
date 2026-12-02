using BlogKrafter.Taxonomy;
using Heroicsoft.NetForge.Components.Dialogs;
using Heroicsoft.NetForge.Components.Toasts;
using Heroicsoft.NetForge.Results;

namespace BlogKrafter.Components.Admin;

/// <summary>The editor's tag list. Tags can be renamed, which merges them when the new name already exists, or deleted. They are created by tagging a post.</summary>
public partial class TagsScreen
{
    private IReadOnlyList<TagDto>? tags;
    private string? loadError;

    [Inject]
    private IBlogTagService Tags { get; set; } = default!;

    [Inject]
    private IOptions<BlogKrafterOptions> Options { get; set; } = default!;

    [Inject]
    private BlogUrls Urls { get; set; } = default!;

    [Inject]
    private DialogService Dialogs { get; set; } = default!;

    [Inject]
    private ToastService Toasts { get; set; } = default!;

    /// <inheritdoc/>
    protected override Task OnInitializedAsync() => LoadAsync();

    private async Task LoadAsync()
    {
        var found = await Tags.ListAsync();
        tags = found.IsSuccess ? found.Value : null;
        loadError = found.IsSuccess ? null : found.GetDisplayMessage();
    }

    private async Task RenameAsync(TagDto tag)
    {
        string? name = await Dialogs.PromptAsync(
            L[BlogKrafterStrings.Admin.RenameTag],
            L[BlogKrafterStrings.Common.Name],
            tag.Name,
            L[BlogKrafterStrings.Common.Rename],
            description: L[BlogKrafterStrings.Admin.RenameHint],
            maxLength: 64);

        if (string.IsNullOrWhiteSpace(name) || string.Equals(name.Trim(), tag.Name, StringComparison.Ordinal))
        {
            return;
        }

        var renamed = await Tags.RenameAsync(tag.Id, name);
        if (!renamed.IsSuccess)
        {
            Toasts.ShowFailure(renamed);
            return;
        }

        Toasts.Success(renamed.Value.Id == tag.Id
            ? L[BlogKrafterStrings.Admin.RenamedTo, renamed.Value.Name]
            : L[BlogKrafterStrings.Admin.MergedInto, tag.Name, renamed.Value.Name]);
        await LoadAsync();
    }

    private async Task DeleteAsync(TagDto tag)
    {
        string posts = tag.PostCount switch
        {
            0 => L[BlogKrafterStrings.Admin.TagUnused],
            1 => L[BlogKrafterStrings.Admin.TagOnePost],
            _ => L[BlogKrafterStrings.Admin.TagManyPosts, tag.PostCount],
        };

        if (!await Dialogs.ConfirmAsync(L[BlogKrafterStrings.Admin.DeleteTagTitle], L[BlogKrafterStrings.Admin.DeleteNamedConfirm, tag.Name, posts], L[BlogKrafterStrings.Common.Delete], isDestructive: true))
        {
            return;
        }

        var deleted = await Tags.DeleteAsync(tag.Id);
        if (!deleted.IsSuccess)
        {
            Toasts.ShowFailure(deleted);
            return;
        }

        Toasts.Success(L[BlogKrafterStrings.Admin.DeletedNamed, tag.Name]);
        await LoadAsync();
    }
}