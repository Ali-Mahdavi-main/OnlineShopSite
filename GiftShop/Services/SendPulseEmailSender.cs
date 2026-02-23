using Microsoft.AspNetCore.Identity.UI.Services;

namespace GiftShop.Services
{
    public class SendPulseEmailSender : IEmailSender
    {
        private readonly SendPulseService _sendPulseService;
        public SendPulseEmailSender(SendPulseService sendPulseService)
        {
            _sendPulseService = sendPulseService;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
          await _sendPulseService.SendEmailAsync(email, subject, htmlMessage);
        }
    }
}
