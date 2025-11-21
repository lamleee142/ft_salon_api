namespace Core.Domain.Constants
{
   public enum CustomerOrderRequestStatusType
    {
        [Description("Đang xử lý")]
        [CodeValue("Processing")]
        Processing = 1,

        [Description("Đang giao")]
        [CodeValue("Shipping")]
        Shipping = 2,

        [Description("Đã giao")]
        [CodeValue("Delivered")]
        Delivered = 3,

        [Description("Hoàn thành")]
        [CodeValue("Completed")]
        Completed = 4,

        [Description("Đổi/Trả")]
        [CodeValue("ExchangeOrReturn")]
        ExchangeOrReturn = 5,

        [Description("Bảo hành")]
        [CodeValue("Warranty")]
        Warranty = 6,
    }
}
