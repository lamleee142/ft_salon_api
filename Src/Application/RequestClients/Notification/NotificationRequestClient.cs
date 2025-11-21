using Core.Domain.Types.Notification.Admin.App;
using Core.Domain.Types.Notification.Admin.DeviceToken;
using Core.Domain.Types.Notification.Admin.NotificationMessage;
using Core.Domain.Types.Notification.Apps.DeviceToken;
using Core.Domain.Types.Notification.Apps.NotificationMessage;

namespace Core.Application.RequestClients.Notification
{
    public partial class NotificationRequestClient : BaseService, INotificationRequestClient
    {
        public async Task<NotificationMessageSendResultAdminDto> SendNotificationMessage(NotificationMessageSendInputAdminDto input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                appCode = AppCode,
                accountIds = input.AccountIds,
                title = input.Title,
                body = input.Body,
                categoryCode = input.CategoryCode,
                imageUrl = input.ImageUrl,
                data = input.Data,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/NotificationMessage/Send", body);

            return await ParseDataResult<NotificationMessageSendResultAdminDto>(response);
        }

        public async Task<NotificationSignalMessageSendResultAdminDto> SendSignalNotificationMessage(NotificationSignalMessageSendInputAdminDto input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                appCode = AppCode,
                fcmTokens = input.FcmTokens,
                title = input.Title,
                body = input.Body,
                categoryCode = input.CategoryCode,
                imageUrl = input.ImageUrl,
                data = input.Data,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/NotificationMessage/SendSignal", body);

            return await ParseDataResult<NotificationSignalMessageSendResultAdminDto>(response);
        }

        public async Task<IPaging<DeviceTokenDataAdminDto>> GetPageDeviceToken(DeviceTokenFilterAdminDto filter)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/DeviceToken?platform={filter.Platform.GetHashCode().ToString()}&accountId={filter.AccountId.ToString()}&appId={filter.AppId.ToString()}&status={filter.Status.GetHashCode().ToString()}&page={filter.Page}&size={filter.Size}");

            return await ParsePagingResult<DeviceTokenDataAdminDto>(response, filter.Page, filter.Size);
        }

        public async Task<DeviceTokenDetailAdminDto> GetDetailDeviceToken(Guid id)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/DeviceToken/{id}");

            return await ParseDataResult<DeviceTokenDetailAdminDto>(response);
        }

        public async Task<bool> SyncAllApp()
        {
            var client = PrepareClient();
            var response = await client.PutAsync($"{Host}/Admin/App/SyncAll", null);

            return await ParseDataResult<bool>(response);
        }

        public async Task<IPaging<AppDataAdminDto>> GetPageApp(AppFilterAdminDto filter)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/App?code={filter.Code}&status={filter.Status.GetHashCode().ToString()}&page={filter.Page}&size={filter.Size}");

            return await ParsePagingResult<AppDataAdminDto>(response, filter.Page, filter.Size);
        }

        public async Task<AppDetailDataAdminDto> GetDetailApp(Guid id)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/App/{id}");

            return await ParseDataResult<AppDetailDataAdminDto>(response);
        }

        public async Task<bool> UpdateApp(Guid id, AppUpdateDataAdminDto input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                firebasePrivateKey = input.FirebasePrivateKey,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/App/App/{id}", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> RegisterDeviceToken(DeviceTokenRegisterAppDto input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                platform = input.Platform,
                token = input.Token,
                name = input.Name,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/App/DeviceToken/Register", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> UnregisterDeviceToken(DeviceTokenUnregisterAppDto input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                token = input.Token,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PutAsync($"{Host}/App/DeviceToken/Unregister", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> MarkAllRead()
        {
            var client = PrepareClient();
            var response = await client.PutAsync($"{Host}/App/NotificationMessage/MarkAllRead", null);

            return await ParseDataResult<bool>(response);
        }

        public async Task<IPaging<NotificationMessageDataAppDto>> GetPageNotificationMessage(NotificationMessageFilterAppDto filter)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/NotificationMessage?unread={filter.Unread}&page={filter.Page}&size={filter.Size}");

            return await ParsePagingResult<NotificationMessageDataAppDto>(response, filter.Page, filter.Size);
        }

        public async Task<NotificationMessageDetailAppDto> GetDetailNotificationMessage(Guid id)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/NotificationMessage/{id}");

            return await ParseDataResult<NotificationMessageDetailAppDto>(response);
        }

        public async Task<long> CountNotificationMessageUnread()
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/NotificationMessage/Count/Unread");

            return await ParseDataResult<long>(response);
        }
    }
}
