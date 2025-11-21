using Core.Domain.Types.Notification.Admin.App;
using Core.Domain.Types.Notification.Admin.DeviceToken;
using Core.Domain.Types.Notification.Admin.NotificationMessage;
using Core.Domain.Types.Notification.Apps.DeviceToken;
using Core.Domain.Types.Notification.Apps.NotificationMessage;

namespace Core.Application.RequestClients.Notification
{
    public interface INotificationRequestClient : IService
    {
        Task<NotificationMessageSendResultAdminDto> SendNotificationMessage(NotificationMessageSendInputAdminDto input);

        Task<NotificationSignalMessageSendResultAdminDto> SendSignalNotificationMessage(NotificationSignalMessageSendInputAdminDto input);

        Task<IPaging<DeviceTokenDataAdminDto>> GetPageDeviceToken(DeviceTokenFilterAdminDto filter);

        Task<DeviceTokenDetailAdminDto> GetDetailDeviceToken(Guid id);

        Task<bool> SyncAllApp();

        Task<IPaging<AppDataAdminDto>> GetPageApp(AppFilterAdminDto filter);

        Task<AppDetailDataAdminDto> GetDetailApp(Guid id);

        Task<bool> UpdateApp(Guid id, AppUpdateDataAdminDto input);

        Task<bool> RegisterDeviceToken(DeviceTokenRegisterAppDto input);

        Task<bool> UnregisterDeviceToken(DeviceTokenUnregisterAppDto input);

        Task<bool> MarkAllRead();

        Task<IPaging<NotificationMessageDataAppDto>> GetPageNotificationMessage(NotificationMessageFilterAppDto filter);

        Task<NotificationMessageDetailAppDto> GetDetailNotificationMessage(Guid id);

        Task<long> CountNotificationMessageUnread();
    }
}
