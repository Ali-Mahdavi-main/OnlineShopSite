using System.ComponentModel.DataAnnotations;

namespace GiftShop.Model
{
        public class InputModel
        {
            [Required(ErrorMessage = "نام و نام خانوادگی نمیتواند خالی باشد")]
            [Length(minimumLength:3, maximumLength:50,ErrorMessage = "فرمت نام و نام خانوادگی صحیح نیست") ]
            [RegularExpression(@"^[\u0600-\u06FF\s]+$",ErrorMessage ="نام و نام خانوادگی حتما باید فارسی باشد")]
            [Display(Name = "نام و نام خانوادگی")]
            public string FullName { set; get; }

            [Required(ErrorMessage = "شماره موبایل نمی تواند خالی باشد")]
            [Length(11, 11, ErrorMessage = "شماره موبایل نامعتبر است")]
            [Phone(ErrorMessage = "شماره موبایل نامعتبر است")]
            [Display(Name = "شماره موبایل")]
            public string PhoneNumber { set; get; }

            [Required(ErrorMessage = "ایمیل نمیتواند خالی باشد")]
            [EmailAddress(ErrorMessage = "فرمت وارد شده اشتباه است")]
            [Display(Name = "ایمیل")]
            public string Email { get; set; }

            [Required(ErrorMessage = "آدرس نمیتواند خالی باشد")]
            [MinLength(5, ErrorMessage = "آدرس خیلی کوتاه است")]
            [MaxLength(300, ErrorMessage = "آدرس نمیتواند بیشتر از 300 حروف باشد")]
            [RegularExpression(@"^[\u0600-\u06FF\d\s]+$", ErrorMessage = "آدرس حتما باید فارسی باشد")]
            [Display(Name = "آدرس")]
            public string Address { get; set; }

            [Required(ErrorMessage = "کد پستی نمیتواند خالی باشد")]
            [Length(10, 10, ErrorMessage = "کد پستی باید 10 رقم باشد")]
            [RegularExpression(@"^[0-9]+$", ErrorMessage = "فرمت وارد شده اشتباه است")]
            public string PostalCode { get; set; }

            [Required(ErrorMessage = " ")]
             public string State { get; set; }

            [Required(ErrorMessage = "لطفا شهر و استان را انتخواب کنید")]
            public string City { get; set; }
        }
    }

