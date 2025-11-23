namespace Core.Domain.Types.MPos.Response
{
    public class MPosCreateQrOrderResponseDataDto : BaseDto
    {
            public string ServiceName { get; set; }

            public string OrderId { get; set; }

            public string Muid { get; set; }

            public string MerchantId { get; set; }

            public string Udid { get; set; }

            public string Amount { get; set; }

            public string QrType { get; set; }

            public string QrId { get; set; }

            public string QrCode { get; set; }

            public long? ExpireTime { get; set; }

            public string? Description { get; set; }
    }
}
