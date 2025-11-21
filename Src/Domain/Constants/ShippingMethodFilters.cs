namespace Core.Domain.Constants
{
    public enum ShippingMethodFilters
    {
        [Description("Đơn đặt hàng")]
        Order = 1,

        [Description("Đơn đổi trả")]
        Exchange = 2,

        [Description("Đơn bảo hành")]
        Warranty = 3,
    }
}
