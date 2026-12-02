namespace BlogKrafter.Localization;

/// <summary>Catalog keys for the text BlogKrafter shows. The values are keys, not English.</summary>
public static class BlogKrafterStrings
{
    /// <summary>The prefix on every key, including the slash.</summary>
    public const string Prefix = "BlogKrafter/";

    /// <summary>Keys for this part of BlogKrafter.</summary>
    public static class Common
    {
        /// <summary>The save button. Catalog key <c>BlogKrafter/Common.Save</c>.</summary>
        public const string Save = Prefix + "Common.Save";

        /// <summary>The save button while a save is in progress. Catalog key <c>BlogKrafter/Common.Saving</c>.</summary>
        public const string Saving = Prefix + "Common.Saving";

        /// <summary>The cancel button. Catalog key <c>BlogKrafter/Common.Cancel</c>.</summary>
        public const string Cancel = Prefix + "Common.Cancel";

        /// <summary>The delete button. Catalog key <c>BlogKrafter/Common.Delete</c>.</summary>
        public const string Delete = Prefix + "Common.Delete";

        /// <summary>The edit button. Catalog key <c>BlogKrafter/Common.Edit</c>.</summary>
        public const string Edit = Prefix + "Common.Edit";

        /// <summary>The view button. Catalog key <c>BlogKrafter/Common.View</c>.</summary>
        public const string View = Prefix + "Common.View";

        /// <summary>The preview button. Catalog key <c>BlogKrafter/Common.Preview</c>.</summary>
        public const string Preview = Prefix + "Common.Preview";

        /// <summary>The rename button. Catalog key <c>BlogKrafter/Common.Rename</c>.</summary>
        public const string Rename = Prefix + "Common.Rename";

        /// <summary>The search button. Catalog key <c>BlogKrafter/Common.Search</c>.</summary>
        public const string Search = Prefix + "Common.Search";

        /// <summary>The filter that shows every post. Catalog key <c>BlogKrafter/Common.All</c>.</summary>
        public const string All = Prefix + "Common.All";

        /// <summary>The empty category choice. Catalog key <c>BlogKrafter/Common.None</c>.</summary>
        public const string None = Prefix + "Common.None";

        /// <summary>The name field. Catalog key <c>BlogKrafter/Common.Name</c>.</summary>
        public const string Name = Prefix + "Common.Name";

        /// <summary>The address field. Catalog key <c>BlogKrafter/Common.Address</c>.</summary>
        public const string Address = Prefix + "Common.Address";

        /// <summary>The description field. Catalog key <c>BlogKrafter/Common.Description</c>.</summary>
        public const string Description = Prefix + "Common.Description";

        /// <summary>The sort-order field. Catalog key <c>BlogKrafter/Common.Order</c>.</summary>
        public const string Order = Prefix + "Common.Order";

        /// <summary>The author label. Catalog key <c>BlogKrafter/Common.Author</c>.</summary>
        public const string Author = Prefix + "Common.Author";

        /// <summary>The created label. Catalog key <c>BlogKrafter/Common.Created</c>.</summary>
        public const string Created = Prefix + "Common.Created";

        /// <summary>The updated label. Catalog key <c>BlogKrafter/Common.Updated</c>.</summary>
        public const string Updated = Prefix + "Common.Updated";

        /// <summary>The title field or column. Catalog key <c>BlogKrafter/Common.Title</c>.</summary>
        public const string Title = Prefix + "Common.Title";

        /// <summary>The status label. Catalog key <c>BlogKrafter/Common.Status</c>.</summary>
        public const string Status = Prefix + "Common.Status";

        /// <summary>The screen-reader name of the action column. Catalog key <c>BlogKrafter/Common.Actions</c>.</summary>
        public const string Actions = Prefix + "Common.Actions";

        /// <summary>The posts label. Catalog key <c>BlogKrafter/Common.Posts</c>.</summary>
        public const string Posts = Prefix + "Common.Posts";

        /// <summary>The categories label. Catalog key <c>BlogKrafter/Common.Categories</c>.</summary>
        public const string Categories = Prefix + "Common.Categories";

        /// <summary>The tags label. Catalog key <c>BlogKrafter/Common.Tags</c>.</summary>
        public const string Tags = Prefix + "Common.Tags";

        /// <summary>The category label. Catalog key <c>BlogKrafter/Common.Category</c>.</summary>
        public const string Category = Prefix + "Common.Category";

        /// <summary>The tag label. Catalog key <c>BlogKrafter/Common.Tag</c>.</summary>
        public const string Tag = Prefix + "Common.Tag";

        /// <summary>A draft post. Catalog key <c>BlogKrafter/Common.Draft</c>.</summary>
        public const string Draft = Prefix + "Common.Draft";

        /// <summary>The drafts filter. Catalog key <c>BlogKrafter/Common.Drafts</c>.</summary>
        public const string Drafts = Prefix + "Common.Drafts";

        /// <summary>A scheduled post. Catalog key <c>BlogKrafter/Common.Scheduled</c>.</summary>
        public const string Scheduled = Prefix + "Common.Scheduled";

        /// <summary>A published post, or the published column. Catalog key <c>BlogKrafter/Common.Published</c>.</summary>
        public const string Published = Prefix + "Common.Published";

        /// <summary>The featured badge. Catalog key <c>BlogKrafter/Common.Featured</c>.</summary>
        public const string Featured = Prefix + "Common.Featured";
    }

