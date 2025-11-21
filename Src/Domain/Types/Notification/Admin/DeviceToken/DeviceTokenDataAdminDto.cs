namespace Core.Domain.Types.Notification.Admin.DeviceToken
{
    public class DeviceTokenDataAdminDto : BaseDataAdminDto
    {
        [JsonProperty("name")]
        [DisplayName("Tên gọi")]
        public string Name { get; set; }

        [JsonProperty("platform")]
        [DisplayName("Loại thiết bị")]
        public DevicePlatforms Platform { get; set; }

        [JsonProperty("accountId")]
        [DisplayName("Id tài khoản")]
        public Guid AccountId { get; set; }

        [JsonProperty("accountName")]
        [DisplayName("Tên Tài khoản")]
        public string AccountName { get; set; }
    }
}
