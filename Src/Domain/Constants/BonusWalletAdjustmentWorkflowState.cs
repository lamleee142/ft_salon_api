
namespace Core.Domain.Constants
{
   public enum BonusWalletAdjustmentWorkflowState
    {
        [Description("Khởi tạo")]
        [CodeValue("BONUSWALLETADJUSTMENT_DRAFT")]
        BONUSWALLETADJUSTMENT_DRAFT = 1,

        [Description("Đang xử lý")]
        [CodeValue("BONUSWALLETADJUSTMENT_PROCESSING")]
        BONUSWALLETADJUSTMENT_PROCESSING = 2,

        [Description("Hoàn thành")]
        [CodeValue("BONUSWALLETADJUSTMENT_COMPLETED")]
        BONUSWALLETADJUSTMENT_COMPLETED = 3,

        [Description("Đã hủy")]
        [CodeValue("BONUSWALLETADJUSTMENT_CANCELLED")]
        BONUSWALLETADJUSTMENT_CANCELLED = -1,
    }
}
