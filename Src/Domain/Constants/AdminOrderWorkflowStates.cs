namespace Core.Domain.Constants
{
    public enum AdminOrderWorkflowStates
    {
        [Description("Đang chờ thanh toán")]
        [CodeValue("ADMIN_ORDER_WAITING_PAYMENT")]
        ADMIN_ORDER_WAITING_PAYMENT = -2,

        [Description("Đã hủy")]
        [CodeValue("ADMIN_ORDER_CANCELLED")]
        ADMIN_ORDER_CANCELLED = -1,

        [Description("Đơn tạm")]
        [CodeValue("ADMIN_ORDER_DRAFT")]
        ADMIN_ORDER_DRAFT = 1,

        [Description("Kho Sup đang xử lý")]
        [CodeValue("ADMIN_ORDER_WAREHOUSE_SUP_PROCESSING")]
        ADMIN_ORDER_WAREHOUSE_SUP_PROCESSING = 2,

        [Description("SA đang xử lý")]
        [CodeValue("ADMIN_ORDER_SA_PROCESSING")]
        ADMIN_ORDER_SA_PROCESSING = 3,

        [Description("Đã xác nhận")]
        [CodeValue("ADMIN_ORDER_CONFIRMED")]
        ADMIN_ORDER_CONFIRMED = 4,

        [Description("Sẵn sàng đưa cho Shipper")]
        [CodeValue("ADMIN_ORDER_READY_FOR_SHIPPER")]
        ADMIN_ORDER_READY_FOR_SHIPPER = 5,

        [Description("Đang giao hàng")]
        [CodeValue("ADMIN_ORDER_IN_TRANSIT")]
        ADMIN_ORDER_IN_TRANSIT = 6,

        [Description("Sẵn sàng đến lấy")]
        [CodeValue("ADMIN_ORDER_READY_FOR_PICKUP")]
        ADMIN_ORDER_READY_FOR_PICKUP = 9,

        [Description("Đã giao cho khách")]
        [CodeValue("ADMIN_ORDER_DELIVERED_TO_CUSTOMER")]
        ADMIN_ORDER_DELIVERED_TO_CUSTOMER = 10,

        [Description("Giao thành công")]
        [CodeValue("ADMIN_ORDER_DELIVERED_SUCCESSFULLY")]
        ADMIN_ORDER_DELIVERED_SUCCESSFULLY = 7,

        [Description("Hoàn thành")]
        [CodeValue("ADMIN_ORDER_COMPLETED")]
        ADMIN_ORDER_COMPLETED = 8,
    }
}
