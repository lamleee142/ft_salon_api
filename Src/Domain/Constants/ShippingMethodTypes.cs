namespace Core.Domain.Constants
{
    public enum ShippingMethodTypes
    {
        [Description("Giao nội thành")]
        [CodeValue("LocalDelivery")]
        LocalDelivery = 1,

        [Description("Giao hỏa tốc")]
        [CodeValue("ExpressDelivery")]
        ExpressDelivery = 2,

        [Description("Chành xe")]
        [CodeValue("InterprovincialTrucking")]
        InterprovincialTrucking = 3,

        [Description("Đơn vị vận chuyển")]
        [CodeValue("ShippingProvider")]
        ShippingProvider = 4,

        [Description("Giao tại cửa hàng")]
        [CodeValue("InStorePickup")]
        InStorePickup = 5,

        [Description("Khác")]
        [CodeValue("Orther")]
        Orther = 6,
    }
}
