namespace Core.Domain.Constants
{
    public enum CustomerProfileTypes
    {
        [Description("Chờ duyệt")]
        [CodeValue("DRAFT")]
        DRAFT = 1,

        [Description("Đã duyệt")]
        [CodeValue("APPROVED")]
        APPROVED = 2,

        [Description("Từ chối")]
        [CodeValue("REJECTED")]
        REJECTED = 3
    }
}
