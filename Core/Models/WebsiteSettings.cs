using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace UmbracoPortfolio.Core.Models
{
    public class WebsiteSettings
    {
        public string? Favicon { get; set; }

        public const string Alias = "websiteSettings";

        public static IPublishedContent? FindNode(IEnumerable<IPublishedContent> rootContent)
        {
            return rootContent
                .SelectMany(root => root.DescendantsOrSelfOfType(Alias))
                .FirstOrDefault();
        }

        public static WebsiteSettings? Find(IEnumerable<IPublishedContent> rootContent)
        {
            IPublishedContent? node = FindNode(rootContent);
            return node == null ? null : Build(node);
        }

        public static WebsiteSettings Build(IPublishedContent settings)
        {
            return new WebsiteSettings
            {
                Favicon = GetMediaUrl(settings, "favicon")
            };
        }

        private static string? GetMediaUrl(IPublishedContent content, string alias)
        {
            MediaWithCrops? media = content.Value<MediaWithCrops>(alias)
                ?? content.Value<IEnumerable<MediaWithCrops>>(alias)?.FirstOrDefault();

            return media?.Url();
        }
    }
}
