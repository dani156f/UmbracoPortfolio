using Umbraco.Cms.Core.Models.Blocks;
using UmbracoPortfolio.Core.Models.Blocks.Partials;

namespace UmbracoPortfolio.Core.Models.Blocks
{
    public class Projects : Block
    {
        public string? Title { get; set; }
        public List<Project> SelectedProjects { get; set; } = new List<Project>();

        public override void BuildBlock(BlockListItem item)
        {
            Title = item.Content.Value<string>("title");

            BlockListModel? projectList = item.Content.Value<BlockListModel>("selectedProjects");

            foreach (BlockListItem projectItem in projectList ?? Enumerable.Empty<BlockListItem>())
            {
                SelectedProjects.Add(Project.Build(projectItem.Content));
            }
        }
    }
}
