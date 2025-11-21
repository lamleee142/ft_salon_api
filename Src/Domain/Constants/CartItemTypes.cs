namespace Core.Domain.Constants
{
    public enum CartItemTypes
    {
        [Description("Hàng đặt")]
        [CodeValue("Order")]
        Order = 1,

        [Description("Hàng tặng")]
        [CodeValue("Gift")]
        Gift = 2,
    }
}