    /// <summary>Keys for this part of BlogKrafter.</summary>
    public static class Nav
    {
        /// <summary>The menu item for the editor. Catalog key <c>BlogKrafter/Nav.Blog</c>.</summary>
        public const string Blog = Prefix + "Nav.Blog";

        /// <summary>The link that opens the public blog. Catalog key <c>BlogKrafter/Nav.ViewBlog</c>.</summary>
        public const string ViewBlog = Prefix + "Nav.ViewBlog";

        /// <summary>The accessible name of the editor navigation. Catalog key <c>BlogKrafter/Nav.BlogEditor</c>.</summary>
        public const string BlogEditor = Prefix + "Nav.BlogEditor";
    }

    /// <summary>Keys for this part of BlogKrafter.</summary>
    public static class Public
    {
        /// <summary>Shown while a post is loading. Catalog key <c>BlogKrafter/Public.LoadingPost</c>.</summary>
        public const string LoadingPost = Prefix + "Public.LoadingPost";

        /// <summary>Shown while a post list is loading. Catalog key <c>BlogKrafter/Public.LoadingPosts</c>.</summary>
        public const string LoadingPosts = Prefix + "Public.LoadingPosts";

        /// <summary>Shown while the archive is loading. Catalog key <c>BlogKrafter/Public.LoadingArchive</c>.</summary>
        public const string LoadingArchive = Prefix + "Public.LoadingArchive";

        /// <summary>Shown when a short list has no posts. Catalog key <c>BlogKrafter/Public.NoPostsYet</c>.</summary>
        public const string NoPostsYet = Prefix + "Public.NoPostsYet";

        /// <summary>The empty public list title. Catalog key <c>BlogKrafter/Public.NoPostsPublic</c>.</summary>
        public const string NoPostsPublic = Prefix + "Public.NoPostsPublic";

        /// <summary>The empty public list body. Catalog key <c>BlogKrafter/Public.PublishedWillAppear</c>.</summary>
        public const string PublishedWillAppear = Prefix + "Public.PublishedWillAppear";

        /// <summary>The link to the rest of the posts. Catalog key <c>BlogKrafter/Public.MorePosts</c>.</summary>
        public const string MorePosts = Prefix + "Public.MorePosts";

        /// <summary>The default heading of the recent-posts list. Catalog key <c>BlogKrafter/Public.LatestPosts</c>.</summary>
        public const string LatestPosts = Prefix + "Public.LatestPosts";

        /// <summary>The reading time. {0} is the number of minutes. Catalog key <c>BlogKrafter/Public.MinRead</c>.</summary>
        public const string MinRead = Prefix + "Public.MinRead";

        /// <summary>The previous post. Catalog key <c>BlogKrafter/Public.Previous</c>.</summary>
        public const string Previous = Prefix + "Public.Previous";

        /// <summary>The next post. Catalog key <c>BlogKrafter/Public.Next</c>.</summary>
        public const string Next = Prefix + "Public.Next";

        /// <summary>The related-posts heading. Catalog key <c>BlogKrafter/Public.Related</c>.</summary>
        public const string Related = Prefix + "Public.Related";

        /// <summary>The table-of-contents heading. Catalog key <c>BlogKrafter/Public.OnThisPage</c>.</summary>
        public const string OnThisPage = Prefix + "Public.OnThisPage";

        /// <summary>The comments section. Catalog key <c>BlogKrafter/Public.Comments</c>.</summary>
        public const string Comments = Prefix + "Public.Comments";

        /// <summary>The accessible name of the search box. Catalog key <c>BlogKrafter/Public.SearchPosts</c>.</summary>
        public const string SearchPosts = Prefix + "Public.SearchPosts";

        /// <summary>The search box placeholder. Catalog key <c>BlogKrafter/Public.SearchPlaceholder</c>.</summary>
        public const string SearchPlaceholder = Prefix + "Public.SearchPlaceholder";

        /// <summary>The sidebar heading for extra links. Catalog key <c>BlogKrafter/Public.More</c>.</summary>
        public const string More = Prefix + "Public.More";

        /// <summary>The link to the archive. Catalog key <c>BlogKrafter/Public.ArchiveLink</c>.</summary>
        public const string ArchiveLink = Prefix + "Public.ArchiveLink";

        /// <summary>The RSS link. Catalog key <c>BlogKrafter/Public.Rss</c>.</summary>
        public const string Rss = Prefix + "Public.Rss";

        /// <summary>The Atom link. Catalog key <c>BlogKrafter/Public.Atom</c>.</summary>
        public const string Atom = Prefix + "Public.Atom";

        /// <summary>The archive page title. Catalog key <c>BlogKrafter/Public.Archive</c>.</summary>
        public const string Archive = Prefix + "Public.Archive";

        /// <summary>The link back to every post. Catalog key <c>BlogKrafter/Public.AllPosts</c>.</summary>
        public const string AllPosts = Prefix + "Public.AllPosts";

        /// <summary>The link that clears a search. Catalog key <c>BlogKrafter/Public.ClearSearch</c>.</summary>
        public const string ClearSearch = Prefix + "Public.ClearSearch";

        /// <summary>Shown when a search or filter matches nothing. Catalog key <c>BlogKrafter/Public.NoMatch</c>.</summary>
        public const string NoMatch = Prefix + "Public.NoMatch";

