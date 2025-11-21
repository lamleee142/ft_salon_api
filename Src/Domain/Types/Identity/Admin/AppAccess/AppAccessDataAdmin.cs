namespace Core.Domain.Types.Identity.Admin.AppAccess
{
    public class AppAccessDataAdmin : BaseDataAdmin
    {
        [JsonProperty("roleId")]
        public Guid? RoleId { get; set; }

        [JsonProperty("roleCode")]
        public string? RoleCode { get; set; }

        [JsonProperty("scope")]
        public string Scope { get; set; }
    }
}
