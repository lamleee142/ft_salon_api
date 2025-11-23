namespace Core.Domain.Types.MPos.Input
{
    public class MPosGetTracsactionStatusQrOrderInputDataDto : BaseDto
    {
        public string ServiceName { get; set; } = "QR_GET_TRANSACTION_STATUS";

        public string OrderId { get; set; }

        public string Muid { get; set; }

        public string Amount { get; set; }
    }
}
