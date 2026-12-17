using Umbraco.Cms.Core.Strings;
using Umbraco.Cms.Core.Models.Blocks;

namespace UmbracoPortfolio.Core.Models.Blocks
{
    public class About : Block
    {
        public string? Title { get; set; }
        public string? LargeText { get; set; }
        public string? SmallText { get; set; }

        public override void BuildBlock(BlockListItem item)
        {
            Title = item.Content.Value<string>("title");
            LargeText = item.Content.Value<string>("largeText");
            SmallText = item.Content.Value<string>("smallText");
        }
    }
}
