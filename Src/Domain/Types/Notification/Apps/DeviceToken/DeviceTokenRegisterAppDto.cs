namespace Core.Domain.Types.Notification.Apps.DeviceToken
{
    public class DeviceTokenRegisterAppDto : BaseDto
    {
        //[MustTrim]
        [DisplayName("Tên thiết bị")]
        public string? Name { get; set; }

        [Required]
        [DisplayName("Loại thiết bị")]
        public DevicePlatforms Platform { get; set; }

        [Required]
        //[MustTrim]
        [DisplayName("FCM Token")]
        public string Token { get; set; }
    }
}
