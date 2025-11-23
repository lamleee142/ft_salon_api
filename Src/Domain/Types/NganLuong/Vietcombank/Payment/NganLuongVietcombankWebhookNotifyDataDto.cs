using Microsoft.AspNetCore.Mvc;

namespace Core.Domain.Types.NganLuong.Vietcombank.Payment
{
    public class NganLuongVietcombankWebhookNotifyDataDto : BaseDto
    {
        [FromQuery(Name = "token_code")]
        public string TokenCode { get; set; }

        [FromQuery(Name ="version")]
        public string Version { get; set; }

        [FromQuery(Name ="order_code")]
        public string OrderCode { get; set; }

        [FromQuery(Name ="order_description")]
        public string OrderDescription { get; set; }

        [FromQuery(Name ="amount")]
        public decimal Amount { get; set; }

        [FromQuery(Name ="sender_fee")]
        public decimal SenderFee { get; set; }

        [FromQuery(Name ="receiver_fee")]
        public decimal ReceiverFee { get; set; }

        [FromQuery(Name ="currency")]
        public string Currency { get; set; }

        [FromQuery(Name ="return_url")]
        public string ReturnUrl { get; set; }

        [FromQuery(Name ="cancel_url")]
        public string CancelUrl { get; set; }

        [FromQuery(Name ="notify_url")]
        public string NotifyUrl { get; set; }

        [FromQuery(Name ="status")]
        public NganLuongPaymentOrderStates Status { get; set; }

        [FromQuery(Name ="payment_method_code")]
        public string PaymentMethodCode { get; set; }

        [FromQuery(Name ="payment_method_name")]
        public string PaymentMethodName { get; set; }

        [FromQuery(Name ="message")]
        public string Message { get; set; }

        [FromQuery(Name ="message_error")]
        public string? MessageError { get; set; }

        [FromQuery(Name ="checksum")]
        public string Checksum { get; set; }
    }
}
