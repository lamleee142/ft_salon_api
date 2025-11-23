namespace Core.Domain.Types.MPos.Response
{
    public class MPosCancelQrOrderResponseDataDto : BaseDto
    {
        public string ServiceName { get; set; } = "REMOVE_QR";

        public string OrderId { get; set; }

        public string Muid { get; set; }

        public string Amount { get; set; }
    }
}
