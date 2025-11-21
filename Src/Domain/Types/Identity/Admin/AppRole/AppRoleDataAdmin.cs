namespace Core.Domain.Types.Identity.Admin.AppRole
{
    public class AppRoleDataAdmin : BaseDataAdmin
    {
        [DisplayName("Tên gọi")]
        [JsonProperty("name")]
        public string Name { get; set; }

        [DisplayName("Mã")]
        [JsonProperty("code")]
        public string Code { get; set; }

        [DisplayName("Id app")]
        [JsonProperty("appId")]
        public Guid AppId { get; set; }

        [DisplayName("Danh sách quyền chức năng")]
        [JsonProperty("permissions")]
        public List<string>? Permissions { get; set; }
    }
}
