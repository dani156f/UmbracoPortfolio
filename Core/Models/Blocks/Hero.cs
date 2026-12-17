using Umbraco.Cms.Core.Strings;
using Umbraco.Cms.Core.Models.Blocks;

namespace UmbracoPortfolio.Core.Models.Blocks
{
    public class Hero : Block
    {
        public string? IntroText { get; set; }
        public string? Header { get; set; }
        public string? InfoText { get; set; }
        public string? Semester {  get; set; }
        public string? Interests { get; set; }
        public string? StickyNoteTitle { get; set; }
        public string? StickyNoteOne {  get; set; }
        public string? StickyNoteTwo { get; set; }
        public string? StickyNoteThree { get; set; }


        public override void BuildBlock(BlockListItem item)
        {
            IntroText = item.Content.Value<string>("introText");
            Header = item.Content.Value<IHtmlEncodedString>("header")?.ToHtmlString();
            InfoText = item.Content.Value<string>("infoText");
            Semester = item.Content.Value<string>("semester");
            Interests = item.Content.Value<string>("interests");
            StickyNoteTitle = item.Content.Value<string>("stickyNoteTitle");
            StickyNoteOne = item.Content.Value<string>("stickyNoteOne");
            StickyNoteTwo = item.Content.Value<string>("stickyNoteTwo");
            StickyNoteThree = item.Content.Value<string>("stickyNoteThree");

        }
    }
}
