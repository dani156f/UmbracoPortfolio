using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace UmbracoPortfolio.Core.Models.Blocks
{
    public class Skills : Block
    {
        public string? Title { get; set; }
        public List<string> LanguageSkills { get; set; } = new List<string>();
        public List<string> WebCmsSkills { get; set; } = new List<string>();
        public List<string> DbToolsSkills { get; set; } = new List<string>();

        public override void BuildBlock(BlockListItem item)
        {
            Title = item.Content.Value<string>("title");
            LanguageSkills = GetSkillNames(item.Content, "languageSkills");
            WebCmsSkills = GetSkillNames(item.Content, "webCmsSkills");
            DbToolsSkills = GetSkillNames(item.Content, "dbToolsSkills");
        }

        private static List<string> GetSkillNames(IPublishedElement content, string alias)
        {
            List<string> skillNames = new List<string>();
            IEnumerable<IPublishedContent>? skills = content.Value<IEnumerable<IPublishedContent>>(alias);

            foreach (IPublishedContent skill in skills ?? Enumerable.Empty<IPublishedContent>())
            {
                string? skillName = skill.Value<string>("specificSkill");
                skillNames.Add(string.IsNullOrWhiteSpace(skillName) ? skill.Name : skillName);
            }

            return skillNames;
        }
    }
}
