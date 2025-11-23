namespace Core.Domain.Types.ZNS
{
    public class ZNSSendOtpDataDto : BaseDto
    {
        [Required]
        [JsonProperty("phone")]
        public string Phone { get; set; }

        [Required]
        [JsonProperty("otp")]
        public string Otp { get; set; }
    }
}
