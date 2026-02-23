using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using GiftShop.Data;
using GiftShop.Model;
using GiftShop.Services.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.EntityFrameworkCore;


namespace GiftShop.Pages.Admin.Items
{
    [Authorize(Roles = "Admin")]
    public class ModifyItemModel : PageModel
    {
        private readonly IWebHostEnvironment _env;
        private AppDbContext _context;
        private ILogger<ModifyItemModel> _logger;

        public ModifyItemModel(IWebHostEnvironment env, AppDbContext appDbContext, ILogger<ModifyItemModel> logger)
        {
            _env = env;
            _context = appDbContext;
            _logger = logger;
        }
        // ایدی ایتمی که قراره ویرایش بشه
        [BindProperty(SupportsGet = true)]
        public int ItemId { get; set; }
        // اگه روی ویرایش ایتم بزنید حالت ادیت مود میشه
        // اگه روی ساخت ایتم جدید بزنید حالت ساخت ایتم جدید
        public bool EditMode { get; set; }
        // ایتمی که از دیتابیس گرفته میشه
        public Item Item { get; set; }
        // کتگوری هایی که از دیتابیس گرفته میشه
        public List<Category> Categories { set; get; }
        public SelectList CategoriesList { get; set; }

        //بخش ورودی کاربر
        [BindProperties]
        public class UserInput()
        {
            // فایل تصویر
            [RequiredIf("EditMode", false, ErrorMessage ="لطفا تصویر آیتم را انتخواب کنید")]
            [Display(Name = "تصویر آیتم")]
            public IFormFile? ImageFile { get; set; }
            //تصویر
            public string? Image { get; set; }
            //نام
            [Required(ErrorMessage = "نام نمی تواند خالی باشد")]
            [Length(1, 30, ErrorMessage = "اسم نباید کم تر از 1 و بیشتر از 30 حرف باشد ")]
            [Display(Name = "اسم آیتم")]
            public string Name { get; set; }
            //معرفی
            [Required(ErrorMessage = "معرفی آیتم نمی تواند خالی باشد")]
            [Length(1, 100, ErrorMessage = "معرفی محصول نباید کم تر از 1 و بیشتر از 100 حرف باشد ")]
            [Display(Name = "معرفی آیتم")]
            public string Description { get; set; }
            //قیمت
            [Required(ErrorMessage = "قیمت نمی تواند خالی باشد")]
            [Range(1000, 100000000, ErrorMessage = "قیمت آیتم نباید کم تر از 1000 تومان و بیشتر از 100/000/000 تومان باشد  ")]
            [Display(Name = "قیمت آیتم")]
            public decimal Price { get; set; } = 0;
            //تخفیف
            [Display(Name = "تخفیف دارد؟")]
            public bool Discount { get; set; } = false;
            //قیمت بعد تخفیف
            [RequiredIf("Discount", true, ErrorMessage = "لطفا مقداری را وارد کنید")]
            [Range(0, 100000000, ErrorMessage = "قیمت تخفیف نباید کم تر از 1000 تومان باشد  ")]
            [LessThan("Price", ErrorMessage = "مقدار وارد شده نمی تواند بیشتر از قیمت اصلی باشد")]
            [Display(Name = "قیمت با تخفیف")]
            public decimal? DiscountPrice { get; set; }
            //موجودی
            [Required(ErrorMessage = "موجودی نمی تواند خالی باشد")]
            [Display(Name = "موجودی")]
            [Range(0, 1000, ErrorMessage = "موجودی نمیتواند بیشتر از 1000 عدد و کمتر از 0 باشد")]
            public int Stock { get; set; } = 0;
            //دسته بندی
            [Required(ErrorMessage = "دسته بندی نمی تواند خالی باشد")]
            [Range(1, int.MaxValue, ErrorMessage = "دسته بندی نمی تواند خالی باشد")]
            [Display(Name = "دسته بندی")]
            public int CategoryId { get; set; }
            // حالت ویرایش
            public bool EditMode { get; set; }

        }
        [BindProperty]
        public UserInput Input { set; get; }

