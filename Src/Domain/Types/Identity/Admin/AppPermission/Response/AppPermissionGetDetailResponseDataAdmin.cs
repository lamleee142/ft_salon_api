using Core.Domain.Types.Identity.Reponse.Meta;

namespace Core.Domain.Types.Identity.Admin.AppPermission.Response
{
    public class AppPermissionGetDetailResponseDataAdmin : BaseDto
    {
        [JsonProperty("meta")]
        public MetaResponseData Meta { get; set; }

        [JsonProperty("data")]
        public AppPermissionDataAdmin Data { get; set; }
    }
}
