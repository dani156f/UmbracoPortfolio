using Umbraco.Cms.Core.Models.Blocks;
using UmbracoPortfolio.Core.Models.Blocks.Partials;

namespace UmbracoPortfolio.Core.Models.Blocks
{
    public class Experiences : Block
    {
        public string? Title { get; set; }
        public List<Experience> SelectedExperiences { get; set; } = new List<Experience>();

        public override void BuildBlock(BlockListItem item)
        {
            Title = item.Content.Value<string>("title");

            BlockListModel? experienceList = item.Content.Value<BlockListModel>("selectedExperiences");

            foreach (BlockListItem experienceItem in experienceList ?? Enumerable.Empty<BlockListItem>())
            {
                SelectedExperiences.Add(Experience.Build(experienceItem.Content));
            }
        }
    }
}
