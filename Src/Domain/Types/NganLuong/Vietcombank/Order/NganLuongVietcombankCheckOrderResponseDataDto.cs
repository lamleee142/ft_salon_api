namespace Core.Domain.Types.NganLuong.Vietcombank.Order
{
    public class NganLuongVietcombankCheckOrderResponseDataDto : BaseDto
    {
        [JsonProperty("token_code")]
        public string TokenCode { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("order_code")]
        public string OrderCode { get; set; }

        [JsonProperty("order_description")]
        public string OrderDescription { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("sender_fee")]
        public decimal SenderFee { get; set; }

        [JsonProperty("receiver_fee")]
        public decimal ReceiverFee { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("return_url")]
        public string ReturnUrl { get; set; }

        [JsonProperty("cancel_url")]
        public string CancelUrl { get; set; }

        [JsonProperty("notify_url")]
        public string NotifyUrl { get; set; }

        [JsonProperty("status")]
        public NganLuongPaymentOrderStates Status { get; set; }

        [JsonProperty("payment_method_code")]
        public string PaymentMethodCode { get; set; }

        [JsonProperty("payment_method_name")]
        public string PaymentMethodName { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("message_error")]
        public string? MessageError { get; set; }

        [JsonProperty("checksum")]
        public string Checksum { get; set; }
    }
}
