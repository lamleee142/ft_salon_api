namespace Core.Domain.Constants
{
    public enum ShiftStates
    {
        [Description("Sắp tới")]
        [CodeValue("Upcoming")]
        Upcoming = 1,

        [Description("Đang diễn ra")]
        [CodeValue("InProgress")]
        InProgress = 2,

        [Description("Đã hoàn thành")]
        [CodeValue("Completed")]
        Completed = 3,

        [Description("Đã hủy")]
        [CodeValue("Cancelled")]
        Cancelled = 4,
    }
}