        /// <summary>The public empty-search body. Catalog key <c>BlogKrafter/Public.TryOtherWords</c>.</summary>
        public const string TryOtherWords = Prefix + "Public.TryOtherWords";

        /// <summary>The admin empty-search body. Catalog key <c>BlogKrafter/Public.ChangeFilter</c>.</summary>
        public const string ChangeFilter = Prefix + "Public.ChangeFilter";

        /// <summary>The empty archive title. Catalog key <c>BlogKrafter/Public.ArchiveEmpty</c>.</summary>
        public const string ArchiveEmpty = Prefix + "Public.ArchiveEmpty";

        /// <summary>The empty archive body. Catalog key <c>BlogKrafter/Public.ArchiveEmptyBody</c>.</summary>
        public const string ArchiveEmptyBody = Prefix + "Public.ArchiveEmptyBody";

        /// <summary>Shown when a post cannot be read. Catalog key <c>BlogKrafter/Public.PostFailed</c>.</summary>
        public const string PostFailed = Prefix + "Public.PostFailed";

        /// <summary>Shown when a post list cannot be read. Catalog key <c>BlogKrafter/Public.PostsFailed</c>.</summary>
        public const string PostsFailed = Prefix + "Public.PostsFailed";

        /// <summary>Shown when the archive cannot be read. Catalog key <c>BlogKrafter/Public.ArchiveFailed</c>.</summary>
        public const string ArchiveFailed = Prefix + "Public.ArchiveFailed";

        /// <summary>The preview notice for a draft. Catalog key <c>BlogKrafter/Public.PreviewDraft</c>.</summary>
        public const string PreviewDraft = Prefix + "Public.PreviewDraft";

        /// <summary>The preview notice for a scheduled post. Catalog key <c>BlogKrafter/Public.PreviewScheduled</c>.</summary>
        public const string PreviewScheduled = Prefix + "Public.PreviewScheduled";

        /// <summary>The preview banner. {0} is the draft or scheduled reason. Catalog key <c>BlogKrafter/Public.PreviewLabel</c>.</summary>
        public const string PreviewLabel = Prefix + "Public.PreviewLabel";

        /// <summary>The preview explanation. Catalog key <c>BlogKrafter/Public.PreviewNotice</c>.</summary>
        public const string PreviewNotice = Prefix + "Public.PreviewNotice";

        /// <summary>The accessible name of the sidebar. Catalog key <c>BlogKrafter/Public.BrowseBlog</c>.</summary>
        public const string BrowseBlog = Prefix + "Public.BrowseBlog";

        /// <summary>The accessible name of the previous and next links. Catalog key <c>BlogKrafter/Public.MorePostsNav</c>.</summary>
        public const string MorePostsNav = Prefix + "Public.MorePostsNav";

        /// <summary>The count when there is one post. Catalog key <c>BlogKrafter/Public.OnePost</c>.</summary>
        public const string OnePost = Prefix + "Public.OnePost";

        /// <summary>The count when there are several posts. {0} is the number. Catalog key <c>BlogKrafter/Public.ManyPosts</c>.</summary>
        public const string ManyPosts = Prefix + "Public.ManyPosts";

        /// <summary>The pager. {0} is the page and {1} is the last page. Catalog key <c>BlogKrafter/Public.PageOf</c>.</summary>
        public const string PageOf = Prefix + "Public.PageOf";

        /// <summary>The link to newer posts. Catalog key <c>BlogKrafter/Public.Newer</c>.</summary>
        public const string Newer = Prefix + "Public.Newer";

        /// <summary>The link to older posts. Catalog key <c>BlogKrafter/Public.Older</c>.</summary>
        public const string Older = Prefix + "Public.Older";

        /// <summary>The accessible name of the pager. Catalog key <c>BlogKrafter/Public.Pages</c>.</summary>
        public const string Pages = Prefix + "Public.Pages";
    }

    /// <summary>Keys for this part of BlogKrafter.</summary>
    public static class Admin
    {
        /// <summary>The posts screen introduction. Catalog key <c>BlogKrafter/Admin.PostsIntro</c>.</summary>
        public const string PostsIntro = Prefix + "Admin.PostsIntro";

        /// <summary>The button and title for a new post. Catalog key <c>BlogKrafter/Admin.NewPost</c>.</summary>
        public const string NewPost = Prefix + "Admin.NewPost";

        /// <summary>The button on an empty post list. Catalog key <c>BlogKrafter/Admin.WriteFirst</c>.</summary>
        public const string WriteFirst = Prefix + "Admin.WriteFirst";

        /// <summary>The accessible name of the post filters. Catalog key <c>BlogKrafter/Admin.Show</c>.</summary>
        public const string Show = Prefix + "Admin.Show";

        /// <summary>The admin search placeholder. Catalog key <c>BlogKrafter/Admin.SearchTitles</c>.</summary>
        public const string SearchTitles = Prefix + "Admin.SearchTitles";

        /// <summary>The empty admin list title. Catalog key <c>BlogKrafter/Admin.NoPostsAdmin</c>.</summary>
        public const string NoPostsAdmin = Prefix + "Admin.NoPostsAdmin";

        /// <summary>The empty admin list body. Catalog key <c>BlogKrafter/Admin.StartWithTitle</c>.</summary>
        public const string StartWithTitle = Prefix + "Admin.StartWithTitle";

        /// <summary>The published date column. Catalog key <c>BlogKrafter/Admin.PublishedOn</c>.</summary>
        public const string PublishedOn = Prefix + "Admin.PublishedOn";

