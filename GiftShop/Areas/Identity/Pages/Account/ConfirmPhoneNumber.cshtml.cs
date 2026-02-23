#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using GiftShop.Model;
using GiftShop.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using RequiredAttribute = System.ComponentModel.DataAnnotations.RequiredAttribute;

namespace GiftShop.Areas.Identity.Pages.Account
{
    public class ConfirmPhoneNumber : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private ILogger<ConfirmPhoneNumber> _iLogger;
        private readonly ISmsService _smsService;
        private readonly string _adminPhoneNumber;
        public ConfirmPhoneNumber(UserManager<ApplicationUser> userManager, 
                                  SignInManager<ApplicationUser> signInManager,
                                  ILogger<ConfirmPhoneNumber> iLogger,
                                  ISmsService smsService,
                                  IConfiguration config)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _iLogger = iLogger;
            _smsService = smsService;
            _adminPhoneNumber = config["Admin:PhoneNumber"];
        }

        [BindProperty]
        [Required(ErrorMessage = "لطفا کد ارسال شده را وارد کنید")]
        public string InputCode { get; set; }

        public IActionResult OnGet()
        {
            
            var phoneNumber = TempData["PhoneNumber"]?.ToString();
            var code = TempData["Code"]?.ToString();
            TempData.Keep("PhoneNumber");
            TempData.Keep("Code");
            _iLogger.LogInformation($"PhoneNumber: {phoneNumber} \nCode: {code}");
            if (phoneNumber == null || code == null)
            {
                return RedirectToPage("/index");
            }
            return Page();
        }
        public async Task<IActionResult> OnPostResendAsync()
        {
            _iLogger.LogInformation("Admin phonenumber: " + _adminPhoneNumber);
            var phoneNumber = TempData["PhoneNumber"]?.ToString();
            var returnUrl = TempData["ReturnUrl"]?.ToString() ?? Url.Content("/index");
            var code = new Random().Next(100000, 999999).ToString();
            await Task.Run(() =>
            _smsService.SendVarificationCodeAsync(phoneNumber, code));
            _iLogger.LogInformation("Resend the code Seccessfully");
            TempData.Keep("PhoneNumber");
            TempData["Code"] = code;
            TempData.Keep("Code");
            ModelState.Clear();
            return Page();
        
        }
        public async Task<IActionResult> OnPostVerifyAsync()
        {
            var phoneNumber = TempData["PhoneNumber"]?.ToString();
            var code = TempData["Code"]?.ToString();
            var returnUrl = TempData["ReturnUrl"]?.ToString() ?? Url.Content("/index");
            if (phoneNumber == null || code == null)
            {
                return RedirectToPage("./Register");
                
            }
            if(InputCode != code)
            {
                ModelState.AddModelError(string.Empty, "کد وارد شده صحیح نمی باشد");
                TempData.Keep("PhoneNumber");
                TempData.Keep("Code");
                return Page();
            }
            var user = await _userManager.FindByNameAsync(phoneNumber);
            if (user != null)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                if(phoneNumber == _adminPhoneNumber)
                {
                    await _userManager.AddToRoleAsync(user, "Admin");
                }
                return LocalRedirect(returnUrl ?? "/index");
            }
            var newUser = new ApplicationUser { UserName = phoneNumber, PhoneNumber = phoneNumber, PhoneNumberConfirmed=true};
            var result = await _userManager.CreateAsync(newUser);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "خطایی در ثبت نام رخ داده است");
                return Page();
            }
            await _signInManager.SignInAsync(newUser, isPersistent: false);
            if (phoneNumber == _adminPhoneNumber)
            {
                await _userManager.AddToRoleAsync(user, "Admin");
            }
            _iLogger.LogInformation(returnUrl);
            return LocalRedirect(returnUrl ?? "/index");
       
            }   
        
        
    }
}

