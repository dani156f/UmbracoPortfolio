using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Web.Common;
using Umbraco.Cms.Web.Website.Controllers;
using UmbracoPortfolio.Core.Models;

namespace UmbracoPortfolio.Core.Controllers
{
    public class BlockSurfaceController : SurfaceController
    {
        private readonly UmbracoHelper _umbracoHelper;
        private readonly ILogger<BlockSurfaceController> _logger;

        public BlockSurfaceController(
            IUmbracoContextAccessor umbracoContextAccessor,
            IUmbracoDatabaseFactory databaseFactory,
            ServiceContext services,
            AppCaches appCaches,
            IProfilingLogger profilingLogger,
            IPublishedUrlProvider publishedUrlProvider,
            UmbracoHelper umbracoHelper,
            ILogger<BlockSurfaceController> logger)
            : base(umbracoContextAccessor, databaseFactory, services, appCaches, profilingLogger, publishedUrlProvider)
        {
            _umbracoHelper = umbracoHelper;
            _logger = logger;
        }

        // GET /umbraco/surface/BlockSurface/GetPageBlocks?pageId=1234
        [HttpGet]
        public IActionResult GetPageBlocks(int pageId)
        {
            IPublishedContent? page = _umbracoHelper.Content(pageId);

            if (page == null)
            {
                return NotFound();
            }

            BlockListModel? blockList = page.Value<BlockListModel>("blocks");

            // List<object> so each block is serialized with all its own properties
            List<object> blocks = new List<object>();

            foreach (BlockListItem item in blockList ?? Enumerable.Empty<BlockListItem>())
            {
                try
                {
                    Block? block = BlockFactory.Create(item);

                    if (block == null)
                    {
                        _logger.LogWarning("No Block class found for element type {Alias}", item.Content.ContentType.Alias);
                        continue;
                    }

                    blocks.Add(block);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "Failed to build block {Alias} on page {PageId}", item.Content.ContentType.Alias, pageId);
                }
            }

            return Ok(blocks);
        }
    }
}
