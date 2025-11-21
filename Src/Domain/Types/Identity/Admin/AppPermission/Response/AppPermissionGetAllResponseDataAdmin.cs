namespace Core.Domain.Types.Identity.Admin.AppPermission.Response
{
    public class AppPermissionGetAllResponseDataAdmin : BaseDto
    {
        //[JsonProperty("meta")]
        //public MetaResponseData Meta { get; set; }

        [JsonProperty("data")]
        public List<AppPermissionDataAdmin> Data { get; set; }
    }
}
