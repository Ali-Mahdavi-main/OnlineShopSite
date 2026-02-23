namespace GiftShop.Model
{
    public class DetailModel
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = string.Empty;
 
        public decimal? Price { get; set; } = 0;

        public int Stock { get; set; } = 0;
        public string Description { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;
        public bool SpacialOffer { get; set; } = false;

        public decimal? SpacialPrice { get; set; } = 0;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = new();
    }
}
