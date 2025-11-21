namespace Core.Domain.Constants
{
    public enum ShippingAddressTypes
    {
        [Description("Nhà riêng")]
        [CodeValue("Home")]
        Home = 1,

        [Description("Văn phòng")]
        [CodeValue("Office")]
        Office = 2,

        [Description("Khác")]
        [CodeValue("Others")]
        Others = 3
    }
}
