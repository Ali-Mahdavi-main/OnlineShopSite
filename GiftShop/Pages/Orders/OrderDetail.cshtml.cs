using GiftShop.Data;
using GiftShop.Model;
using GiftShop.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GiftShop.Pages.Orders
{
    public class OrderDetailModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _applicationUser;
        private ILogger<IndexModel> _ilogger;
        public OrderDetailModel(AppDbContext context, UserManager<ApplicationUser> applicationUser, ILogger<IndexModel> ilogger)
        {
            _context = context;
            _applicationUser = applicationUser;
            _ilogger = ilogger;
        }
        [BindProperty(Name = "orderid", SupportsGet = true)]
        public int Orderid { get; set; }

        public Order Order { get; set; }
        public List<DetailModel> Items { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _applicationUser.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/index");
            }
           
            IQueryable<Order> orderQuery = _context.Orders;
            var order = await orderQuery.Include(o => o.OrderItems).ThenInclude(oi => oi.Item).FirstOrDefaultAsync(a => a.Id == Orderid && a.ApplicationUserName == user.UserName && a.Status != Order.OrderStatus.Pending);
            if (order == null)
            {
                return RedirectToPage("/index");
            }
            Order = order;
            var items = order.OrderItems.Select(oi => oi.Item).ToList();
            if (items == null)
            {
                return RedirectToPage("/index");
            }
            Items = items.Select(item => new DetailModel
            {
                    Id = item.Id,
                    Name = item.Name,
                    Image = item.Image,
                    Price = item.Price,
                    Stock = order.OrderItems.FirstOrDefault(i => i.ItemId == item.Id).Quantity,
                    SpacialOffer = item.SpacialOffer,
                    SpacialPrice = item.SpacialPrice,
            }).ToList();
            return Page();
        }
        public string NumDisplayer(decimal? num) // عدد رو به صورت استرینگ فرمت شده در میاره برای استفاده در پنل جزییات
        {
            if (num != 0 || num != null)
            {
                num *= 1000;
                decimal toDecimal = num == null ? 0 : (decimal)num;
                string disNum = toDecimal.ToString("###,###,##0.##").Replace(",", "/");
                return disNum;
            }

            return "0";
        }
    }
}