        /// <summary>The updated date column. Catalog key <c>BlogKrafter/Admin.UpdatedOn</c>.</summary>
        public const string UpdatedOn = Prefix + "Admin.UpdatedOn";

        /// <summary>The delete-post confirmation title. Catalog key <c>BlogKrafter/Admin.DeletePostTitle</c>.</summary>
        public const string DeletePostTitle = Prefix + "Admin.DeletePostTitle";

        /// <summary>The delete-post confirmation. {0} is the title. Catalog key <c>BlogKrafter/Admin.DeletePostConfirm</c>.</summary>
        public const string DeletePostConfirm = Prefix + "Admin.DeletePostConfirm";

        /// <summary>The toast after deleting a named item. {0} is the name. Catalog key <c>BlogKrafter/Admin.DeletedNamed</c>.</summary>
        public const string DeletedNamed = Prefix + "Admin.DeletedNamed";

        /// <summary>The accessible name of a view button. {0} is the name. Catalog key <c>BlogKrafter/Admin.ViewNamed</c>.</summary>
        public const string ViewNamed = Prefix + "Admin.ViewNamed";

        /// <summary>The accessible name of an edit button. {0} is the name. Catalog key <c>BlogKrafter/Admin.EditNamed</c>.</summary>
        public const string EditNamed = Prefix + "Admin.EditNamed";

        /// <summary>The accessible name of a delete button. {0} is the name. Catalog key <c>BlogKrafter/Admin.DeleteNamed</c>.</summary>
        public const string DeleteNamed = Prefix + "Admin.DeleteNamed";

        /// <summary>The accessible name of a preview button. {0} is the name. Catalog key <c>BlogKrafter/Admin.PreviewNamed</c>.</summary>
        public const string PreviewNamed = Prefix + "Admin.PreviewNamed";

        /// <summary>The title when editing an existing post. Catalog key <c>BlogKrafter/Admin.EditPost</c>.</summary>
        public const string EditPost = Prefix + "Admin.EditPost";

        /// <summary>Shown when the editor cannot open a post. Catalog key <c>BlogKrafter/Admin.PostOpenFailed</c>.</summary>
        public const string PostOpenFailed = Prefix + "Admin.PostOpenFailed";

        /// <summary>The link back to the post list. Catalog key <c>BlogKrafter/Admin.BackToPosts</c>.</summary>
        public const string BackToPosts = Prefix + "Admin.BackToPosts";

        /// <summary>The button that saves a draft. Catalog key <c>BlogKrafter/Admin.SaveDraft</c>.</summary>
        public const string SaveDraft = Prefix + "Admin.SaveDraft";

        /// <summary>The button that schedules a post. Catalog key <c>BlogKrafter/Admin.Schedule</c>.</summary>
        public const string Schedule = Prefix + "Admin.Schedule";

        /// <summary>The button that updates a live post. Catalog key <c>BlogKrafter/Admin.Update</c>.</summary>
        public const string Update = Prefix + "Admin.Update";

        /// <summary>The button that publishes a post. Catalog key <c>BlogKrafter/Admin.Publish</c>.</summary>
        public const string Publish = Prefix + "Admin.Publish";

        /// <summary>The title placeholder. Catalog key <c>BlogKrafter/Admin.TitlePlaceholder</c>.</summary>
        public const string TitlePlaceholder = Prefix + "Admin.TitlePlaceholder";

        /// <summary>The summary field. Catalog key <c>BlogKrafter/Admin.Summary</c>.</summary>
        public const string Summary = Prefix + "Admin.Summary";

        /// <summary>The summary placeholder. Catalog key <c>BlogKrafter/Admin.SummaryPlaceholder</c>.</summary>
        public const string SummaryPlaceholder = Prefix + "Admin.SummaryPlaceholder";

        /// <summary>The publishing panel. Catalog key <c>BlogKrafter/Admin.Publishing</c>.</summary>
        public const string Publishing = Prefix + "Admin.Publishing";

        /// <summary>The publish-date field. {0} is the time zone. Catalog key <c>BlogKrafter/Admin.PublishDate</c>.</summary>
        public const string PublishDate = Prefix + "Admin.PublishDate";

        /// <summary>The hint for a draft. Catalog key <c>BlogKrafter/Admin.HintDraft</c>.</summary>
        public const string HintDraft = Prefix + "Admin.HintDraft";

        /// <summary>The hint when a post publishes immediately. Catalog key <c>BlogKrafter/Admin.HintNow</c>.</summary>
        public const string HintNow = Prefix + "Admin.HintNow";

        /// <summary>The hint for a scheduled post. {0} is the local date. Catalog key <c>BlogKrafter/Admin.HintScheduled</c>.</summary>
        public const string HintScheduled = Prefix + "Admin.HintScheduled";

        /// <summary>The hint for a live post. {0} is the local date. Catalog key <c>BlogKrafter/Admin.HintLive</c>.</summary>
        public const string HintLive = Prefix + "Admin.HintLive";

        /// <summary>The address placeholder for a post. Catalog key <c>BlogKrafter/Admin.AddressPlaceholder</c>.</summary>
        public const string AddressPlaceholder = Prefix + "Admin.AddressPlaceholder";

        /// <summary>The button that opens a published post. Catalog key <c>BlogKrafter/Admin.ViewPost</c>.</summary>
        public const string ViewPost = Prefix + "Admin.ViewPost";

