using GiftShop.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiftShop.Areas.Identity.Pages.Account
{
    public class LogoutModel : PageModel
    {
        // این کلاس مسئول مدیریت عملیات خروج کاربر است.
        // SignInManager برای مدیریت وضعیت ورود و خروج استفاده می‌شود.
        private readonly SignInManager<ApplicationUser> _signInManager;

        // Logger فقط برای ثبت یک پیام ساده هنگام خروج
        private ILogger<LogoutModel> _logger;

        public LogoutModel(SignInManager<ApplicationUser> signInManager, ILogger<LogoutModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        // این متد با ارسال فرم POST اجرا می‌شود.
        // کارش این است که کاربر را از سیستم خارج کند و بعد به صفحه موردنظر برگرداند.
        public async Task<IActionResult> OnPostAsync(string returnUrl)
        {
            // SignOutAsync کوکی‌های ورود را حذف می‌کند و کاربر را از حالت لاگین خارج می‌کند.
            await _signInManager.SignOutAsync();

            // ثبت یک پیام ساده در لاگ
            _logger.LogInformation("logout seccessfully");

            //بازگشت به صفحه نخست
            return RedirectToPage(returnUrl ?? "/index");
        }
    }
}
