namespace Core.Domain.Types.Notification.Apps.NotificationMessage
{
    public class NotificationMessageFilterAppDto
    {
        [DisplayName("số trang")]
        public int Page { get; set; } = 1;

        [DisplayName("kích thước trang")]
        public int Size { get; set; } = 10;

        [DisplayName("lấy các tin chưa đọc")]
        public bool? Unread { get; set; }
    }
}
