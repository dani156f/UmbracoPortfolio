using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace UmbracoPortfolio.Core.Models.Blocks.Partials
{
    public class Experience
    {
        public string? ExperienceTitle { get; set; }
        public string? ExperienceLocation { get; set; }
        public string? ExperienceDescription { get; set; }
        public string? ExperienceTimeline { get; set; }

        public static Experience Build(IPublishedElement content)
        {
            Experience experience = new Experience
            {
                ExperienceTitle = content.Value<string>("experienceTitle"),
                ExperienceLocation = content.Value<string>("experienceLocation"),
                ExperienceDescription = content.Value<string>("experienceDescription"),
                ExperienceTimeline = content.Value<string>("experienceTimeline")

            };

            return experience;
        }
    }
}
