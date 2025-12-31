
using System;
using System.Collections.Generic;
using System.Linq;
using MvcMusicStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace MvcMusicStore.ViewComponents
{
    public class RemoveExternalLoginsViewComponent : ViewComponent
    {
// TODO: This ViewComponent needs to be reimplemented using ASP.NET Core Identity
        // The legacy DotNetOpenAuth, Microsoft.Web.WebPages.OAuth, and WebMatrix.WebData
        // libraries are not available in .NET 8.0
        public IViewComponentResult Invoke()
        {
            List<ExternalLogin> externalLogins = new List<ExternalLogin>();

            // Legacy OAuth implementation removed - needs ASP.NET Core Identity implementation

            return View(externalLogins);
        }
    }
}
