// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
using GiftShop.Model;
using Microsoft.AspNetCore.Mvc;
namespace GiftShop.Services
{
    public class ZarinPalSandboxService : IPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly string _merchantId;
        private readonly ILogger<ZarinPalSandboxService> _logger;

        public ZarinPalSandboxService(
            HttpClient httpClient,
            IConfiguration config,
            ILogger<ZarinPalSandboxService> logger
            )
        {
            _httpClient = httpClient;
            _merchantId = config["ZarinPalTest:MerchantId"]!;
            _logger = logger;
        }

        public async Task<string?> CreateRequestAsync(int amount, string callbackUrl, string description)
        {
            _httpClient.BaseAddress = new Uri("https://sandbox.zarinpal.com/");
            _logger.LogInformation($"MerchantId: {_merchantId}");
            var request = new
            {
                merchant_id = _merchantId,
                amount,
                callback_url = callbackUrl,
                description
            };
            try { 
            var response = await _httpClient.PostAsJsonAsync(
                "pg/v4/payment/request.json",
                request
            );

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Zarinpal HTTP Error: {error}");
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<ZarinPalResponse>();

            if (result?.Data?.Code != 100)
            {
                _logger.LogError($"Zarinpal failed: {result?.Data?.Message}");
                return null;
            }

            return result.Data.Authority;
            }
            catch
            {
                
                return null;
            }
            
        }
        // تایید درخواست پرداخت آزمایشی
        public async Task<bool> VerifyRequestAsync(string authority, int amount) {
            _httpClient.BaseAddress = new Uri("https://sandbox.zarinpal.com/");
            var request = new
               {
                   merchant_id = _merchantId,
                   authority,
                   amount,
               };

                var response = await _httpClient.PostAsJsonAsync(
                    "pg/v4/payment/verify.json",
                     request
                    );

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
            _logger.LogError($"Zarinpal HTTP Error: {error}");
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<ZarinPalVerifyResponse>();

            if (result?.Data?.Code == 100)
            {
                _logger.LogInformation($"Zarinpal successed: {result?.Data?.Message}");
                return true;
            }
            _logger.LogError($"Zarinpal Failed: {result?.Data?.Message}");
            return false;

        }
    }
}