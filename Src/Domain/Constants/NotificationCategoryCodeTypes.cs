namespace Core.Domain.Constants
{
    public enum NotificationCategoryCodeTypes
    {
        [Description("Đơn hàng")]
        [CodeValue("Core_ORDER")]
        Core_ORDER = 1,

        [Description("Ví tiền")]
        [CodeValue("Core_WALLET")]
        Core_WALLET = 2,

        [Description("Hệ thống")]
        [CodeValue("Core_SYSTEM")]
        Core_SYSTEM = 3,

        [Description("Công nợ")]
        [CodeValue("Core_DEBT")]
        Core_DEBT = 4,

        [Description("Khuyến mãi")]
        [CodeValue("Core_PROMOTION")]
        Core_PROMOTION = 5,

        [Description("Đổi/Trả hàng")]
        [CodeValue("Core_EXCHANGE_RETURN")]
        Core_EXCHANGE_RETURN = 6,

        [Description("Bảo hành")]
        [CodeValue("Core_WARRANTY")]
        Core_WARRANTY = 7
    }
}
