using Core.Domain.Types.Identity.Reponse.Meta;

namespace Core.Domain.Types.Identity.Reponse.Id
{
    public class IdResponseData : BaseDto
    {
        [JsonProperty("meta")]
        public MetaResponseData Meta { get; set; }

        [JsonProperty("data")]
        public Guid Data { get; set; }
    }
}
