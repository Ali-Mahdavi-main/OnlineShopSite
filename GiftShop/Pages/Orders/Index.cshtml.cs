using GiftShop.Data;
using GiftShop.Model;
using GiftShop.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace GiftShop.Pages.Orders
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _applicationUser;
        private ILogger<IndexModel> _ilogger;

        public IndexModel(AppDbContext context, UserManager<ApplicationUser> applicationUser, ILogger<IndexModel> ilogger)
        {
            _context = context;
            _applicationUser = applicationUser;
            _ilogger = ilogger;
        }
        public List<Order> Orders { set; get; }
        public List<Item> Items { set; get; }
        public async Task<IActionResult> OnGetAsync()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                 return RedirectToPage("/Account/Register", new { area = "Identity" });
            }
            var user = await _applicationUser.GetUserAsync(User);
            IQueryable<Order> orderQuery = _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Item).Where(o => o.ApplicationUserName == user.UserName && o.Status != Order.OrderStatus.Pending).OrderDescending();
            Orders = await orderQuery.ToListAsync();
            return Page();
        }
    }
}
