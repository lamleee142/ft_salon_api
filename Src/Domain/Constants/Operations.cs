namespace Core.Domain.Constants
{
    public enum Operations
    {
        [Description("Bằng")]
        [CodeValue("=")]
        EqualTo = 1,

        [Description("Khác")]
        [CodeValue("!=")]
        NotEqualTo = 2,

        [Description("Lớn hơn")]
        [CodeValue(">")]
        GreaterThan = 3,

        [Description("Lớn hơn hoặc bằng")]
        [CodeValue(">=")]
        GreaterThanOrEqualTo = 4,

        [Description("Nhỏ hơn")]
        [CodeValue("<")]
        LessThan = 5,

        [Description("Nhỏ hơn hoặc bằng")]
        [CodeValue("<=")]
        LessThanOrEqualTo = 6,
    }
}
