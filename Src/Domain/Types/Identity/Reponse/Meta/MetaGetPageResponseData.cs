namespace Core.Domain.Types.Identity.Reponse.Meta
{
    public class MetaGetPageResponseData : MetaResponseData
    {
        [JsonProperty("total")]
        public long Total { get; set; }

        [JsonProperty("page")]
        public long Page { get; set; }

        [JsonProperty("size")]
        public int Size { get; set; }

        [JsonProperty("pageCount")]
        public long PageCount { get; set; }

        [JsonProperty("canNext")]
        public bool CanNext { get; set; }

        [JsonProperty("canPrev")]
        public bool CanPrev { get; set; }
    }
}
