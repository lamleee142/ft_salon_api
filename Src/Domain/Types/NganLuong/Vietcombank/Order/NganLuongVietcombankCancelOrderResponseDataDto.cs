namespace Core.Domain.Types.NganLuong.Vietcombank.Order
{
    public class NganLuongVietcombankCancelOrderResponseDataDto : BaseDto
    {
        [JsonProperty("order_code")]
        public string OrderCode { get; set; }

        [JsonProperty("status")]
        public NganLuongPaymentOrderStates Status { get; set; }
    }
}
