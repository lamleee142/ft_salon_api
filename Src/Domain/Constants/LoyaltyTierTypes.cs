namespace Core.Domain.Constants
{
    public enum LoyaltyTierTypes
    {
        [Description("Đồng")]
        [CodeValue("Bronze")]
        Bronze = 1,

        [Description("Bạc")]
        [CodeValue("Silver")]
        Silver = 2,

        [Description("Vàng")]
        [CodeValue("Gold")]
        Gold = 3,

        [Description("Bạch kim")]
        [CodeValue("Platinum")]
        Platinum = 4,

        [Description("Kim cương")]
        [CodeValue("Diamond")]
        Diamond = 5,
    }
}