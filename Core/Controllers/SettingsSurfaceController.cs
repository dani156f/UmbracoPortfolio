using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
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
    public class SettingsSurfaceController : SurfaceController
    {
        private readonly UmbracoHelper _umbracoHelper;
        private readonly ILogger<SettingsSurfaceController> _logger;

        public SettingsSurfaceController(
            IUmbracoContextAccessor umbracoContextAccessor,
            IUmbracoDatabaseFactory databaseFactory,
            ServiceContext services,
            AppCaches appCaches,
            IProfilingLogger profilingLogger,
            IPublishedUrlProvider publishedUrlProvider,
            UmbracoHelper umbracoHelper,
            ILogger<SettingsSurfaceController> logger)
            : base(umbracoContextAccessor, databaseFactory, services, appCaches, profilingLogger, publishedUrlProvider)
        {
            _umbracoHelper = umbracoHelper;
            _logger = logger;
        }

        // GET /umbraco/surface/SettingsSurface/GetSettings
        [HttpGet]
        public IActionResult GetSettings()
        {
            WebsiteSettings? settings = WebsiteSettings.Find(_umbracoHelper.ContentAtRoot());

            if (settings == null)
            {
                _logger.LogWarning("No published {Alias} node found", WebsiteSettings.Alias);
                return NotFound();
            }

            return Ok(settings);
        }
    }
}
