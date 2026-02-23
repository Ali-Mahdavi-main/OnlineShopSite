using GiftShop.Model;

namespace GiftShop.Services
{
    static public class PriceFormat
    {

        static public int GetTotalPriceRial(Order order) 
        {
            return GetTotalPrice(order) * 10;
        }
        static public int GetTotalPrice(Order order)
        {
            decimal orderTotalPrice = 0;
            foreach (var orderItem in order.OrderItems)
            {
                decimal unitPrice = orderItem.UnitPrice ?? 0;
                int quantity = orderItem.Quantity;
                decimal orderItemTotalPrice = unitPrice * quantity;
                orderTotalPrice += orderItemTotalPrice;
            }
            int intOrderTotalPrice = Convert.ToInt32(orderTotalPrice);
            return intOrderTotalPrice;
        }

        static public string ItemDisplayPrice (decimal price)
        {

            return price.ToString("###,###,##0");
        }

        static public decimal ItemRialPrice(decimal price)
        {
            return price * 10;
        }
    }
}
