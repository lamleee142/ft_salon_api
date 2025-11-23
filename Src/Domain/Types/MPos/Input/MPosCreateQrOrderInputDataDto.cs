namespace Core.Domain.Types.MPos.Input
{
    public class MPosCreateQrOrderInputDataDto : BaseDto
    {
        public string ServiceName { get; set; } = "CREATE_QR";

        public string OrderId { get; set; }

        public string Muid { get; set; }

        public string QrType { get; set; } = "VAQR";

        public string Amount { get; set; }

        public string? Description { get; set; }
    }
}
