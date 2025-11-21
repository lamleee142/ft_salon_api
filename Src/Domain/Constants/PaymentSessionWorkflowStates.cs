namespace Core.Domain.Constants
{
    public enum PaymentSessionWorkflowStates
    {
        [Description("Đang xử lý")]
        [CodeValue("PAYMENT_SESSION_PROCESSING")]
        PAYMENT_SESSION_PROCESSING = 1,

        [Description("Hoàn thành")]
        [CodeValue("PAYMENT_SESSION_COMPLETED")]
        PAYMENT_SESSION_COMPLETED = 2,

        [Description("Thất bại")]
        [CodeValue("PAYMENT_SESSION_FAILED")]
        PAYMENT_SESSION_FAILED = 3,

        [Description("Đã hủy")]
        [CodeValue("PAYMENT_SESSION_CANCELLED")]
        PAYMENT_SESSION_CANCELLED = -1,
    }
}
