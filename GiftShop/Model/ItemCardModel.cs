namespace GiftShop.Model
{
    public class ItemCardModel
    {
        public int Id { get; set; }
        public string Link { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string ImgAlt { get; set; } = string.Empty;
        public int Stock { get; set; } = 0;
        public decimal? Price { get; set; } = 0;
        public bool SpacialOffer { get; set; } = false;
        public decimal? DiscountedPrice { get; set; } = 0;

    }
}
