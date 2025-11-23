using System.Text.Json.Serialization;

namespace Core.Domain.Types.NganLuong.Vietcombank.Order
{
    public class NganLuongVietcombankOrderResponseDataDto : BaseDto
    {
        [JsonProperty("checkout_url")]
        [JsonPropertyName("checkout_url")]
        public string CheckoutUrl { get; set; }

        [JsonProperty("token_code")]
        [JsonPropertyName("token_code")]
        public string TokenCode { get; set; }
    }
}
