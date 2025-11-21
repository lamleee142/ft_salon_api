namespace Core.Domain.Constants
{
    public enum ReturnOrderWorkflowStates
    {
        [Description("Phiếu tạm")]
        [CodeValue("RETURN_ORDER_DRAFT")]
        RETURN_ORDER_DRAFT = 1,

        [Description("Chờ nhận hàng")]
        [CodeValue("RETURN_ORDER_WAITING_FOR_GOODS")]
        RETURN_ORDER_WAITING_FOR_GOODS = 2,

        [Description("Đã trả")]
        [CodeValue("RETURN_ORDER_COMPLETED")]
        RETURN_ORDER_COMPLETED = 3,

        [Description("Đang xử lý bởi kho")]
        [CodeValue("RETURN_ORDER_PROCESSING_BY_WAREHOUSE")]
        RETURN_ORDER_PROCESSING_BY_WAREHOUSE = 4,

        [Description("Đang xử lý bởi Sale Manager")]
        [CodeValue("RETURN_ORDER_PROCESSING_BY_SALE_MANAGER")]
        RETURN_ORDER_PROCESSING_BY_SALE_MANAGER = 5,

        [Description("Đã hủy")]
        [CodeValue("RETURN_ORDER_CANCELLED")]
        RETURN_ORDER_CANCELLED = -1,
    }
}
