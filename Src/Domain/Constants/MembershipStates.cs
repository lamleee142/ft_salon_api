namespace Core.Domain.Constants
{
    public enum MembershipStates
    {
        [Description("Đã hết hạn")]
        [CodeValue("Pending")]
        Pending = 1,

        [Description("Chưa kí")]
        [CodeValue("Confirmed")]
        Confirmed = 2,

        [Description("Đã ký thành công")]
        [CodeValue("Done")]
        Done = 3,
    }
}