using System.Text.Json.Serialization;

namespace Core.Domain.Types.Storage
{
    public class FileUploadResponse : BaseDto
    {
        [JsonPropertyName("mineType")]
        public string MineType { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }
    }
}
