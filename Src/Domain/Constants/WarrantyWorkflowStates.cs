namespace Core.Domain.Constants
{
    public enum WarrantyWorkflowStates
    {
        [Description("Tạm")]
        [CodeValue("WARRANTY_DRAFT")]
        WARRANTY_DRAFT = 1,

        [Description("Đã duyệt")]
        [CodeValue("WARRANTY_APPROVED")]
        WARRANTY_APPROVED = 2,

        [Description("Đang diễn ra")]
        [CodeValue("WARRANTY_PROCESSING")]
        WARRANTY_PROCESSING = 3,

        [Description("Hoàn thành")]
        [CodeValue("WARRANTY_COMPLETED")]
        WARRANTY_COMPLETED = 4,

        [Description("Đã hủy")]
        [CodeValue("WARRANTY_CANCELLED")]
        WARRANTY_CANCELLED = -1,
    }
}
