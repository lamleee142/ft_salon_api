namespace Core.Domain.Constants
{
   public enum CheckinStates
    {
        [Description("Chờ bổ sung")]
        Draft = 0,

        [Description("Chờ duyệt")]
        Pending = 1,

        [Description("Quá hạn bổ sung")]
        Expired = -1,

        [Description("Hoàn tất")]
        Complete = 2,

        [Description("Từ chối")]
        Reject = -2,
    }
}
