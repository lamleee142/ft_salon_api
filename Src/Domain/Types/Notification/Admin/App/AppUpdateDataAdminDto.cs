namespace Core.Domain.Types.Notification.Admin.App
{
    public class AppUpdateDataAdminDto : BaseDto
    {
        [Required]
        public string FirebasePrivateKey { get; set; }
    }
}
