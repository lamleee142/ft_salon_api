namespace Core.Domain.Types.ViettelSInvoice
{
    public class GetProvidesStatusResponseDto : BaseDto
    {
        public string ErrorCode { get; set; }

        public string Description { get; set; }

        public int Status { get; set; }

        [DisplayName("Tổng số hóa đơn đã phát hành")]
        public long NumOfpublishInv { get; set; }

        [DisplayName("Tổng số hóa đơn có thể lập với mẫu hóa đơn + dải truyển vào")]
        public long TotalInv { get; set; }
    }
}
