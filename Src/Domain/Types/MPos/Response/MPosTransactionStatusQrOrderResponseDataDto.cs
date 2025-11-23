namespace Core.Domain.Types.MPos.Response
{
    public class MPosTransactionStatusQrOrderResponseDataDto : BaseDto
    {
        public string ServiceName { get; set; } = "QR_GET_TRANSACTION_STATUS";

        public string OrderId { get; set; }

        public string Muid { get; set; }

        public string Amount { get; set; }

        public string TransStatus { get; set; }

        public string QrType { get; set; }

        public string PaymentIdentifier { get; set; }

        public DateTime TransDate { get; set; }
    }
}
