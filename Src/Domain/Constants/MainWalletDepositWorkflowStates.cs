namespace Core.Domain.Constants
{
    public enum MainWalletDepositWorkflowStates
    {
        [Description("Khởi tạo")]
        [CodeValue("DEPOSIT_DRAFT")]
        DEPOSIT_DRAFT = 1,

        [Description("Đang xử lý")]
        [CodeValue("DEPOSIT_PROCESSING")]
        DEPOSIT_PROCESSING = 2,

        [Description("Hoàn thành")]
        [CodeValue("DEPOSIT_COMPLETED")]
        DEPOSIT_COMPLETED = 3,

        [Description("Từ chối")]
        [CodeValue("DEPOSIT_REJECT")]
        DEPOSIT_REJECT = 4,

        [Description("Đã hủy")]
        [CodeValue("DEPOSIT_CANCELLED")]
        DEPOSIT_CANCELLED = -1,
    }
}
