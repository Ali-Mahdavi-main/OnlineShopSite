// Pages/Index.cshtml.cs
using System.Threading.Tasks;
using GiftShop.Data;
using GiftShop.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GiftShop.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }
        public List<ItemCardModel> SpacialItemCards { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<PannelCardModel> PannelCards { get; set; } = new();

        public async Task OnGetAsync()
        {
            SpacialItemCards = await _context.Items
                .Where(item => item.SpacialOffer && item.Active == true)
                .OrderBy(item => item.Name)
                .Take(10)
                .Select(item => new ItemCardModel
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
                })
                .ToListAsync();
            IQueryable<Category> categoryQuery = _context.Categories.Include(c => c.Items).Where(c => c.Items.Count() >= 5);
            Categories = await categoryQuery.ToListAsync();
    
            PannelCards = new List<PannelCardModel>                   
            {
                // 1. لیوان و ماگ (Mug and Cup) - HALF SIZE (ColSize = 6)
                new PannelCardModel
                {
                    Title = "لیوان و ماگ",
                    ColSize = 6,
                    Image = "https://i.ibb.co/4w5YN3h1/mug.jpg",
                    BackgroundImage = "https://i.ibb.co/4w5YN3h1/mug.jpg",
                    ImageSize = 5
                },
               
                // 2. نوشت افزار (Stationery) - HALF SIZE (ColSize = 6)
                new PannelCardModel
                {
                    Title = "نوشت افزار",
                    ColSize = 6,
                    Image = "https://i.ibb.co/xtd5PtgK/stationery.jpg",
                    BackgroundImage = "https://i.ibb.co/xtd5PtgK/stationery.jpg",
                    ImageSize = 5
                },
                
                // 3. لوازم کمپینگ (Camping Gear) - FULL SIZE (ColSize = 12)
                new PannelCardModel
                {
                    Title = "لوازم کمپینگ",
                    ColSize = 12,
                    Image = "https://images.pexels.com/photos/1687845/pexels-photo-1687845.jpeg",
                    BackgroundImage = "https://i.ibb.co/MDZb02PP/trip.jpg",
                    ImageSize = 9
                },
               
                // 4. لوازم چوبی (Wooden Items) - HALF SIZE (ColSize = 6)
                new PannelCardModel
                {
                    Title = "لوازم چوبی",
                    ColSize = 6,
                    Image = "https://i.ibb.co/M57GtvKY/wooden.jpg",
                    BackgroundImage = "https://i.ibb.co/M57GtvKY/wooden.jpg",
                    ImageSize = 5
                },
               
                // 5. لوازم چینی و سرامیکی (Ceramic and Chinese Items) - HALF SIZE (ColSize = 6)
                new PannelCardModel
                {
                    Title = "لوازم چینی و سرامیکی",
                    ColSize = 6,
                    Image = "https://i.ibb.co/LdWsF2dc/chinese.jpg",
                    BackgroundImage = "https://i.ibb.co/LdWsF2dc/chinese.jpg",
                    ImageSize = 5
                }
            };
        }
    }
}