using Kavenegar;
#nullable disable

namespace GiftShop.Services
{
    public class SmsService : ISmsService
    {
        private readonly KavenegarApi _api;
        private readonly string _senderNumber;
        private readonly ILogger<SmsService> _logger;

        public SmsService(IConfiguration config, ILogger<SmsService> logger)
        {
            _api = new KavenegarApi(config["Kavenegar:ApiKey"]);
            _senderNumber = config["Kavenegar:SenderNumber"];
            _logger = logger;
        }

        public async Task SendVarificationCodeAsync(string phone, string code)
        {
            _logger.LogInformation("Sending real SMS to {Phone}", phone);

            await Task.Run(() =>
                _api.Send(_senderNumber, phone,
                    $"تبریز گیفت \nکد تایید شما: {code}")
            );

            _logger.LogInformation("SMS successfully sent to {Phone}", phone);
        }

     
    }
}