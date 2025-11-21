namespace Core.Domain.Types.Notification.Admin.NotificationMessage
{
    public class NotificationSignalMessageSendResultAdminDto : BaseDto
    {
        [JsonProperty("total")]
        [DisplayName("Tổng số notification")]
        public int Total { get; set; }

        [JsonProperty("successCount")]
        [DisplayName("Số lượng đã gửi thành công")]
        public int SuccessCount { get; set; }

        [JsonProperty("failCount")]
        [DisplayName("Số lượng gửi thất bại")]
        public int FailCount { get; set; }
    }
}
