using System.ComponentModel.DataAnnotations;
using GiftShop.Services;

namespace GiftShop.Model
{
    public class Item
    {
        public int Id { get; set; } = 0;
        [Required]
        public bool Active { get; set; } = true;
        public string Name { get; set; } = string.Empty;
        [Required]
        public decimal? Price { get; set; } = 0;
        public int Stock { get; set; } = 0;
        public string Description { get; set; } = string.Empty;
        public DateTime ModifyDate { get; set; } = DateTime.Now;
        public string Image { get; set; } = string.Empty;
        public bool SpacialOffer { get; set; } = false;

        public decimal? SpacialPrice { get; set; } = 0;
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
