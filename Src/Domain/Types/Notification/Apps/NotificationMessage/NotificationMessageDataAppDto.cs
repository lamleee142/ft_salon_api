namespace Core.Domain.Types.Notification.Apps.NotificationMessage
{
    public class NotificationMessageDataAppDto : BaseDto
    {
        [DisplayName("Id định danh")]
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [DisplayName("Tiêu đề")]
        [JsonProperty("title")]
        public string? Title { get; set; }

        [DisplayName("Nội dung")]
        [JsonProperty("body")]
        public string Body { get; set; }

        [DisplayName("Link ảnh")]
        [JsonProperty("imageUrl")]
        public string? ImageUrl { get; set; }

        [DisplayName("Thời gian khởi tạo")]
        [JsonProperty("createAt")]
        public DateTime? CreateAt { get; set; }

        [DisplayName("Thời gian đọc")]
        [JsonProperty("readAt")]
        public DateTime? ReadAt { get; set; }

        [DisplayName("Dữ liệu tùy biến")]
        [JsonProperty("data")]
        public Dictionary<string, string>? Data { get; set; }
    }
}