        /// <summary>The hint beside a published post's view button. Catalog key <c>BlogKrafter/Admin.SavedPublishedHint</c>.</summary>
        public const string SavedPublishedHint = Prefix + "Admin.SavedPublishedHint";

        /// <summary>The hint beside an unpublished post's preview button. Catalog key <c>BlogKrafter/Admin.SavedUnpublishedHint</c>.</summary>
        public const string SavedUnpublishedHint = Prefix + "Admin.SavedUnpublishedHint";

        /// <summary>The organise panel. Catalog key <c>BlogKrafter/Admin.Organise</c>.</summary>
        public const string Organise = Prefix + "Admin.Organise";

        /// <summary>The cover-image panel. Catalog key <c>BlogKrafter/Admin.Cover</c>.</summary>
        public const string Cover = Prefix + "Admin.Cover";

        /// <summary>The details button and drawer title. Catalog key <c>BlogKrafter/Admin.Details</c>.</summary>
        public const string Details = Prefix + "Admin.Details";

        /// <summary>The search-metadata heading. Catalog key <c>BlogKrafter/Admin.SearchSharing</c>.</summary>
        public const string SearchSharing = Prefix + "Admin.SearchSharing";

        /// <summary>The search-title field. Catalog key <c>BlogKrafter/Admin.SearchTitle</c>.</summary>
        public const string SearchTitle = Prefix + "Admin.SearchTitle";

        /// <summary>The search-description field. Catalog key <c>BlogKrafter/Admin.SearchDescription</c>.</summary>
        public const string SearchDescription = Prefix + "Admin.SearchDescription";

        /// <summary>The search-description placeholder. Catalog key <c>BlogKrafter/Admin.SearchDescriptionPlaceholder</c>.</summary>
        public const string SearchDescriptionPlaceholder = Prefix + "Admin.SearchDescriptionPlaceholder";

        /// <summary>The canonical-address field. Catalog key <c>BlogKrafter/Admin.Canonical</c>.</summary>
        public const string Canonical = Prefix + "Admin.Canonical";

        /// <summary>The canonical-address placeholder. Catalog key <c>BlogKrafter/Admin.CanonicalPlaceholder</c>.</summary>
        public const string CanonicalPlaceholder = Prefix + "Admin.CanonicalPlaceholder";

        /// <summary>The display heading. Catalog key <c>BlogKrafter/Admin.Display</c>.</summary>
        public const string Display = Prefix + "Admin.Display";

        /// <summary>The featured checkbox. Catalog key <c>BlogKrafter/Admin.Feature</c>.</summary>
        public const string Feature = Prefix + "Admin.Feature";

        /// <summary>The comments checkbox. Catalog key <c>BlogKrafter/Admin.AllowComments</c>.</summary>
        public const string AllowComments = Prefix + "Admin.AllowComments";

        /// <summary>The history heading. Catalog key <c>BlogKrafter/Admin.History</c>.</summary>
        public const string History = Prefix + "Admin.History";

        /// <summary>The confirmation title and button for switching editors. Catalog key <c>BlogKrafter/Admin.ChangeEditor</c>.</summary>
        public const string ChangeEditor = Prefix + "Admin.ChangeEditor";

        /// <summary>The warning when switching from Markdown to rich text. Catalog key <c>BlogKrafter/Admin.ChangeToHtml</c>.</summary>
        public const string ChangeToHtml = Prefix + "Admin.ChangeToHtml";

        /// <summary>The warning when switching from rich text to Markdown. Catalog key <c>BlogKrafter/Admin.ChangeToMarkdown</c>.</summary>
        public const string ChangeToMarkdown = Prefix + "Admin.ChangeToMarkdown";

        /// <summary>The toast after converting to rich text. Catalog key <c>BlogKrafter/Admin.ConvertedHtml</c>.</summary>
        public const string ConvertedHtml = Prefix + "Admin.ConvertedHtml";

        /// <summary>The toast after switching to Markdown. Catalog key <c>BlogKrafter/Admin.SwitchedMarkdown</c>.</summary>
        public const string SwitchedMarkdown = Prefix + "Admin.SwitchedMarkdown";

        /// <summary>The button that inserts an image. Catalog key <c>BlogKrafter/Admin.InsertImage</c>.</summary>
        public const string InsertImage = Prefix + "Admin.InsertImage";

        /// <summary>The content label. Catalog key <c>BlogKrafter/Admin.Content</c>.</summary>
        public const string Content = Prefix + "Admin.Content";

        /// <summary>The accessible name of the editor switch. Catalog key <c>BlogKrafter/Admin.EditorGroup</c>.</summary>
        public const string EditorGroup = Prefix + "Admin.EditorGroup";

        /// <summary>The Markdown editor choice. Catalog key <c>BlogKrafter/Admin.Markdown</c>.</summary>
        public const string Markdown = Prefix + "Admin.Markdown";

        /// <summary>The rich-text editor choice. Catalog key <c>BlogKrafter/Admin.RichText</c>.</summary>
        public const string RichText = Prefix + "Admin.RichText";

        /// <summary>Shown when rich text is no longer available. Catalog key <c>BlogKrafter/Admin.WrittenHtml</c>.</summary>
        public const string WrittenHtml = Prefix + "Admin.WrittenHtml";

