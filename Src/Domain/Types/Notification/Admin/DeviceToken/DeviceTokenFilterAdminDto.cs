namespace Core.Domain.Types.Notification.Admin.DeviceToken
{
    public class DeviceTokenFilterAdminDto : BaseFilterAdminDto
    {
        public DevicePlatforms? Platform { get; set; }

        public Guid? AccountId { get; set; }

        public Guid? AppId { get; set; }
    }
}
