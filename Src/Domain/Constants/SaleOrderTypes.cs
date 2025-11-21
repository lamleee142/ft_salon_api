namespace Core.Domain.Constants
{
    public enum SaleOrderTypes
    {
        [Description("Đơn tổng (đơn chứa cả đơn thường và đơn dây khi thanh toán)")]
        [CodeValue("All")]
        All = 0,

        [Description("Đơn thường")]
        [CodeValue("Normal")]
        Normal = 1,

        [Description("Đơn dây")]
        [CodeValue("Bulk")]
        Bulk = 2,
    }
}