        /// <summary>Shown when Markdown is no longer available. Catalog key <c>BlogKrafter/Admin.WrittenMarkdown</c>.</summary>
        public const string WrittenMarkdown = Prefix + "Admin.WrittenMarkdown";

        /// <summary>The button that converts Markdown to rich text. Catalog key <c>BlogKrafter/Admin.ConvertRich</c>.</summary>
        public const string ConvertRich = Prefix + "Admin.ConvertRich";

        /// <summary>The accessible name of the HTML box. Catalog key <c>BlogKrafter/Admin.ContentHtml</c>.</summary>
        public const string ContentHtml = Prefix + "Admin.ContentHtml";

        /// <summary>The accessible name of the Markdown box. Catalog key <c>BlogKrafter/Admin.ContentMarkdown</c>.</summary>
        public const string ContentMarkdown = Prefix + "Admin.ContentMarkdown";

        /// <summary>Shown when the file picker cannot open. Catalog key <c>BlogKrafter/Admin.PickerFailed</c>.</summary>
        public const string PickerFailed = Prefix + "Admin.PickerFailed";

        /// <summary>The toast after publishing. {0} is the title. Catalog key <c>BlogKrafter/Admin.PublishedNamed</c>.</summary>
        public const string PublishedNamed = Prefix + "Admin.PublishedNamed";

        /// <summary>The toast after scheduling. {0} is the title and {1} is the date. Catalog key <c>BlogKrafter/Admin.ScheduledNamed</c>.</summary>
        public const string ScheduledNamed = Prefix + "Admin.ScheduledNamed";

        /// <summary>The toast after saving a draft. Catalog key <c>BlogKrafter/Admin.DraftSaved</c>.</summary>
        public const string DraftSaved = Prefix + "Admin.DraftSaved";

        /// <summary>The toast after deleting the open post. Catalog key <c>BlogKrafter/Admin.PostDeleted</c>.</summary>
        public const string PostDeleted = Prefix + "Admin.PostDeleted";

        /// <summary>Shown when the requested post does not exist. Catalog key <c>BlogKrafter/Admin.MissingPost</c>.</summary>
        public const string MissingPost = Prefix + "Admin.MissingPost";

        /// <summary>The cover-image address field. Catalog key <c>BlogKrafter/Admin.ImageUrl</c>.</summary>
        public const string ImageUrl = Prefix + "Admin.ImageUrl";

        /// <summary>The button that opens the file picker. Catalog key <c>BlogKrafter/Admin.Browse</c>.</summary>
        public const string Browse = Prefix + "Admin.Browse";

        /// <summary>The image description field. Catalog key <c>BlogKrafter/Admin.Alt</c>.</summary>
        public const string Alt = Prefix + "Admin.Alt";

        /// <summary>The image-description placeholder. Catalog key <c>BlogKrafter/Admin.AltPlaceholder</c>.</summary>
        public const string AltPlaceholder = Prefix + "Admin.AltPlaceholder";

        /// <summary>The button that clears the cover image. Catalog key <c>BlogKrafter/Admin.RemoveImage</c>.</summary>
        public const string RemoveImage = Prefix + "Admin.RemoveImage";

        /// <summary>The categories screen introduction. Catalog key <c>BlogKrafter/Admin.CategoriesIntro</c>.</summary>
        public const string CategoriesIntro = Prefix + "Admin.CategoriesIntro";

        /// <summary>Shown while categories load. Catalog key <c>BlogKrafter/Admin.LoadingCategories</c>.</summary>
        public const string LoadingCategories = Prefix + "Admin.LoadingCategories";

        /// <summary>Shown when categories cannot be read. Catalog key <c>BlogKrafter/Admin.CategoriesFailed</c>.</summary>
        public const string CategoriesFailed = Prefix + "Admin.CategoriesFailed";

        /// <summary>The empty categories title. Catalog key <c>BlogKrafter/Admin.NoCategories</c>.</summary>
        public const string NoCategories = Prefix + "Admin.NoCategories";

        /// <summary>The empty categories body. Catalog key <c>BlogKrafter/Admin.CategoryHint</c>.</summary>
        public const string CategoryHint = Prefix + "Admin.CategoryHint";

        /// <summary>The post-count column. Catalog key <c>BlogKrafter/Admin.PostsCount</c>.</summary>
        public const string PostsCount = Prefix + "Admin.PostsCount";

        /// <summary>The new-category title and button. Catalog key <c>BlogKrafter/Admin.NewCategory</c>.</summary>
        public const string NewCategory = Prefix + "Admin.NewCategory";

        /// <summary>The edit-category title. Catalog key <c>BlogKrafter/Admin.EditCategory</c>.</summary>
        public const string EditCategory = Prefix + "Admin.EditCategory";

        /// <summary>The category address placeholder. Catalog key <c>BlogKrafter/Admin.AddressFromName</c>.</summary>
        public const string AddressFromName = Prefix + "Admin.AddressFromName";

        /// <summary>The category description placeholder. Catalog key <c>BlogKrafter/Admin.DescriptionOptional</c>.</summary>
        public const string DescriptionOptional = Prefix + "Admin.DescriptionOptional";

        /// <summary>The order hint. Catalog key <c>BlogKrafter/Admin.OrderHint</c>.</summary>
        public const string OrderHint = Prefix + "Admin.OrderHint";

        /// <summary>The toast after adding a category. {0} is the name. Catalog key <c>BlogKrafter/Admin.AddedNamed</c>.</summary>
        public const string AddedNamed = Prefix + "Admin.AddedNamed";

