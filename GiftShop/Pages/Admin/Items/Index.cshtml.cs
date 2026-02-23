using GiftShop.Data;
using GiftShop.Model;
using GiftShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GiftShop.Pages.Admin.Items
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        protected AppDbContext _context;
        public ILogger<IndexModel> _ilogger;

        public IndexModel(AppDbContext context, ILogger<IndexModel> ilogger)
        {
            _context = context;
            _ilogger = ilogger;
        }

        [BindProperty(SupportsGet = true)]
        public string Query { set; get; } //جستوجو

        [BindProperty]
        public int ItemIdToModifyStatus { set; get; } //آیدی آیتمی که قراره تغییر وضعیت بده
        public List<Item> Items { set; get; }
        public List<Category> Categories { set; get; }
        public async Task OnGetAsync(int? categoryId, string? price, bool? specialprice)
        {
            await InjectFromDb(categoryId, price, specialprice);
        }

        private async Task InjectFromDb(int? categoryId, string? price, bool? specialprice)
        {
            IQueryable<Item> itemQuery = _context.Items.OrderDescending();
            if (!Query.IsNullOrEmpty())
            {
                itemQuery = itemQuery.Where(i => i.Name.Contains(Query) || i.Category.Name.Contains(Query));
            }
            if (categoryId.HasValue)
            {
                itemQuery = itemQuery.Where(i => i.CategoryId == categoryId);
            }
            if (specialprice == true)
            {
                itemQuery = itemQuery.Where(i => i.SpacialOffer == true);
            }
            if (!price.IsNullOrEmpty())
            {
                itemQuery = price == "lowest" ? itemQuery.OrderBy(i => i.Price) : itemQuery.OrderByDescending(i => i.Price);
            }
            IQueryable<Category> categoryQuery = _context.Categories.OrderDescending();
            Items = await itemQuery.ToListAsync();
            Categories = await categoryQuery.ToListAsync();
        }

        //فانکشن پست عوض کردن حالت آیتم
        public async Task<IActionResult> OnPostChangeItemStatusAsync(int? categoryId, string? price, bool? specialprice)
        {
            await InjectFromDb(categoryId, price, specialprice);
            _ilogger.LogInformation("ItemIdToModifyStatus: " + ItemIdToModifyStatus);
            if (ItemIdToModifyStatus != 0)
            {
                IQueryable<Item> itemQuery = _context.Items;
                var item = itemQuery.FirstOrDefault(i => i.Id == ItemIdToModifyStatus);
                if(item != null)
                {
                    item.Active = item.Active == false;
                    await _context.SaveChangesAsync();
                   return Page();
                }
            }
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
