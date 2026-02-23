using Kavenegar;
using Microsoft.Extensions.Logging;
#nullable disable
namespace GiftShop.Services
{
    public class MockSmsService : ISmsService
    {
        private ILogger<MockSmsService> _logger;
        public MockSmsService(ILogger<MockSmsService> logger)
        {
            _logger = logger;
        }
        public async Task SendVarificationCodeAsync(string phone, string code) {
            await Task.Run(() => _logger.LogInformation($"{phone}, تبریز گیفت \n کد تایید شما: {code}"));
            
      
        }
    }
}
