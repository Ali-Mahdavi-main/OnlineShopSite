using System.Globalization;
using GiftShop.Data;
using GiftShop.Model;
using GiftShop.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// سرویس ها
builder.Services.AddHttpClient();
// سرویس پرداخت
builder.Services.AddHttpClient<IPaymentService, ZarinPalSandboxService>();
//فریم ورک entity
builder.Services.AddDbContextPool<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// سرویس پیامک
builder.Services.AddSingleton<ISmsService, MockSmsService>();
// فریم ورک identity
builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedPhoneNumber = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// تنظیمات فریم ورک identity
builder.Services.Configure<IdentityOptions>(option =>
{
    option.User.RequireUniqueEmail = false;
    option.SignIn.RequireConfirmedEmail = false;
    option.SignIn.RequireConfirmedPhoneNumber = true;
    option.User.AllowedUserNameCharacters = "0123456789";
});
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = ".AspNetCore.Antiforgery";
});
var suportedCultures = new[]
{
    new CultureInfo("en-US"),
    new CultureInfo("fa-IR")
};
var app = builder.Build();
 static async Task SeedRolesAsync(IServiceProvider service)
{
    var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Customer", "Admin" };
    foreach (string role in roles)
    {
       if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
        
    }
}
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    await SeedRolesAsync(scope.ServiceProvider);
    if (!context.Categories.Any())
    {
        var categories = new List<Category>
        {
            new Category { Name = "عینک" },
            new Category { Name = "جعبه چوبی" },
            new Category { Name = "لوازم چوبی" },
            new Category { Name = "نوشت افزار" },
            new Category { Name = "لوازم سفر" },
            new Category { Name = "چینی و سرامیکی" }
        };

        context.Categories.AddRange(categories);
        context.SaveChanges();
    }
    foreach(var category in context.Categories)
    {
        if (string.IsNullOrEmpty(category.Name))
        {
            context.Categories.Remove(category);
        }
    }
    if (!context.Items.Any())
    {
        var categories = context.Categories.ToDictionary(c => c.Name, c => c);
        var items = new List<Item>
        {
             new Item { Name = "کیت خوشنویسی", Price = 900m, Stock = 5, Description = "یک کیت خوشنویسی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/71XRVdVK-sL.jpg", SpacialOffer = true, SpacialPrice = 725m, Category = categories["نوشت افزار"] },
             new Item { Name = "عینک گربه‌ای", Price = 1250m, Stock = 46, Description = "یک عینک گربه‌ای با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/71uhPE2pc6L._AC_UF894,1000_QL80_.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["عینک"] },
             new Item { Name = "پایه جواهرات چوبی", Price = 450m, Stock = 32, Description = "یک پایه جواهرات چوبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/21820121/r/il/831956/3712893609/il_570xN.3712893609_hm3l.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["لوازم چوبی"] },
             new Item { Name = "عینک خلبانی", Price = 1900m, Stock = 42, Description = "یک عینک خلبانی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/81A3nL1orDL.jpg_BO30,255,255,255_UF900,850_SR1910,1000,0,C_QL100_.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["عینک"] },
             new Item { Name = "گوشی ایمنی", Price = 325m, Stock = 9, Description = "یک گوشی ایمنی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/61f2OxDvTlL._AC_UF1000,1000_QL80_.jpg", SpacialOffer = true, SpacialPrice = 260m, Category = categories["لوازم سفر"] },
             new Item { Name = "جوراب‌های فشاری", Price = 600m, Stock = 48, Description = "یک جوراب‌های فشاری با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://cdn.thewirecutter.com/wp-content/media/2024/02/compressionsocks-2048px-09943.jpg?auto=webp&quality=75&width=1024", SpacialOffer = false, SpacialPrice = null, Category = categories["لوازم سفر"] },
             new Item { Name = "جعبه جواهرات", Price = 1750m, Stock = 26, Description = "یک جعبه جواهرات با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.ebayimg.com/images/g/jqAAAOSwUrZiy26p/s-l400.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["جعبه چوبی"] },
             new Item { Name = "سازمان‌دهنده گوشواره", Price = 475m, Stock = 9, Description = "یک سازمان‌دهنده گوشواره با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/10011973/r/il/4173f0/2730288613/il_570xN.2730288613_lhd6.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["جعبه چوبی"] },
             new Item { Name = "جاکلیدی چوبی", Price = 175m, Stock = 4, Description = "یک جاکلیدی چوبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/91OG+boAE7L._AC_UF894,1000_QL80_.jpg", SpacialOffer = true, SpacialPrice = 140m, Category = categories["لوازم چوبی"] },
             new Item { Name = "ساعت چوبی", Price = 700m, Stock = 44, Description = "یک ساعت چوبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/31495947/r/il/8cea66/3379254563/il_570xN.3379254563_szas.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["لوازم چوبی"] },
             new Item { Name = "خودنویس", Price = 1400m, Stock = 25, Description = "یک خودنویس با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://www.gouletpens.com/cdn/shop/articles/Holiday-Gift-Guides-2024-Price-Under35-1.jpg?v=1733496386", SpacialOffer = false, SpacialPrice = null, Category = categories["نوشت افزار"] },
             new Item { Name = "مداد رنگی", Price = 750m, Stock = 30, Description = "یک مداد رنگی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/81SZT0n8IJL.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["نوشت افزار"] },
             new Item { Name = "دفتر خاطرات سفر", Price = 2250m, Stock = 1, Description = "یک دفتر خاطرات سفر با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/9633435/r/il/b3530d/2155529085/il_570xN.2155529085_38e1.jpg", SpacialOffer = true, SpacialPrice = 1900m, Category = categories["لوازم سفر"] },
             new Item { Name = "جعبه یادگاری کوچک", Price = 900m, Stock = 18, Description = "یک جعبه یادگاری کوچک با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/61T+qlVeQAL._AC_UF894,1000_QL80_.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["جعبه چوبی"] },
             new Item { Name = "برنامه‌ریز", Price = 375m, Stock = 28, Description = "یک برنامه‌ریز با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/48308876/r/il/b1f5d6/5600244234/il_570xN.5600244234_lj73.jpg", SpacialOffer = true, SpacialPrice = 300m, Category = categories["نوشت افزار"] },
             new Item { Name = "ست خط‌کش", Price = 275m, Stock = 47, Description = "یک ست خط‌کش با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/71EOF6ppIcL._AC_UF1000,1000_QL80_.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["نوشت افزار"] },
             new Item { Name = "بالش گردنی", Price = 750m, Stock = 49, Description = "یک بالش گردنی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://cld.accentuate.io/7728576987189/1728430173679/Airjustable_BelowTheFold_6ways.jpg?v=1728430173679&options=&width=1920", SpacialOffer = true, SpacialPrice = 625m, Category = categories["لوازم سفر"] },
             new Item { Name = "کیف پول مسافرتی", Price = 400m, Stock = 41, Description = "یک کیف پول مسافرتی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/18136975/r/il/aea548/1795610010/il_570xN.1795610010_qp3e.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["لوازم سفر"] },
             new Item { Name = "دفترچه یادداشت", Price = 600m, Stock = 33, Description = "یک دفترچه یادداشت با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.ytimg.com/vi/PfY2Y_mspQU/maxresdefault.jpg", SpacialOffer = true, SpacialPrice = 490m, Category = categories["نوشت افزار"] },
             new Item { Name = "دفتر طراحی", Price = 900m, Stock = 35, Description = "یک دفتر طراحی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/71QyRKxM9UL._AC_UF894,1000_QL80_.jpg", SpacialOffer = true, SpacialPrice = 725m, Category = categories["نوشت افزار"] },
             new Item { Name = "سازمان‌دهنده میز", Price = 800m, Stock = 8, Description = "یک سازمان‌دهنده میز با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/716S6bzFQuL._AC_UF894,1000_QL80_.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["نوشت افزار"] },
             new Item { Name = "فنجان چای کونگ فو", Price = 1050m, Stock = 20, Description = "یک فنجان چای کونگ فو با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/51GyIVR9ZeL._AC_UF894,1000_QL80_.jpg", SpacialOffer = true, SpacialPrice = 875m, Category = categories["چینی و سرامیکی"] },
             new Item { Name = "شال ابریشمی", Price = 2100m, Stock = 6, Description = "یک شال ابریشمی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/8495493/r/il/2be366/3450245400/il_570xN.3450245400_65r6.jpg", SpacialOffer = true, SpacialPrice = 1750m, Category = categories["چینی و سرامیکی"] },
             new Item { Name = "نگهدارنده پاسپورت", Price = 450m, Stock = 49, Description = "یک نگهدارنده پاسپورت با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/19096504/r/il/bc8814/2298020518/il_570xN.2298020518_4zws.jpg", SpacialOffer = true, SpacialPrice = 360m, Category = categories["لوازم سفر"] },
             new Item { Name = "قاب چوبی", Price = 550m, Stock = 36, Description = "یک قاب چوبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/71y5OA+qWcL._AC_UF894,1000_QL80_.jpg", SpacialOffer = true, SpacialPrice = 425m, Category = categories["لوازم چوبی"] },
             new Item { Name = "عینک مسدود کننده نور آبی", Price = 1100m, Stock = 28, Description = "یک عینک مسدود کننده نور آبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/71p3LZUdVvL._AC_UF1000,1000_QL80_.jpg", SpacialOffer = true, SpacialPrice = 900m, Category = categories["عینک"] },
             new Item { Name = "ست زیر لیوانی چوبی", Price = 475m, Stock = 45, Description = "یک ست زیر لیوانی چوبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/61P1-zRCoiL._AC_UF894,1000_QL80_.jpg", SpacialOffer = true, SpacialPrice = 390m, Category = categories["لوازم چوبی"] },
             new Item { Name = "ماسک چشم", Price = 350m, Stock = 43, Description = "یک ماسک چشم با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/71ag4MmCfjL._AC_UF1000,1000_QL80_.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["لوازم سفر"] },
             new Item { Name = "پازل چوبی", Price = 800m, Stock = 34, Description = "یک پازل چوبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/81NdawyxEgL.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["لوازم چوبی"] },
             new Item { Name = "چراغ چوبی", Price = 425m, Stock = 15, Description = "یک چراغ چوبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/60616075/r/il/e83e2d/7349006536/il_340x270.7349006536_g3ki.jpg", SpacialOffer = true, SpacialPrice = 340m, Category = categories["لوازم چوبی"] },
             new Item { Name = "برچسب چمدان", Price = 250m, Stock = 15, Description = "یک برچسب چمدان با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/9302989/r/il/b88b4a/6640315193/il_340x270.6640315193_bxb1.jpg", SpacialOffer = true, SpacialPrice = 200m, Category = categories["لوازم سفر"] },
             new Item { Name = "هنر دیواری چوبی", Price = 1400m, Stock = 4, Description = "یک هنر دیواری چوبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/25833566/r/il/973193/3204737620/il_fullxfull.3204737620_fma8.jpg", SpacialOffer = true, SpacialPrice = 1100m, Category = categories["لوازم چوبی"] },
             new Item { Name = "تخته برش چوبی", Price = 225m, Stock = 22, Description = "یک تخته برش چوبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/91yljbK0VzL._AC_UF894,1000_QL80_.jpg", SpacialOffer = true, SpacialPrice = 180m, Category = categories["لوازم چوبی"] },
             new Item { Name = "مجسمه بودا", Price = 750m, Stock = 32, Description = "یک مجسمه بودا با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/819qgoUNu2L.jpg", SpacialOffer = true, SpacialPrice = 600m, Category = categories["چینی و سرامیکی"] },
             new Item { Name = "ست دفترچه یادداشت", Price = 850m, Stock = 37, Description = "یک ست دفترچه یادداشت با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://www.bellobello.my/wp-content/uploads/2023/02/Creative-Notebook-Organizer-Sets-for-Corporate-Gifts.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["نوشت افزار"] },
             new Item { Name = "ست چای", Price = 650m, Stock = 31, Description = "یک ست چای با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/15468476/r/il/d27701/3029430549/il_570xN.3029430549_7ewd.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["چینی و سرامیکی"] },
             new Item { Name = "عینک آفتابی مربعی", Price = 900m, Stock = 7, Description = "یک عینک آفتابی مربعی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/41znoNWk+ML._AC_UY1000_.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["عینک"] },
             new Item { Name = "خودکار چوبی", Price = 450m, Stock = 27, Description = "یک خودکار چوبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/19687577/r/il/4cc9b1/3702761929/il_570xN.3702761929_tt8y.jpg", SpacialOffer = false, SpacialPrice = null, Category = categories["لوازم چوبی"] },
             new Item { Name = "جعبه یادگاری", Price = 1600m, Stock = 4, Description = "یک جعبه یادگاری با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://m.media-amazon.com/images/I/71cHwyv53QL._AC_UF894,1000_QL80_.jpg", SpacialOffer = true, SpacialPrice = 1300m, Category = categories["جعبه چوبی"] },
             new Item { Name = "جاکتابی چوبی", Price = 275m, Stock = 19, Description = "یک جاکتابی چوبی با کیفیت بالا مناسب برای هدیه دادن.", Image = "https://i.etsystatic.com/15351814/r/il/8c05a0/2607374154/il_570xN.2607374154_l91o.jpg", SpacialOffer = true, SpacialPrice = 210m, Category = categories["لوازم چوبی"] },
        };
        context.Items.AddRange(items);
        context.SaveChanges();
    }
}
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();

app.MapRazorPages();

app.Run();
