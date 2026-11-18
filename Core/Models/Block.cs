using Umbraco.Cms.Core.Models.Blocks;

namespace UmbracoPortfolio.Core.Models
{
    // Base class for every block sent to Vue.
    public abstract class Block
    {
        public string Type => GetType().Name;

        public abstract void BuildBlock(BlockListItem item);
    }
}
