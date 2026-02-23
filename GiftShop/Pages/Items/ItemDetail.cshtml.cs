using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using GiftShop.Data;
using GiftShop.Model;
using Humanizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;

namespace GiftShop.Pages.Items
{
    public class ItemDetailModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _applicationUser;
        private ILogger<ItemDetailModel> _ilogger;
        public ItemDetailModel(AppDbContext context, UserManager<ApplicationUser> applicationUser, ILogger<ItemDetailModel> ilogger)
        {
            _context = context;
            _applicationUser = applicationUser;
            _ilogger = ilogger;
        }

        [BindProperty(SupportsGet = true)]
        public int id { set; get; } = 0;
        [BindProperty]
        public int Quantity { set; get; }

        [BindProperty]
        public DetailModel ItemDetail { get; set; } = new DetailModel();
        public bool UserHasItem = false;

        public async Task OnGet()
        {
            if(id == 0) {
                TempData["PostError"] = "ایتمی انتخواب نشده";
            }
            _ilogger.LogInformation("onget started");
            if (await LoadItemDetail(id) == false) { RedirectToPage("/index"); }
            var user = await _applicationUser.GetUserAsync(User);
            if (user != null)
            {
             IQueryable<Order> orderQuery = _context.Orders;
             var order = await orderQuery.Include(o => o.OrderItems).FirstOrDefaultAsync(a => a.ApplicationUserName == user.UserName &&
             a.Status == Order.OrderStatus.Pending);
                _ilogger.LogInformation(user.UserName);
             if(order != null)
                {
                    foreach(var itemorder in order.OrderItems)
                    {
                        if(itemorder.ItemId == id)
                        {
                            UserHasItem = true;
                        }
                    }
                }

            }


        }
        public async Task<IActionResult> OnPostAsync()
        {
            _ilogger.LogInformation(id.ToString());
            if (await LoadItemDetail(id) == false) { RedirectToPage("/index"); }
            IQueryable<Item> itemQuery = _context.Items;
            IQueryable<Order> orderQuery = _context.Orders;
            IQueryable<OrderItem> orderItemQuery = _context.OrderItems;
            _ilogger.LogInformation("query gets from _context seccessfully");
            var user = await _applicationUser.GetUserAsync(User);
            if (user == null)
            {
                TempData["PostError"] = "خطا لطفا سفارش خود را دوباره ثبت کنید";
                _ilogger.LogError("faild to find user");
                return RedirectToPage(new { id = id });

            }
            var item = itemQuery.FirstOrDefault(i => i.Id == id);
            if (item == null || Quantity <= 0)
            {
                TempData["PostError"] = "آیتم به سبد خرید اضافه نشد لطفا بار دیگر امتحام کنید";
                _ilogger.LogError("faild to find Item");
                return RedirectToPage(new { id = id });

            }

            if (Quantity > item.Stock)
            {
                TempData["PostError"] = "مقدار وارد شده بیشتر از موجودی انبار است لطفا یک بار دیگر امتحان کنید";
                _ilogger.LogError("quantity is more than item stock");
                return RedirectToPage(new { id = id });


            }
            if (!User.Identity.IsAuthenticated)
            {
                TempData["PostError"] = "خطا لطفا سفارش خود را دوباره ثبت کنید";
                _ilogger.LogError("user is not authenticated");
                return RedirectToPage(new { id = id });

            }
            try
            {   
                var orders = orderQuery.Include(o => o.OrderItems).Where(U => U.ApplicationUserName == User.Identity.Name);
                var order = orders.FirstOrDefault(o => o.Status == Order.OrderStatus.Pending);
                if (order == null)
                {
                    order = new Order()
                    {
                        OrderItems = new List<OrderItem>(),
                        ApplicationUser = user,
                        ApplicationUserName = user.UserName,
                        TotalAmount = Quantity,
                    };
                    await _context.Orders.AddAsync(order);
                }
            
                var orderItem = order.OrderItems.FirstOrDefault(oi => oi.ItemId == id);
                if (orderItem == null)
                {
                    orderItem = new OrderItem
                    {
                        Quantity = this.Quantity,
                        ItemId = id,
                        Item = item,
                        UnitPrice = item.SpacialOffer ? item.SpacialPrice : item.Price
                        
                    };
                    order.OrderItems.Add(orderItem);

                    
                }
                else
                {
                    orderItem.Quantity += this.Quantity;
                }
                item.Stock -= this.Quantity;
                order.TotalAmount += Quantity;
                _ilogger.LogInformation("order item crated seccessfully");
            }
            catch
            {
                TempData["PostError"] = "خطا لطفا سفارش خود را دوباره ثبت کنید";
                _ilogger.LogError("Faild to create order");
                return RedirectToPage(new { id = id });

            }
            await _context.SaveChangesAsync();
            _ilogger.LogInformation("order item crated seccessfully");
            TempData["PostSuccess"] = "آیتم به سبد شما اضافه شد";
            return RedirectToPage(new { id = id });
        }
        public async Task<IActionResult> OnPostDeleteItemAsync()
        {
            if(await LoadItemDetail(id) == false){RedirectToPage("/index");}
            IQueryable<Order> orderQuery = _context.Orders;
            IQueryable<Item> itemQuery = _context.Items;
            var user = await _applicationUser.GetUserAsync(User);
            var item = await itemQuery.FirstOrDefaultAsync(i => i.Id == id);
            if (user == null || !User.Identity.IsAuthenticated || item == null)
            {
                TempData["PostError"] = "خطا لطفا درخواست خود را دوباره ثبت کنید";
                _ilogger.LogError("faild to find user");
                return RedirectToPage(new { id = id });

            }
            try {
                var order = await orderQuery.Include(o => o.OrderItems).FirstOrDefaultAsync(u => u.ApplicationUserName == user.UserName
                && u.Status == Order.OrderStatus.Pending);
                if(order == null)
                {
                    TempData["PostError"] = "خطا لطفا درخواست خود را دوباره ثبت کنید";
                    _ilogger.LogError("Faild to delete order");
                    return RedirectToPage(new { id = id });
                }
                var orderItems = order.OrderItems.FirstOrDefault(i => i.ItemId == id);
                if(orderItems == null)
                {
                    TempData["PostError"] = "خطا لطفا درخواست خود را دوباره ثبت کنید";
                    _ilogger.LogError("Faild to delete order");
                    return RedirectToPage(new { id = id });
                }
                
                order.OrderItems.Remove(orderItems);
                item.Stock += orderItems.Quantity;
               
                if (order.OrderItems.Any()) {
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
                return RedirectToPage(new { id = id });
            }
            await _context.SaveChangesAsync();
            _ilogger.LogInformation("order item crated seccessfully");
            TempData["PostSuccess"] = "آیتم با موفقیت حذف شد";
            return RedirectToPage(new { id = id });
        }
        public async Task<bool> LoadItemDetail(int id)
        {
            IQueryable<Item> query = _context.Items;
            if (id != 0)
            {
                var item = await query.FirstOrDefaultAsync(i => i.Id == id && i.Active == true);

                if (item == null) {
                    return false;
                        }
                ItemDetail = new DetailModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Price = item.Price ?? 0m,
                    Stock = item.Stock,
                    Description = item.Description,
                    Image = item.Image,
                    SpacialOffer = item.SpacialOffer,
                    SpacialPrice = item.SpacialPrice ?? 0m,
                    CategoryId = item.CategoryId,
                    Category = item.Category
                };
                return true;
            }
            return false;
        }
    }
}
