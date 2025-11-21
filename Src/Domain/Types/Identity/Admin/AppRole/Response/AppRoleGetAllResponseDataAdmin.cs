namespace Core.Domain.Types.Identity.Admin.AppRole.Response
{
    public class AppRoleGetAllResponseDataAdmin : BaseDto
    {
        //[JsonProperty("meta")]
        //public MetaResponseData Meta { get; set; }

        [JsonProperty("data")]
        public List<AppRoleDataAdmin> Data { get; set; }
    }
}
