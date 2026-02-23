using GiftShop.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GiftShop.Areas.Identity.Pages.Account
{
    [Authorize]
    public partial class UserPannelModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;          // ابزار مدیریت کاربران
        private readonly IUserStore<ApplicationUser> _userStore;             // ذخیره‌سازی اطلاعات کاربر
        private readonly ILogger<RegisterModel> _logger;

        public UserPannelModel(UserManager<ApplicationUser> userManager, IUserStore<ApplicationUser> userStore, ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
            _userStore = userStore;
            _logger = logger;
        }
        [BindProperty]
        public InputModel Input { get; set; }
        public ApplicationUser? AppUser { get; set; }
        public List<UserInformationField> UserInformationFields { get; set; }
        
        public async Task OnGetAsync()
        {
            AppUser = await _userManager.GetUserAsync(User);
            UserInformationFields = new() {
                new(){Title="نام و نام خانوادگی", Value = AppUser.FullName ?? "", InputModel= Input},
                new(){Title="استان و شهر", Value = AppUser.State ?? "", SecondValue = AppUser.City ?? "", InputModel= Input},
                new(){Title="شماره تلفن", Value = AppUser.PhoneNumber ?? "", InputModel= Input},
                new(){Title="آدرس", Value = AppUser.Address ?? "", InputModel= Input},
                new(){Title="ایمیل", Value = AppUser.Email ?? "", InputModel= Input},
                new(){Title="کد پستی", Value = AppUser.PostalCode ?? "", InputModel= Input}, 

            };
            
            
        }
        public async Task<IActionResult> OnPostAsync()
        {
            AppUser = await _userManager.GetUserAsync(User);
            _logger.LogInformation("post");
            if (!ModelState.IsValid)
            {
                _logger.LogInformation("Model is not valid");
                return Page();
            }
            try
            {
                _logger.LogInformation("User seccessfuly updated");
                
                AppUser.FullName = Input.FullName;
                AppUser.PhoneNumber = Input.PhoneNumber;
                AppUser.UserName = Input.PhoneNumber;
                AppUser.City = Input.City;
                AppUser.State = Input.State;
                AppUser.Email = Input.Email;
                AppUser.Address = Input.Address;
                AppUser.PostalCode = Input.PostalCode;
                AppUser.UserCompeletedHisInformation = true;
                var result = await _userManager.UpdateAsync(AppUser);
                if (result.Succeeded) 
                {TempData["SuccessMessege"] = "اکانت شما با موفقیت بروز شد";
                TempData.Keep();
                return RedirectToPage(); }
                else
                {
                    _logger.LogInformation("User didnt updated seccessfully");
                    TempData["ErrorMessage"] = "مشکلی در بروز رسانی اکانت شما پیش آمد لطفا دوباره امتحان کنید";
                    return RedirectToPage();
                }
            }
            catch
            {
                _logger.LogInformation("User didnt updated seccessfully");
                TempData["ErrorMessage"] = "مشکلی در بروز رسانی اکانت شما پیش آمد لطفا دوباره امتحان کنید";
                return RedirectToPage();
            }

        }
        public IActionResult OnPostCancel()
        {
            return RedirectToPage();
        }
    }
}
