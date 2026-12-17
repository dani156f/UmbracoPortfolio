using Umbraco.Cms.Core.Models.Blocks;

namespace UmbracoPortfolio.Core.Models
{
    // Finds the Block class whose name matches the element type alias
    public static class BlockFactory
    {
        private static readonly Dictionary<string, Type> BlockTypes = typeof(Block).Assembly
            .GetTypes()
            .Where(type => type.IsSubclassOf(typeof(Block)) && !type.IsAbstract)
            .ToDictionary(type => type.Name, StringComparer.OrdinalIgnoreCase);

        public static Block? Create(BlockListItem item)
        {
            if (!BlockTypes.TryGetValue(item.Content.ContentType.Alias, out Type? type))
            {
                return null;
            }

            Block block = (Block)Activator.CreateInstance(type)!;
            block.ScrollTo = item.Content.Value<string>("scrollTo");
            block.BuildBlock(item);

            return block;
        }
    }
}
