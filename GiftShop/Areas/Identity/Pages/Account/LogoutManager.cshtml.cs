using GiftShop.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiftShop.Areas.Identity.Pages.Account
{
    public class LogoutManagerModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private ILogger<LogoutModel> _logger;

        public LogoutManagerModel(SignInManager<ApplicationUser> signInManager, ILogger<LogoutModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl)
        {
            {
                await _signInManager.SignOutAsync();
                _logger.LogInformation("logout seccessfully");
                return RedirectToPage(returnUrl ?? "/index");
            }
        }
    }
}
