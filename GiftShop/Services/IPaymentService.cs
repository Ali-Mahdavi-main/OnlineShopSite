namespace GiftShop.Services
{
    public interface IPaymentService
    {
        Task<String> CreateRequestAsync(int Amount, string CallbackUrl, string Description);
        Task<bool> VerifyRequestAsync(string Authority, int Amount);
    }
}
