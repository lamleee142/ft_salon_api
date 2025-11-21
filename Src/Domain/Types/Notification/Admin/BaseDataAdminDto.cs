namespace Core.Domain.Types.Notification.Admin
{
    public class BaseDataAdminDto : BaseDto
    {
        [DisplayName("Id định danh")]
        [JsonProperty("id")]
        public Guid Id { get; set; }

        [DisplayName("Thời gian khởi tạo")]
        [JsonProperty("createAt")]
        public DateTime? CreateAt { get; set; }

        [DisplayName("Thời gian chỉnh sửa cuối")]
        [JsonProperty("updateAt")]
        public DateTime? UpdateAt { get; set; }

        [DisplayName("Thời gian xóa")]
        [JsonProperty("deleteAt")]
        public DateTime? DeleteAt { get; set; }
    }
}
