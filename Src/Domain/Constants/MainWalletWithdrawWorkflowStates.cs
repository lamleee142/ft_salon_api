namespace Core.Domain.Constants
{
    public enum MainWalletWithdrawWorkflowStates
    {
        [Description("Chờ duyệt")]
        [CodeValue("WITHDRAW_DRAFT")]
        WITHDRAW_DRAFT = 1,

        [Description("Đã duyệt")]
        [CodeValue("WITHDRAW_APPROVED")]
        WITHDRAW_APPROVED = 2,

        [Description("Đã hoàn tất")]
        [CodeValue("WITHDRAW_COMPLETED")]
        WITHDRAW_COMPLETED = 3,

        [Description("Đã từ chối")]
        [CodeValue("WITHDRAW_REJECTED")]
        WITHDRAW_REJECTED = -1,

        [Description("Đã hủy")]
        [CodeValue("WITHDRAW_CANCELLED")]
        WITHDRAW_CANCELLED = -2,
    }
}