        /// <summary>The toast after saving a category. {0} is the name. Catalog key <c>BlogKrafter/Admin.SavedNamed</c>.</summary>
        public const string SavedNamed = Prefix + "Admin.SavedNamed";

        /// <summary>The delete-category confirmation title. Catalog key <c>BlogKrafter/Admin.DeleteCategoryTitle</c>.</summary>
        public const string DeleteCategoryTitle = Prefix + "Admin.DeleteCategoryTitle";

        /// <summary>Shown when a category has no posts. Catalog key <c>BlogKrafter/Admin.DeleteCategoryNone</c>.</summary>
        public const string DeleteCategoryNone = Prefix + "Admin.DeleteCategoryNone";

        /// <summary>Shown when a category has one post. Catalog key <c>BlogKrafter/Admin.DeleteCategoryOne</c>.</summary>
        public const string DeleteCategoryOne = Prefix + "Admin.DeleteCategoryOne";

        /// <summary>Shown when a category has several posts. {0} is the count. Catalog key <c>BlogKrafter/Admin.DeleteCategoryMany</c>.</summary>
        public const string DeleteCategoryMany = Prefix + "Admin.DeleteCategoryMany";

        /// <summary>The delete confirmation. {0} is the name and {1} is the consequence. Catalog key <c>BlogKrafter/Admin.DeleteNamedConfirm</c>.</summary>
        public const string DeleteNamedConfirm = Prefix + "Admin.DeleteNamedConfirm";

        /// <summary>Shown while tags load. Catalog key <c>BlogKrafter/Admin.LoadingTags</c>.</summary>
        public const string LoadingTags = Prefix + "Admin.LoadingTags";

        /// <summary>The tags screen introduction. Catalog key <c>BlogKrafter/Admin.TagsIntro</c>.</summary>
        public const string TagsIntro = Prefix + "Admin.TagsIntro";

        /// <summary>Shown when tags cannot be read. Catalog key <c>BlogKrafter/Admin.TagsFailed</c>.</summary>
        public const string TagsFailed = Prefix + "Admin.TagsFailed";

        /// <summary>The empty tags title. Catalog key <c>BlogKrafter/Admin.NoTags</c>.</summary>
        public const string NoTags = Prefix + "Admin.NoTags";

        /// <summary>The empty tags body. Catalog key <c>BlogKrafter/Admin.TagsEmpty</c>.</summary>
        public const string TagsEmpty = Prefix + "Admin.TagsEmpty";

        /// <summary>The rename-tag dialog title. Catalog key <c>BlogKrafter/Admin.RenameTag</c>.</summary>
        public const string RenameTag = Prefix + "Admin.RenameTag";

        /// <summary>The rename-tag hint. Catalog key <c>BlogKrafter/Admin.RenameHint</c>.</summary>
        public const string RenameHint = Prefix + "Admin.RenameHint";

        /// <summary>The toast after renaming. {0} is the new name. Catalog key <c>BlogKrafter/Admin.RenamedTo</c>.</summary>
        public const string RenamedTo = Prefix + "Admin.RenamedTo";

        /// <summary>The toast after merging tags. {0} is the old name and {1} is the kept name. Catalog key <c>BlogKrafter/Admin.MergedInto</c>.</summary>
        public const string MergedInto = Prefix + "Admin.MergedInto";

        /// <summary>The delete-tag confirmation title. Catalog key <c>BlogKrafter/Admin.DeleteTagTitle</c>.</summary>
        public const string DeleteTagTitle = Prefix + "Admin.DeleteTagTitle";

        /// <summary>Shown when a tag is unused. Catalog key <c>BlogKrafter/Admin.TagUnused</c>.</summary>
        public const string TagUnused = Prefix + "Admin.TagUnused";

        /// <summary>Shown when a tag is on one post. Catalog key <c>BlogKrafter/Admin.TagOnePost</c>.</summary>
        public const string TagOnePost = Prefix + "Admin.TagOnePost";

        /// <summary>Shown when a tag is on several posts. {0} is the count. Catalog key <c>BlogKrafter/Admin.TagManyPosts</c>.</summary>
        public const string TagManyPosts = Prefix + "Admin.TagManyPosts";

        /// <summary>Shown for an unknown editor address. Catalog key <c>BlogKrafter/Admin.NoPage</c>.</summary>
        public const string NoPage = Prefix + "Admin.NoPage";

        /// <summary>The body of the unknown-editor page. Catalog key <c>BlogKrafter/Admin.NoPageBody</c>.</summary>
        public const string NoPageBody = Prefix + "Admin.NoPageBody";
    }

    /// <summary>Keys for this part of BlogKrafter.</summary>
    public static class Errors
    {
        /// <summary>Shown when a post has no title. Catalog key <c>BlogKrafter/Errors.NeedTitle</c>.</summary>
        public const string NeedTitle = Prefix + "Errors.NeedTitle";

        /// <summary>Shown when a title is too long. {0} is the limit. Catalog key <c>BlogKrafter/Errors.TitleTooLong</c>.</summary>
        public const string TitleTooLong = Prefix + "Errors.TitleTooLong";

        /// <summary>Shown when a category has no name. Catalog key <c>BlogKrafter/Errors.NeedCategoryName</c>.</summary>
        public const string NeedCategoryName = Prefix + "Errors.NeedCategoryName";

