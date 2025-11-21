namespace Core.Domain.Constants
{
   public enum NotificationObjectTypes
    {
        [Description("Đơn hàng")]
        Order = 1,

        [Description("Ví tiền")]
        Wallet = 2,

        [Description("Hệ thống")]
        System = 3,

        [Description("Công nợ")]
        CustomerDebt = 4,

        [Description("Khuyến mãi")]
        Promotion = 5,

        [Description("Đổi/Trả hàng")]
        ExchangeReturn = 6,

        [Description("Bảo hành")]
        Warranty = 7,
    }
}
