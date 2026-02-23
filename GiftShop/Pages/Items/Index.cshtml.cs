using System.Threading.Tasks;
using Azure.Core;
using GiftShop.Data;
using GiftShop.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GiftShop.Pages.Items
{  
    public class IndexModel : PageModel
    {
        protected readonly AppDbContext _context;
        public ILogger<IndexModel> _ilogger;

        public IndexModel(AppDbContext context, ILogger<IndexModel> ilogger)
        {
            _context = context;
            _ilogger = ilogger;
        }
        [BindProperty(SupportsGet = true)]
        public string Query { set; get; }
        public List<ItemCardModel> ItemCards { get; set; } = new();
        public Dictionary<string, string> CurrentRouteValues;
            

        public async Task OnGet(int? categoryId, string? price, bool? specialprice)
        {
            IQueryable<Item> query = _context.Items;
            
            if (categoryId.HasValue)
            {
                query = query.Where(i => i.CategoryId == categoryId.Value);
            }
            if (!string.IsNullOrEmpty(price))
            {
                query = price == "highest" ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price);
            }
            if (specialprice == true)
            {
                query = query.Where(p => p.SpacialOffer == true);
            }
            if (!string.IsNullOrEmpty(Query))
            {
                query = query.Where(i => i.Name.Contains(Query));
            }
            query = query.Where(i => i.Active == true);
            var items = await query.ToListAsync();
            ItemCards = items.Select(item => new ItemCardModel
            {
                Id = item.Id,
                Title = item.Name,
                Image = item.Image,
                ImgAlt = item.Name,
                Link = $"/Items/ItemDetail/",
                Stock = item.Stock,
                Price = item.Price,
                SpacialOffer = item.SpacialOffer,
                DiscountedPrice = item.SpacialPrice ?? 0
            }).ToList();
            
        }
       
    }
}
