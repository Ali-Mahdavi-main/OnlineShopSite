namespace GiftShop.Model
{
    public class PannelCardModel
    {
        public string Title { get; set; } = "خالی";
        public int ColSize { get; set; }
        public string Image { get; set; } = string.Empty;
        public int ImageSize { get; set; }
        public string BackgroundImage { get; set; } = string.Empty;
        


        public int RowVerifir(int value)
        {
            return value <= 12 ? value > 0 ? value : 12 : 12;
        }
    }
}
