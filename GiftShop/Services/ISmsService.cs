namespace GiftShop.Services
{
    public interface ISmsService
    {
        public Task SendVarificationCodeAsync(string phone, string code);
    }
}