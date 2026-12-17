using Umbraco.Cms.Core.Models.Blocks;

namespace UmbracoPortfolio.Core.Models
{
    // Base class for every block sent to Vue.
    public abstract class Block
    {
        public string Type => GetType().Name;

        // The block's "scrollTo" field: the name a navBtns entry uses to scroll here.
        // Set for every block by BlockFactory, so blocks without the field get null.
        public string? ScrollTo { get; set; }

        public abstract void BuildBlock(BlockListItem item);
    }
}
