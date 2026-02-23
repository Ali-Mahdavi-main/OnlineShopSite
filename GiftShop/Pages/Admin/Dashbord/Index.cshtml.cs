using System.Linq;
using GiftShop.Data;
using GiftShop.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;

namespace GiftShop.Pages.Admin.Dashbord
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        private  ILogger<IndexModel> _logger;

        public IndexModel(AppDbContext context, ILogger<IndexModel> logger)
        {
            _context = context;
            _logger = logger;
        }
        public List<Item> Items;
        public List<Model.Admin> AdminContent;
        public string? SaleJson;
        public string? ItemJson;

        public void OnGet()
        {
            IQueryable<Model.Admin> adminQuery = _context.Admin;
            var adminItem = adminQuery.ToList();

            //ساخت لیست فروش json
            List<(string Date, decimal Price)> Sales = new();
             adminItem.ForEach(a => Sales.Add((a.Date.ToString("yyyy,MM,dd"), a.TotalSellPrice)));
            var cleanSaleData = Sales.Select(s => new
            {
                date = s.Date,
                price = s.Price
            }).ToList();
            SaleJson = cleanSaleData.ToJson();
            //لیست آیتم های پرفروش
            List<(string Date, List<int> ItemsID)> ListOfItemsSold = new();
            adminItem.ForEach(admin => ListOfItemsSold.Add((admin.Date.ToString("yyyy,MM,dd"), admin.SoldItemsId)));

            var cleanItemData = ListOfItemsSold.Select(i => new
            {
                date = i.Date,
                itemsid = i.ItemsID
            });
            ItemJson = cleanItemData.ToJson();
            _logger.LogInformation(ItemJson);
        }
        public async Task<JsonResult> OnGetItemsDetail(string ids)
        {
            List<int> listOfId = ids.Split(',').Select(int.Parse).ToList();
            IQueryable<Item> itemQuery = _context.Items;
            var items = itemQuery.Where(i => listOfId.Contains(i.Id));
            var itemsName = items.Select(i => new
            {
                id = i.Id,
                name = i.Name
            });
            var itemsJson = await itemsName.ToListAsync();
            return new JsonResult(itemsJson);
        }
    }
}
