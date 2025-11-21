namespace Core.Domain.Types.Notification.Apps.DeviceToken
{
    public class DeviceTokenUnregisterAppDto : BaseDto
    {
        [Required]
        //[MustTrim]
        [DisplayName("FCM Token")]
        public string Token { get; set; }
    }
}
