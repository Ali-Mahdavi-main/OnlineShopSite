using Microsoft.AspNetCore.Identity;

namespace GiftShop.Model
{
    public class ApplicationUser : IdentityUser
    {
       public string? FullName { get; set; } // نام کامل کاربر
       public string? IdNumber { get; set; } // کد ملی کاربر
       public string? State { get; set; } // استان محل سکونت کاربر
       public string? City { get; set; } // شهر محل سکونت کاربر
       public string? Address { get; set; } // آدرس کامل کاربر
       public string? PostalCode { get; set; } // کد پستی کاربر
        public bool UserCompeletedHisInformation { get; set; } // کاربر مشخصات خود را تکمیل کرده است

       public List<Order> Orders { get; set; } = new(); // سفارش ها
    }
}
