    namespace Core.Domain.Types.Identity.Admin.App
{
    public class AppDataAdmin : BaseDataAdmin
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}
