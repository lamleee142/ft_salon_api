namespace Core.Domain.Constants
{
    public enum NotificationTriggerTypes
    {
        [Description("Gửi thủ công")]
        [CodeValue("Manual")]
        Manual = 1,

        [Description("Khi tạo đơn hàng mới")]
        [CodeValue("Order")]
        Order = 2,

        [Description("Khi đơn hàng thay đổi trạng thái")]
        [CodeValue("OrderStatusChanged")]
        OrderStatusChanged = 3,

        [Description("Bảo hàng")]
        [CodeValue("Warranty")]
        Warranty = 4,

        [Description("Theo lịch biểu (Schedule)")]
        [CodeValue("Schedule")]
        Schedule = 5,
    }
}
