namespace Core.Domain.Types.Identity.Admin.AppPermission
{
    public class AppPermissionDataAdmin : BaseDataAdmin
    {
        [DisplayName("Tên gọi")]
        [JsonProperty("name")]
        public string Name { get; set; }

        [DisplayName("Mã")]
        [JsonProperty("code")]
        public string Code { get; set; }

        [DisplayName("Nhóm")]
        [JsonProperty("group")]
        public string Group { get; set; }

        [DisplayName("Mô tả")]
        [JsonProperty("description")]
        public string Description { get; set; }

        [DisplayName("Id ứng dụng")]
        [JsonProperty("appId")]
        public Guid AppId { get; set; }
    }
}
