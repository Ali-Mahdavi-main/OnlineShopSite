using GiftShop.Data;
using GiftShop.Model;
using GiftShop.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GiftShop.Pages.Payment
{
    public class CallbackModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _applicationUser;
        private ILogger<CallbackModel> _ilogger;
        private readonly AppDbContext _context;
        private readonly IPaymentService _paymentService;

        public CallbackModel(UserManager<ApplicationUser> applicationUser, ILogger<CallbackModel> ilogger, AppDbContext context, IPaymentService paymentService)
        {
            _applicationUser = applicationUser;
            _ilogger = ilogger;
            _context = context;
            _paymentService = paymentService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            string? status = Request.Query["Status"];
            string? authority = Request.Query["Authority"];
            _ilogger.LogInformation($"Callback called with Status: {status}, Authority: {authority}");
            var user = await _applicationUser.GetUserAsync(User);
            var order = await _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Item).FirstOrDefaultAsync(o => o.Authority == authority && o.ApplicationUserName == user.UserName);
           
            if (status != "OK" || authority == null || user == null || order == null)
            {
                _ilogger.LogWarning($"status: {status} authority: {authority} user: {user} order: {order}");
                TempData["PaymentError"] = "پرداخت ناموفق بود.";
                return RedirectToPage("/Items/Index");
            }
            _ilogger.LogInformation("TotalPrice: " + PriceFormat.GetTotalPriceRial(order));
            bool verifyResult = await _paymentService.VerifyRequestAsync(authority, PriceFormat.GetTotalPriceRial(order));
            if (verifyResult)
            {
                order.Status = Order.OrderStatus.Completed;
                order.PaymentDate = DateTime.Now;
                _context.Orders.Update(order);
                Model.Admin admin = new Model.Admin()
                {
                    ApplicationUserName = user.UserName,
                    TotalSellPrice = PriceFormat.GetTotalPrice(order),
                    SoldItemsId = order.OrderItems.SelectMany(oi => Enumerable.Repeat(oi.Item.Id, oi.Quantity)).ToList()
                }
                ;
                await _context.Admin.AddAsync(admin);
                await _context.SaveChangesAsync();
                TempData["PaymentSuccess"] = "پرداخت با موفقیت انجام شد.";
                return RedirectToPage("/Orders/OrderDetail", new { orderid = order.Id });
            }
            else
            {
                TempData["PaymentError"] = "پرداخت ناموفق بود.";
                return RedirectToPage("/Cart/Index");

            }
        }
    }
}
