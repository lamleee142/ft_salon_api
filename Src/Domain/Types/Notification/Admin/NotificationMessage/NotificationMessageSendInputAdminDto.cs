namespace Core.Domain.Types.Notification.Admin.NotificationMessage
{
    public class NotificationMessageSendInputAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Danh sách Id người nhận tin")]
        public List<Guid> AccountIds { get; set; }

        [MaxLength(200)]
        [DisplayName("Tiêu đề")]
        public string? Title { get; set; }

        [MaxLength(200)]
        [DisplayName("Mã nhóm tin")]
        public string? CategoryCode { get; set; }

        [Required]
        [MaxLength(1000)]
        [DisplayName("Nội dung")]
        public string Body { get; set; }

        [DisplayName("Link ảnh")]
        public string? ImageUrl { get; set; }

        [DisplayName("Dữ liệu")]
        public Dictionary<string, string>? Data { get; set; }
    }
}
