using System.Text.Json.Serialization;

namespace Core.Domain.Types.NganLuong
{
    public class NganLuongVietcombankPaymentRepsonseDataDto : BaseDto
    {
        [JsonProperty("data_qr")]
        [JsonPropertyName("data_qr")]
        public string QrCode { get; set; }
    }
}
