namespace Core.Domain.Constants
{
    public enum CouponStates
    {
        [Description("Chưa sử dụng")]
        [CodeValue("NOT_PUBLISH")]
        NOT_PUBLISH = 1,

        [Description("Đã phát hành")]
        [CodeValue("PUBLISHED")]
        PUBLISHED = 2,

        [Description("Đã sử dụng")]
        [CodeValue("USED")]
        USED = 3,

        [Description("Đã hủy")]
        [CodeValue("CANCEL")]
        CANCEL = 4,
    }
}
