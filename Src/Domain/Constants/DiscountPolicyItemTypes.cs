namespace Core.Domain.Constants
{
    public enum DiscountPolicyItemTypes
    {
        [Description("Đồng giá")]
        [CodeValue("SamePrice")]
        SamePrice = 1,

        [Description("Giá nhỏ hơn")]
        [CodeValue("LowerPrice")]
        LowerPrice = 2,

        [Description("Giá nhỏ hơn hoặc bằng")]
        [CodeValue("LowerOrEqualPrice")]
        LowerOrEqualPrice = 3,

        [Description("Giá cao hơn")]
        [CodeValue("HigherPrice")]
        HigherPrice = 4,

        [Description("Đồng giá")]
        [CodeValue("Giá cao hơn hoặc bằng")]
        HigherOrEqualPrice = 5,
    }
}
