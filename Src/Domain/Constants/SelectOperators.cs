namespace Core.Domain.Constants
{
    public enum SelectOperators
    {
        [Description("Là")]
        Is = 1,

        [Description("Không là")]
        IsNot = 2,

        [Description("Trống")]
        IsNull = 3,

        [Description("Không trống")]
        IsNotNull = 4,

        [Description("Chứa")]
        Contains = 5,

        [Description("Không chứa")]
        NotContains = 6,

        [Description("Là tôi")]
        IsMe = 7,

        [Description("Không phải tôi")]
        IsNotMe = 8,
    }
}
