using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace UmbracoPortfolio.Core.Models
{
    public class WebsiteSettings
    {
        public string? Favicon { get; set; }
        public List<string> NavBtns { get; set; } = new List<string>();
        public string? FooterEmail { get; set; }
        public string? FooterGithub { get; set; }
        public string? FooterLinkedIn { get; set; }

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
                Favicon = GetMediaUrl(settings, "favicon"),
                NavBtns = settings.Value<IEnumerable<string>>("navBtns")?
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Select(name => name.Trim())
                    .ToList() ?? new List<string>(),
                FooterEmail = settings.Value<string>("footerEmail"),
                FooterGithub = settings.Value<string>("footerGithub"),
                FooterLinkedIn = settings.Value<string>("footerLinkedIn")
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