        /// <summary>Shown when a name is too long. {0} is the limit. Catalog key <c>BlogKrafter/Errors.NameTooLong</c>.</summary>
        public const string NameTooLong = Prefix + "Errors.NameTooLong";

        /// <summary>Shown when an address has no usable characters. Catalog key <c>BlogKrafter/Errors.AddressLetters</c>.</summary>
        public const string AddressLetters = Prefix + "Errors.AddressLetters";

        /// <summary>Shown when a category address is taken. Catalog key <c>BlogKrafter/Errors.CategoryAddressTaken</c>.</summary>
        public const string CategoryAddressTaken = Prefix + "Errors.CategoryAddressTaken";

        /// <summary>Shown when a post address is taken. Catalog key <c>BlogKrafter/Errors.PostAddressTaken</c>.</summary>
        public const string PostAddressTaken = Prefix + "Errors.PostAddressTaken";

        /// <summary>Shown when an address is reserved. {0} is the address. Catalog key <c>BlogKrafter/Errors.AddressReserved</c>.</summary>
        public const string AddressReserved = Prefix + "Errors.AddressReserved";

        /// <summary>Shown when the chosen category was deleted. Catalog key <c>BlogKrafter/Errors.CategoryGone</c>.</summary>
        public const string CategoryGone = Prefix + "Errors.CategoryGone";

        /// <summary>Shown when a category id does not exist. {0} is the id. Catalog key <c>BlogKrafter/Errors.CategoryMissing</c>.</summary>
        public const string CategoryMissing = Prefix + "Errors.CategoryMissing";

        /// <summary>Shown when a tag has no usable characters. Catalog key <c>BlogKrafter/Errors.TagLetters</c>.</summary>
        public const string TagLetters = Prefix + "Errors.TagLetters";

        /// <summary>Shown when a tag is too long. {0} is the limit. Catalog key <c>BlogKrafter/Errors.TagTooLong</c>.</summary>
        public const string TagTooLong = Prefix + "Errors.TagTooLong";

        /// <summary>Shown when a tag id does not exist. {0} is the id. Catalog key <c>BlogKrafter/Errors.TagMissing</c>.</summary>
        public const string TagMissing = Prefix + "Errors.TagMissing";

        /// <summary>Shown when a save has no post. Catalog key <c>BlogKrafter/Errors.PostRequired</c>.</summary>
        public const string PostRequired = Prefix + "Errors.PostRequired";

        /// <summary>Shown when the content format is not recognised. Catalog key <c>BlogKrafter/Errors.ChooseFormat</c>.</summary>
        public const string ChooseFormat = Prefix + "Errors.ChooseFormat";

        /// <summary>Shown when a published post has no content. Catalog key <c>BlogKrafter/Errors.NeedContent</c>.</summary>
        public const string NeedContent = Prefix + "Errors.NeedContent";

        /// <summary>Shown when a cover address is not allowed. Catalog key <c>BlogKrafter/Errors.CoverUrl</c>.</summary>
        public const string CoverUrl = Prefix + "Errors.CoverUrl";

        /// <summary>Shown when a canonical address is not a full URL. Catalog key <c>BlogKrafter/Errors.CanonicalUrl</c>.</summary>
        public const string CanonicalUrl = Prefix + "Errors.CanonicalUrl";

        /// <summary>Shown when a field is too long. {0} is the field and {1} is the limit. Catalog key <c>BlogKrafter/Errors.TooLong</c>.</summary>
        public const string TooLong = Prefix + "Errors.TooLong";

        /// <summary>The field name used when a summary is too long. Catalog key <c>BlogKrafter/Errors.Summaries</c>.</summary>
        public const string Summaries = Prefix + "Errors.Summaries";

        /// <summary>The field name used when a search title is too long. Catalog key <c>BlogKrafter/Errors.SearchTitles</c>.</summary>
        public const string SearchTitles = Prefix + "Errors.SearchTitles";

        /// <summary>The field name used when a search description is too long. Catalog key <c>BlogKrafter/Errors.SearchDescriptions</c>.</summary>
        public const string SearchDescriptions = Prefix + "Errors.SearchDescriptions";

        /// <summary>The field name used when an image description is too long. Catalog key <c>BlogKrafter/Errors.ImageDescriptions</c>.</summary>
        public const string ImageDescriptions = Prefix + "Errors.ImageDescriptions";

        /// <summary>The field name used when a description is too long. Catalog key <c>BlogKrafter/Errors.Descriptions</c>.</summary>
        public const string Descriptions = Prefix + "Errors.Descriptions";

        /// <summary>Shown when a tag address does not exist. {0} is the address. Catalog key <c>BlogKrafter/Errors.NoTag</c>.</summary>
        public const string NoTag = Prefix + "Errors.NoTag";

        /// <summary>Shown when a category address does not exist. {0} is the address. Catalog key <c>BlogKrafter/Errors.NoCategory</c>.</summary>
        public const string NoCategory = Prefix + "Errors.NoCategory";

        /// <summary>Shown when a post id does not exist. {0} is the id. Catalog key <c>BlogKrafter/Errors.PostMissing</c>.</summary>
        public const string PostMissing = Prefix + "Errors.PostMissing";

        /// <summary>The error title when a feed cannot be built. Catalog key <c>BlogKrafter/Errors.FeedFailed</c>.</summary>
        public const string FeedFailed = Prefix + "Errors.FeedFailed";
    }
}