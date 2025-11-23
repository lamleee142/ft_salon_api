namespace Core.Domain.Types.ZNS
{
    public class ZNSCheckStatusDataDto
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("tracking_id")]
        public string TrackingId { get; set; }

        [JsonProperty("error_code")]
        public string ErrorCode { get; set; }

        [JsonProperty("error_sms")]
        public string ErrorSms { get; set; }

        [JsonProperty("template_data")]
        public TemplateData TemplateData { get; set; }

        [JsonProperty("template_id")]
        public string TemplateId { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("user_id")]
        public string UserId { get; set; }

        [JsonProperty("delivery_time")]
        public string DeliveryTime { get; set; }

        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updatedAt")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("message_id")]
        public string MessageId { get; set; }

        [JsonProperty("note")]
        public string Note { get; set; }

        [JsonProperty("feedback")]
        public string Feedback { get; set; }

        [JsonProperty("rate")]
        public string Rate { get; set; }

        [JsonProperty("schedule_id")]
        public string ScheduleId { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }

    public class TemplateDataInner
    {
        [JsonProperty("otp")]
        public string Otp { get; set; }
    }

    public class TemplateData
    {
        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("template_id")]
        public string TemplateId { get; set; }

        [JsonProperty("tracking_id")]
        public string TrackingId { get; set; }

        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("template_data")]
        public TemplateDataInner InnerTemplateData { get; set; }
    }
}
