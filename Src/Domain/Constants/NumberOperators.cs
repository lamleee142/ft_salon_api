namespace Core.Domain.Constants
{
    public enum NumberOperators
    {
        [Description("Nhỏ hơn")]
        LessThan = 1,

        [Description("Nhỏ hơn hoặc bằng")]
        LessThanOrEqual = 2,

        [Description("Lớn hơn")]
        GreaterThan = 3,

        [Description("Lớn hơn hoặc bằng")]
        GreaterThanOrEqual = 4,

        [Description("Bằng")]
        Equal = 5,

        [Description("Không bằng")]
        NotEqual = 6,

        [Description("Trống")]
        IsNull = 7,

        [Description("Không trống")]
        IsNotNull = 8,

        [Description("Trong khoảng")]
        InRange = 9,

        [Description("Ngoài khoảng")]
        NotInRange = 10,
    }
}
