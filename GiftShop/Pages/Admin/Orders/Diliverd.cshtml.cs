using GiftShop.Data;
using GiftShop.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GiftShop.Pages.Admin.Orders
{
    [Authorize(Roles = "Admin")]
    public class DiliverdModel : PageModel
    {
        protected readonly AppDbContext _context;
        public ILogger<IndexModel> _ilogger;

        public DiliverdModel(AppDbContext context, ILogger<IndexModel> ilogger)
        {
            _context = context;
            _ilogger = ilogger;
        }
        [BindProperty]
        public int DiliverdOrderId { get; set; }

        public List<Order> Orders { get; set; }

        
        public async Task OnGetAsync()
        {
            IQueryable<Order> ordersQuery = _context.Orders.Include(o => o.ApplicationUser).Include(o => o.OrderItems).ThenInclude(oi => oi.Item)
                .Where(o => o.Status == Order.OrderStatus.Diliverd).OrderDescending();
            Orders = await ordersQuery.ToListAsync();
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
