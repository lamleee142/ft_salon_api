namespace Core.Domain.Constants
{
    public enum MainWalletAdjustmentWorkflowState
    {
        [Description("Khởi tạo")]
        [CodeValue("WARRANTY_DRAFT")]
        MAINWALLETADJUSTMENT_DRAFT = 1,

        [Description("Đang xử lý")]
        [CodeValue("MAINWALLETADJUSTMENT_PROCESSING")]
        MAINWALLETADJUSTMENT_PROCESSING = 2,

        [Description("Hoàn thành")]
        [CodeValue("MAINWALLETADJUSTMENT_COMPLETED")]
        MAINWALLETADJUSTMENT_COMPLETED = 3,

        [Description("Đã hủy")]
        [CodeValue("MAINWALLETADJUSTMENT_CANCELLED")]
        MAINWALLETADJUSTMENT_CANCELLED = -1,
    }
}
