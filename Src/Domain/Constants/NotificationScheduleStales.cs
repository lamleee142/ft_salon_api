namespace Core.Domain.Constants
{
    public enum NotificationScheduleStales
    {
        [Description("Chưa gửi")]
        Pending = 1,
        [Description("Đã gửi")]
        Sent = 2,
        [Description("Đã hủy")]
        Canceled = 3,
    }
}
