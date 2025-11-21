namespace Core.Domain.Constants
{
    public enum ReturnOrderRequestWorkflowStates
    {
        [Description("Tạm")]
        [CodeValue("RETURN_ORDER_REQUEST_DRAFT")]
        RETURN_ORDER_REQUEST_DRAFT = 1,

        [Description("Đã duyệt")]
        [CodeValue("RETURN_ORDER_REQUEST_APPROVED")]
        RETURN_ORDER_REQUEST_APPROVED = 2,

        [Description("Đang diễn ra")]
        [CodeValue("RETURN_ORDER_REQUEST_PROCESSING")]
        RETURN_ORDER_REQUEST_PROCESSING = 3,

        [Description("Hoàn thành")]
        [CodeValue("RETURN_ORDER_REQUEST_COMPLETED")]
        RETURN_ORDER_REQUEST_COMPLETED = 4,

        [Description("Đang chờ thanh toán")]
        [CodeValue("RETURN_ORDER_REQUEST_WAITING_PAYMENT")]
        RETURN_ORDER_REQUEST_WAITING_PAYMENT = 5,

        [Description("Đã hủy")]
        [CodeValue("RETURN_ORDER_REQUEST_CANCELLED")]
        RETURN_ORDER_REQUEST_CANCELLED = -1,
    }
}
