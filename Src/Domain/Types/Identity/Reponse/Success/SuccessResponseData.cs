using Core.Domain.Types.Identity.Reponse.Meta;

namespace Core.Domain.Types.Identity.Reponse.Success
{
    public class SuccessResponseData : BaseDto
    {
        [JsonProperty("meta")]
        public MetaResponseData Meta { get; set; }

        [JsonProperty("data")]
        public bool Data { get; set; }
    }
}
