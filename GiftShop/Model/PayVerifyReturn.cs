using Newtonsoft.Json;

namespace GiftShop.Model
{
    public class ZarinPalVerifyData
    {
            [JsonProperty("code")]
            public long Code { get; set; }

            [JsonProperty("message")]
            public string Message { get; set; }

            [JsonProperty("card_hash")]
            public string CardHash { get; set; }

            [JsonProperty("card_pan")]
            public string CardPan { get; set; }

            [JsonProperty("ref_id")]
            public long RefId { get; set; }

            [JsonProperty("fee_type")]
            public string FeeType { get; set; }

            [JsonProperty("fee")]
            public long Fee { get; set; }
        
    }
    public class ZarinPalVerifyResponse
    {
            [JsonProperty("data")]
            public ZarinPalVerifyData Data { get; set; }

            [JsonProperty("errors")]
            public List<object> Errors { get; set; }

    }
}