        public async Task OnGetAsync()
        {
            await PopulateCategoriesAsync();
            if (Item != null)
            {
                EditMode = true;
                Input = new UserInput
                {
                    Image = Item.Image,
                    Name = Item.Name,
                    Description = Item.Description,
                    Price = Item.Price.HasValue ? (decimal)Item.Price : 0,
                    DiscountPrice = Item.SpacialPrice.HasValue ? (decimal)Item.SpacialPrice : 0,
                    CategoryId = Item.CategoryId,
                    Stock = Item.Stock,
                    Discount = Item.SpacialOffer,
                    EditMode = this.EditMode

                };
                return;
            }
            EditMode = false;
        }

        private async Task PopulateCategoriesAsync()
        {
            IQueryable<Item> itemQuery = _context.Items;
            IQueryable<Category> categoryQuery = _context.Categories;
            Item = await itemQuery.Include(i => i.Category).FirstOrDefaultAsync(i => i.Id == ItemId);
            Categories = await categoryQuery.ToListAsync();
            CategoriesList = new SelectList(Categories, "Id", "Name");
            return;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // ۱. پر کردن لیست‌ها و وضعیت ویرایش برای حالتی که با خطا به صفحه برمی‌گردیم
            await PopulateCategoriesAsync();
            _logger.LogInformation($"price value is: {Input.Price}");
            EditMode = Input.EditMode;

            // ۲. بررسی دستی فایل 
            if (Input.ImageFile != null)
            {
                var supportedTypes = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExt = Path.GetExtension(Input.ImageFile.FileName).ToLower(); // ToLower اینجا مهمه

                if (Input.ImageFile.Length > 10 * 1024 * 1024)
                    ModelState.AddModelError("Input.ImageFile", "حجم فایل نباید بیشتر از 10 مگابایت باشد");

                if (!supportedTypes.Contains(fileExt))
                    ModelState.AddModelError("Input.ImageFile", "فرمت فایل نامعتبر است.");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogError("اعتبارسنجی فرم با خطا مواجه شد.");
                return Page();
            }

            string fileName = "";

            // ۳. مدیریت آپلود فایل
            if (Input.ImageFile != null)
            {
                fileName = Guid.NewGuid().ToString() + Path.GetExtension(Input.ImageFile.FileName);
                // مسیر فیزیکی فقط برای ذخیره کردن استفاده میشه
                string physicalPath = Path.Combine(_env.WebRootPath, "image", "Items", fileName);

                using (var fileStream = new FileStream(physicalPath, FileMode.Create))
                {
                    await Input.ImageFile.CopyToAsync(fileStream);
                }
            }

            // ۴. عملیات ویرایش یا ایجاد
            if (EditMode && Item != null) // Item توسط PopulateCategoriesAsync لود شده
            {
                if (Input.ImageFile != null)
                {
                    // پاک کردن عکس قدیمی
                    if (!string.IsNullOrEmpty(Item.Image))
                    {
                        string oldPath = Path.Combine(_env.WebRootPath, "image", "Items", Item.Image);
                        if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                    }
                    Item.Image = fileName;
                }

                Item.Name = Input.Name;
                Item.Description = Input.Description;
                Item.Stock = Input.Stock;
                Item.Price = Input.Price;
                Item.SpacialOffer = Input.Discount;
                Item.SpacialPrice = Input.DiscountPrice;
                Item.CategoryId = Input.CategoryId;

                _context.Items.Update(Item);
            }
            else
            {
                var newItem = new Item
                {
                    Image = fileName,
                    Name = Input.Name,
                    Description = Input.Description,
                    Stock = Input.Stock,
                    Price = Input.Price,
                    SpacialOffer = Input.Discount,
                    SpacialPrice = Input.DiscountPrice,
                    CategoryId = Input.CategoryId
                };
                _context.Items.Add(newItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("/Admin/Items/Index");
        }
        
    }
}
