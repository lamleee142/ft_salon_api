namespace Core.Domain.Constants
{
    public enum OrderWorkflowStates
    {
        [Description("Chờ xác nhận")]
        [CodeValue("ORDER_DRAFT")]
        ORDER_DRAFT = 1,

        [Description("Đã xác nhận")]
        [CodeValue("ORDER_CONFIRMED")]
        ORDER_CONFIRMED = 2,

        [Description("Đang giao hàng")]
        [CodeValue("ORDER_IN_TRANSIT")]
        ORDER_IN_TRANSIT = 3,

        [Description("Sẵn sàng đến lấy")]
        [CodeValue("ORDER_READY_FOR_PICKUP")]
        ORDER_READY_FOR_PICKUP = 4,

        [Description("Giao thành công")]
        [CodeValue("ORDER_DELIVERED_SUCCESSFULLY")]
        ORDER_DELIVERED_SUCCESSFULLY = 5,

        [Description("Hoàn thành")]
        [CodeValue("ORDER_COMPLETED")]
        ORDER_COMPLETED = 6,

        [Description("Đã hủy")]
        [CodeValue("ORDER_CANCELLED")]
        ORDER_CANCELLED = -1,

        [Description("Đang chờ thanh toán")]
        [CodeValue("ORDER_WAITING_PAYMENT")]
        ORDER_WAITING_PAYMENT = -2,
    }
}
