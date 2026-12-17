using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace UmbracoPortfolio.Core.Models.Blocks.Partials
{
    public class Project
    {
        public string? ProjectType { get; set; }
        public string? ProjectTitle { get; set; }
        public string? ProjectDescription { get; set; }
        public string? ProjectImage { get; set; }
        public string? GithubLink { get; set; }
        public List<string> UsedSkills { get; set; } = new List<string>();

        public static Project Build(IPublishedElement content)
        {
            Project project = new Project
            {
                ProjectType = content.Value<string>("projectType"),
                ProjectTitle = content.Value<string>("projectTitle"),
                ProjectDescription = content.Value<string>("projectDescription"),
                ProjectImage = content.Value<MediaWithCrops>("projectImage")?.Url(),
                GithubLink = content.Value<string>("githubLink")
            };

            IEnumerable<IPublishedContent>? skills = content.Value<IEnumerable<IPublishedContent>>("usedSkills");

            foreach (IPublishedContent skill in skills ?? Enumerable.Empty<IPublishedContent>())
            {
                string? skillName = skill.Value<string>("specificSkill");
                project.UsedSkills.Add(string.IsNullOrWhiteSpace(skillName) ? skill.Name : skillName);
            }

            return project;
        }
    }
}
