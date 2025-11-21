namespace Core.Domain.Constants
{
    public enum ProductProperties
    {
        [Description("Hàng hóa")]
        [CodeValue("Goods")]
        Goods = 1,

        [Description("Dịch vụ")]
        [CodeValue("Service")]
        Service = 2,

        [Description("Thành phẩm")]
        [CodeValue("Finished")]
        Finished = 3,

        [Description("Khác")]
        [CodeValue("Others")]
        Others = -1,
    }
}
