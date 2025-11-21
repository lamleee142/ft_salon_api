namespace Core.Domain.Constants
{
    public enum CartItemGroupTypes
    {
        [Description("Đơn thường")]
        [CodeValue("Normal")]
        Normal = 1,

        [Description("Đơn dây")]
        [CodeValue("Bulk")]
        Bulk = 2,
    }
}
