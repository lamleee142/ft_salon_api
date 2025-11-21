namespace Core.Domain.Constants
{
    public enum DiscountTypes
    {
        [Description("Tính bằng số tiền")]
        [CodeValue("Money")]
        Money = 1,

        [Description("Tính bằng phần trăm trên tổng số tiền")]
        [CodeValue("Percent")]
        Percent = 2,
    }
}
