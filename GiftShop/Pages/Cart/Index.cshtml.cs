using System.Globalization;
using GiftShop.Data;
using GiftShop.Model;
using GiftShop.Pages.Items;
using GiftShop.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GiftShop.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _applicationUser;
        private readonly IPaymentService _paymentService;
        private ILogger<IndexModel> _ilogger;
        public IndexModel(AppDbContext context, UserManager<ApplicationUser> applicationUser, ILogger<IndexModel> ilogger, IPaymentService paymentService)
        {
            _context = context;
            _applicationUser = applicationUser;
            _paymentService = paymentService;
            _ilogger = ilogger;
        }
        [BindProperty]
        public List<DetailModel> ItemsDetail { get; set; } = new ();
        public bool UserHasOrder = false;

        [BindProperty]
        public int RemovedItemID { set; get; }
        public async Task OnGetAsync()
        {
            _ilogger.LogInformation("onget started");
            var user = await _applicationUser.GetUserAsync(User);
            if (user != null)
            {
                IQueryable<Order> orderQuery = _context.Orders;
                IQueryable<Item> itemQuery = _context.Items;
                var order = await orderQuery.Include(o => o.OrderItems).FirstOrDefaultAsync(a => a.ApplicationUserName == user.UserName && a.Status == Order.OrderStatus.Pending);
                _ilogger.LogInformation(user.UserName);
                if (order == null || order.OrderItems == null)
                {
                    UserHasOrder = false;
                    return;
                }
                var orderitems = order.OrderItems;
                var orderitemIds = order.OrderItems.Select(i => i.ItemId).ToList();
                var items = await itemQuery.Where(item => orderitemIds.Contains(item.Id)).ToListAsync();
                foreach(var item in items)
                {
                    ItemsDetail.Add(new()
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Image = item.Image,
                        Price = item.Price,
                        Stock = orderitems.FirstOrDefault(i => i.ItemId == item.Id).Quantity,
                        SpacialOffer = item.SpacialOffer,
                        SpacialPrice = item.SpacialPrice,
                    });
                }
                ;

            }
        }

        // هدایت به صفحه پرداخت
        public async Task<IActionResult> OnPostGoToPayPage()
        {
            IQueryable<Order> orderQuery = _context.Orders;
            IQueryable<Item> itemQuery = _context.Items;
            var user = await _applicationUser.GetUserAsync(User);
            if (user == null || !User.Identity.IsAuthenticated)
            {
                TempData["PostError"] = "خطا لطفا درخواست خود را دوباره ثبت کنید";
                _ilogger.LogError("faild to find user");
                return RedirectToPage();

            }
            if(user.UserCompeletedHisInformation == false)
            {
                TempData["ErrorMessage"] = "لطفا جهت ثبت سفارش اطلاعات حساب خود را تکمیل کنید";
                return RedirectToPage("/Account/UserPannel", new { area = "Identity" });
            }
            var order = await orderQuery.Include(o => o.OrderItems).FirstOrDefaultAsync(u => u.ApplicationUserName == user.UserName && u.Status == Order.OrderStatus.Pending);
            if (order == null) {
                return RedirectToPage(); 
            }
            var paymentSendResult = await _paymentService.CreateRequestAsync(PriceFormat.GetTotalPriceRial(order), "https://localhost:7259/Payment/Callback", "Test Payment");
            if (paymentSendResult != null)
            {
                order.Authority = paymentSendResult;
                await _context.SaveChangesAsync();
                return Redirect($"https://sandbox.zarinpal.com/pg/StartPay/{paymentSendResult}");
            }
            _ilogger.LogInformation("pay failed");
            return RedirectToPage();
        }
        // حذف آیتم از سبد خرید
        public async Task<IActionResult> OnPostDeleteItemAsync()
        {
            IQueryable<Order> orderQuery = _context.Orders;
            IQueryable<Item> itemQuery = _context.Items;
            var user = await _applicationUser.GetUserAsync(User);
            var item = await itemQuery.FirstOrDefaultAsync(i => i.Id == RemovedItemID);
            if (user == null || !User.Identity.IsAuthenticated || item == null)
            {
                TempData["PostError"] = "خطا لطفا درخواست خود را دوباره ثبت کنید";
                _ilogger.LogError("faild to find user");
                return RedirectToPage();

            }
            try
            {
                var order = await orderQuery.Include(o => o.OrderItems).FirstOrDefaultAsync(u => u.ApplicationUserName == user.UserName && u.Status == Order.OrderStatus.Pending);
                if (order == null)
                {
                    TempData["PostError"] = "خطا لطفا درخواست خود را دوباره ثبت کنید";
                    _ilogger.LogError("Faild to delete order");
                    return RedirectToPage();
                }
                var orderItems = order.OrderItems.FirstOrDefault(i => i.ItemId == RemovedItemID);
                if (orderItems == null)
                {
                    TempData["ErrorMessage"] = "خطا لطفا درخواست خود را دوباره ثبت کنید";
                    _ilogger.LogError("Faild to delete order");
                    return RedirectToPage();
                }

                order.OrderItems.Remove(orderItems);
                item.Stock += orderItems.Quantity;

                if (order.OrderItems.Any())
                {
                    order.TotalAmount -= orderItems.Quantity;
                }
                else
                {
                    _context.Orders.Remove(order);
                }

            }
            catch
            {
                TempData["PostError"] = "خطا لطفا درخواست خود را دوباره ثبت کنید";
                _ilogger.LogError("Faild to delete order");
                return RedirectToPage();
            }
            await _context.SaveChangesAsync();
            _ilogger.LogInformation("order item crated seccessfully");
            TempData["PostSuccess"] = "آیتم با موفقیت حذف شد";
            return RedirectToPage();

            
        }

        public string NumDisplayer(decimal? num) // عدد رو به صورت استرینگ فرمت شده در میاره برای استفاده در پنل جزییات
        {
            if (num != 0 || num != null) {
                num *= 1000;
                decimal toDecimal = num == null? 0 : (decimal)num;
                string disNum = toDecimal.ToString("###,###,##0.##").Replace(",", "/");
            return disNum;
            }
            
            return "0";
        }
    }
}    