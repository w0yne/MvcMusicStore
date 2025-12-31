
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using System.Linq;
using System.Threading.Tasks;

namespace MvcMusicStore.ViewComponents
{
    public class ExternalLoginsListViewComponent : ViewComponent
    {
        private readonly IAuthenticationSchemeProvider _schemeProvider;

        public ExternalLoginsListViewComponent(IAuthenticationSchemeProvider schemeProvider)
        {
            _schemeProvider = schemeProvider;
        }

        public async Task<IViewComponentResult> InvokeAsync(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            var schemes = await _schemeProvider.GetAllSchemesAsync();
            var externalSchemes = schemes.Where(s => !string.IsNullOrEmpty(s.DisplayName));
            return View("_ExternalLoginsListPartial", externalSchemes);
        }
    }
}
