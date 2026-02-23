namespace GiftShop.Model
{
    //کلاس داشبورد ادمین
    public class Admin
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now; // تاریخ ساخت این کلاس 

        public decimal TotalSellPrice { get; set; } // کل مبلغ سفارش

        public List<int> SoldItemsId { get; set; } = new(); // آیدی آیتم های فروخته شده
        public string ApplicationUserName { get; set; } = ""; // اسم کاربری که سفارش را پرداخت کرده
    }
}
