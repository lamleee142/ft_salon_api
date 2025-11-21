namespace Core.Domain.Constants
{
    public enum MerchantSiteState
    {
        [Description("Hoạt động")]
        [CodeValue("Active")]
        Active = 1,

        [Description("Ngưng hoạt động")]
        [CodeValue("Inactive")]
        Inactive = 2,
    }
}
