
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using GiftShop.Model;
using GiftShop.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace GiftShop.Areas.Identity.Pages.Account
{
    // این کلاس مسئول مدیریت صفحه‌ی ثبت‌نام کاربر با شماره موبایل است.
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;      // ابزار ورود و خروج کاربر
        private readonly UserManager<ApplicationUser> _userManager;          // ابزار مدیریت کاربران
        private readonly IUserStore<ApplicationUser> _userStore;             // ذخیره‌سازی اطلاعات کاربر
        private readonly ILogger<RegisterModel> _logger;                     // لاگ گرفتن
        private readonly ISmsService _smsService;                            // سرویس ارسال پیامک
        private readonly string _adminPhoneNumber;
        // سازنده کلاس که سرویس‌های مورد نیاز را تزریق می‌کند.
        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            ISmsService smsService,
            IConfiguration config)
        {
            _userManager = userManager;
            _userStore = userStore;
            _signInManager = signInManager;
            _logger = logger;
            _smsService = smsService;
            _adminPhoneNumber = config["Admin:PhoneNumber"];
        }

        // مدل اطلاعات ورودی فرم ثبت‌نام
        [BindProperty]
        public InputModel Input { get; set; }

        // آدرسی که بعد از ثبت‌نام باید به آن برگردیم
        public string ReturnUrl { get; set; }

        // لیست روش‌های ورود خارجی (مثل گوگل)
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        // کلاس داخلی شامل فیلدهایی که کاربر پر می‌کند
        public class InputModel
        {
            // شماره موبایل کاربر – با اعتبارسنجی کامل
            [Required(ErrorMessage = "شماره موبایل نمی تواند خالی باشد")]
            [Length(11, 11, ErrorMessage = "شماره موبایل نامعتبر است")]
            [Phone(ErrorMessage = "شماره موبایل نامعتبر است")]
            [Display(Name = "شماره موبایل")]
            public string PhoneNumber { get; set; }
        }

        // اجرا در بار اول باز شدن صفحه
        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;

            // دریافت روش‌های ورود خارجی
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        // اجرای منطق ثبت‌نام بعد از submit شدن فرم
        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            // اگر returnUrl مقدار نداشت، کاربر را به صفحه اصلی بفرست
            returnUrl ??= Url.Content("~/");

            // دوباره بارگیری روش‌های ورود خارجی
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            // اگر اعتبارسنجی فرم خطا داشت، دوباره صفحه را نمایش بده
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // ساخت یک کد ۶ رقمی برای تأیید شماره موبایل
            var code = new Random().Next(100000, 999999).ToString();

            // ذخیره اطلاعات در TempData برای مرحله‌ی بعد (ConfirmPhoneNumber)
            TempData["PhoneNumber"] = Input.PhoneNumber;
            TempData["Code"] = code;
            TempData["ReturnUrl"] = returnUrl;

            // ارسال پیامک و مدیریت خطا
            try
            {
                await _smsService.SendVarificationCodeAsync(Input.PhoneNumber, code);
            }
            catch (Exception ex)
            {
                // اگر ارسال پیامک مشکل داشت پیام خطا را نشان بده
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            // انتقال کاربر به صفحه وارد کردن کد تأیید
            return RedirectToPage("ConfirmPhoneNumber");
        }
    }
}
