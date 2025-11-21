namespace Core.Domain.Constants
{
    public enum PaymentOrderWorkflowStates
    {
        [Description("Phiếu tạm")]
        [CodeValue("PAYMENT_ORDER_DRAFT")]
        PAYMENT_ORDER_DRAFT = 1,

        [Description("Đang xử lý")]
        [CodeValue("PAYMENT_ORDER_PROCESSING")]
        PAYMENT_ORDER_PROCESSING = 2,

        [Description("Hoàn thành")]
        [CodeValue("PAYMENT_ORDER_COMPLETED")]
        PAYMENT_ORDER_COMPLETED = 3,

        [Description("Đã hủy")]
        [CodeValue("PAYMENT_ORDER_CANCELLED")]
        PAYMENT_ORDER_CANCELLED = -1,
    }
}
