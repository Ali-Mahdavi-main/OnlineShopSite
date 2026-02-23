namespace GiftShop.Model
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending; // pending, completed, diliverd
        public string Authority { get; set; } = string.Empty;
        public DateTime? PaymentDate { get; set; }
        public string ApplicationUserName { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new();

        public enum OrderStatus
        {
            Pending,
            Completed,
            Diliverd
        }
    }
}