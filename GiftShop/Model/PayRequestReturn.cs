using Newtonsoft.Json;

namespace GiftShop.Model
{
   
        public class ZarinPalData
        {
            [JsonProperty("code")]
            public int Code { get; set; }

            [JsonProperty("message")]
            public string Message { get; set; }

            [JsonProperty("authority")]
            public string Authority { get; set; }

            [JsonProperty("fee_type")]
            public string FeeType { get; set; }

            [JsonProperty("fee")]
            public int Fee { get; set; }
        }

        public class ZarinPalResponse
        {
            [JsonProperty("data")]
            public ZarinPalData Data { get; set; }

            [JsonProperty("errors")]
            public List<object> Errors { get; set; }
        }
}

