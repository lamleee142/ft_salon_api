namespace Core.Domain.Types.Identity.Reponse.Meta
{
    public class MetaResponseData : BaseDto
    {
        [JsonProperty("traceId")]
        public string TraceId { get; set; }

        [JsonProperty("success")]
        public bool Success { get; set; }
    }
}
