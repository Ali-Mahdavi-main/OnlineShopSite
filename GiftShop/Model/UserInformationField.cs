namespace GiftShop.Model
{
    // کلاس برای ثبت و نشان دادن اطلاعات کاربران در ینل مدیریت کاربر
    public class UserInformationField
    {
        public string Title { get; set; } = "ثبت نشده";
        public string Value { get; set; } = "ثبت نشده";
        public string? SecondValue { get; set; }
        public InputModel? InputModel { get; set; }
    }
}
