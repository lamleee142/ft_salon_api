using Core.Domain.Types.Identity.Reponse.Meta;

namespace Core.Domain.Types.Identity.Admin.AppRole.Response
{
    public class AppRoleGetDetailResponseDataAdmin : BaseDto
    {
        [JsonProperty("meta")]
        public MetaResponseData Meta { get; set; }

        [JsonProperty("data")]
        public AppRoleDataAdmin Data { get; set; }
    }
}
