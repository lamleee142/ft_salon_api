using Core.Domain.Types.Identity.Reponse.Meta;

namespace Core.Domain.Types.Identity.Identity.Token
{
    public class ResponseTokenData : BaseDto
    {
        [JsonProperty("meta")]
        public MetaResponseData Meta { get; set; }

        [JsonProperty("data")]
        public LoginData Data { get; set; }
    }

    public class LoginData : BaseDto
    {
        [JsonProperty("accessToken")]
        public string AccessToken { get; set; }

        [JsonProperty("refreshToken")]
        public string RefreshToken { get; set; }
    }
}
