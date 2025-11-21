namespace Core.Domain.Constants
{
    public enum VerifiedState
    {
        [Description("Đang chờ xác nhận")]
        [CodeValue("DRAFT")]
        DRAFT = 1,

        [Description("Đã xác nhận")]
        [CodeValue("APPROVED")]
        APPROVED = 2,

        [Description("Đã Từ chối")]
        [CodeValue("REJECTED")]
        REJECTED = 3
    }
}
