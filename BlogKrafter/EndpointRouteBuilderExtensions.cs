using BlogKrafter.Feeds;
using BlogKrafter.Posts;
using Microsoft.AspNetCore.Routing;

namespace BlogKrafter;

/// <summary>Selects the request culture and maps the blog feeds.</summary>
public static class BlogKrafterApplicationBuilderExtensions
{
    extension(IApplicationBuilder app)
    {
        /// <summary>
        /// Selects the request culture from the Localize cookie, then from the browser's Accept-Language header.
        /// Call it once, before the endpoints run. A second call is ignored.
        /// </summary>
        /// <returns>The same application builder.</returns>
        public IApplicationBuilder UseBlogKrafter()
        {
            app.UseLocalize();
            return app;
        }
    }
}

/// <summary>Maps the blog's RSS, Atom, and sitemap endpoints.</summary>
public static class EndpointRouteBuilderExtensions
{
    extension(IEndpointRouteBuilder endpoints)
    {
        /// <summary>
        /// Maps the RSS, Atom and sitemap documents under <see cref="BlogKrafterOptions.BasePath"/>.
        /// The pages themselves are Razor components: add <see cref="BlogKrafterComponents.Assembly"/>
        /// to the router and to <c>MapRazorComponents</c>, or host them on pages of your own.
        /// A document that can be built is returned as <c>application/xml</c> in UTF-8, so a browser shows the feed.
        /// Feed readers identify RSS and Atom from the document, and the autodiscovery links keep <c>application/rss+xml</c> and <c>application/atom+xml</c>.
        /// A failed read is an HTTP 500 problem titled "The feed could not be built."
        /// The site address is <see cref="BlogKrafterOptions.SiteUrl"/>, or the request's scheme, host, and path base when that is blank.
        /// </summary>
        /// <returns>The <c>feeds</c> group, so the host can add its own endpoints beside them.</returns>
        public RouteGroupBuilder MapBlogKrafter()
        {
            var options = endpoints.ServiceProvider.GetRequiredService<IOptions<BlogKrafterOptions>>().Value;
            string basePath = string.IsNullOrEmpty(options.BasePath) ? "/" : options.BasePath;

            endpoints.MapLocalizeCulture();

            var group = endpoints.MapGroup(basePath + "/feeds").WithTags("BlogKrafter");

            group.MapGet("/rss.xml", async (HttpContext context, IBlogReader reader, IBlogFeedWriter writer) =>
            {
                var items = await reader.GetFeedItemsAsync(context.RequestAborted);
                return Xml(items, value => writer.WriteRss(value, SiteAddress.From(options, context.Request)));
            });

            group.MapGet("/atom.xml", async (HttpContext context, IBlogReader reader, IBlogFeedWriter writer) =>
            {
                var items = await reader.GetFeedItemsAsync(context.RequestAborted);
                return Xml(items, value => writer.WriteAtom(value, SiteAddress.From(options, context.Request)));
            });

            group.MapGet("/sitemap.xml", async (HttpContext context, IBlogReader reader, IBlogFeedWriter writer) =>
            {
                var entries = await reader.GetSitemapEntriesAsync(context.RequestAborted);
                return Xml(entries, value => writer.WriteSitemap(value, SiteAddress.From(options, context.Request)));
            });

            return group;
        }
    }

    private static Microsoft.AspNetCore.Http.IResult Xml<T>(Result<T> result, Func<T, string> write) =>
        result.IsSuccess
            ? Results.Text(write(result.Value), "application/xml; charset=utf-8")
            : Results.Problem(statusCode: StatusCodes.Status500InternalServerError, title: BlogKrafterText.Get(BlogKrafterStrings.Errors.FeedFailed));
}