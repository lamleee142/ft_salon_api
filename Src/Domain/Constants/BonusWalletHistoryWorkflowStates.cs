

namespace Core.Domain.Constants
{
    public enum BonusWalletHistoryWorkflowStates
    {
        [Description("Khởi tạo")]
        [CodeValue("BONUSWALLETHISTORY_DRAFT")]
        BONUSWALLETHISTORY_DRAFT = 1,

        [Description("Đang xử lý")]
        [CodeValue("BONUSWALLETHISTORY_PROCESSING")]
        BONUSWALLETHISTORY_PROCESSING = 2,

        [Description("Hoàn thành")]
        [CodeValue("BONUSWALLETHISTORY_COMPLETED")]
        BONUSWALLETHISTORY_COMPLETED = 3,

        [Description("Đã hủy")]
        [CodeValue("BONUSWALLETHISTORY_CANCELLED")]
        BONUSWALLETHISTORY_CANCELLED = -1,
    }
}
