using Umbraco.Cms.Core.Models.Blocks;

namespace UmbracoPortfolio.Core.Models.Blocks
{
    public class Hero : Block
    {
        public string? Title { get; set; }
        public string? Text { get; set; }

        public override void BuildBlock(BlockListItem item)
        {
            Title = item.Content.Value<string>("title");
            Text = item.Content.Value<string>("text");
        }
    }
}
