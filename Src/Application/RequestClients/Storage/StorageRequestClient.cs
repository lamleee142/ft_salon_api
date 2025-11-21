using Core.Domain.Types.Identity.Admin.Account;
using Core.Domain.Types.Storage;

namespace Core.Application.RequestClients
{
    public partial class StorageRequestClient : IStorageRequestClient
    {
        public IIdentityContext IdentityContext { get; set; }

        public IIdentityRequestClient IdentityRequestClient { get; set; }

        public async Task<FileUploadResponse> UploadFile(IFormFile file)
        {
            var accessToken = IdentityContext.GetAccessToken(HttpContextAccessor!.HttpContext!);
            if (accessToken.IsNullOrEmpty())
                throw new AccessException();

            var client = PrepareClient(accessToken);
            using var stream = file.OpenReadStream();
            var response = await client.PostAsync(
                $"{Host}/App/File/Upload",
                new MultipartFormDataContent
                {
                    { new StreamContent(stream), "file", file.FileName },
                });

            return await ParseDataResult<FileUploadResponse>(response);
        }

        public async Task<FileUploadResponse> UploadFileWithOutToken(IFormFile file)
        {
            var loginInput = new AccountLoginDataAdmin()
            {
                UserName = ServiceAppsetting.Upload.InternalAccount.UserName,
                Password = ServiceAppsetting.Upload.InternalAccount.Password
            };

            var tokenResponse = await IdentityRequestClient.LoginAccount(loginInput);

            var accessToken = tokenResponse.AccessToken;
            if (accessToken.IsNullOrEmpty())
                throw new AccessException();

            var client = PrepareClient(accessToken);
            using var stream = file.OpenReadStream();
            var response = await client.PostAsync(
                $"{Host}/App/File/Upload",
                new MultipartFormDataContent
                {
            { new StreamContent(stream), "file", file.FileName },
                });

            var result = await ParseDataResult<FileUploadResponse>(response);
            result.MineType = file.ContentType;

            return result;
        }
    }
}
