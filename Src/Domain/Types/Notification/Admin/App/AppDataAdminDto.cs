using Core.Domain.Types.Notification.Admin;

namespace Core.Domain.Types.Notification.Admin
{
    public class AppDataAdminDto : BaseDataAdminDto
    {
        [JsonProperty("code")]
        [DisplayName("Mã app")]
        public string Code { get; set; }
    }
}
