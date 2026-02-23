#nullable disable
using System.Text;
using System.Text.Json;

namespace GiftShop.Services
{
    
    public class SendPulseService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "https://api.sendpulse.com";
        private readonly string _userId;
        private readonly string _secret;
        public SendPulseService(IConfiguration config, IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _userId = config["SendPulse:UserId"];
            _secret = config["SendPulse:Secret"];
        }
        public async Task SendEmailAsync(string toEmail, string subject, string html) 
        {
            var payload = new
            {
                sender_name = "Tabriz Gift",
                sender_email = "ali.mahdavi.p1984@gmail.com",
                subject = subject,
                html = html,
                to = new[] { new { email = toEmail } }
            };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_userId}:{_secret}"));
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
            var response = await _httpClient.PostAsync($"{_baseUrl}/smtp/emails", content);
            response.EnsureSuccessStatusCode();

        }
    }
}
