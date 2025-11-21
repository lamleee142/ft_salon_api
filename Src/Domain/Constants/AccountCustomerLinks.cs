namespace Core.Domain.Constants
{
    public enum AccountCustomerLinks
    {
        [Description("Tất cả")]
        [CodeValue("All")]
        All = 0,

        [Description("Có liên kết")]
        [CodeValue("LinkOnly")]
        LinkOnly = 1,

        [Description("Chưa liên kết")]
        [CodeValue("UnlinkOnly")]
        UnlinkOnly = -1,
    }
}
