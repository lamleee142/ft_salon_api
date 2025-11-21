using Core.Domain.Types.Identity.Admin.Account;
using Core.Domain.Types.Identity.Admin.Account.Response;
using Core.Domain.Types.Identity.Admin.AccountSite;
using Core.Domain.Types.Identity.Admin.App;
using Core.Domain.Types.Identity.Admin.AppAccess;
using Core.Domain.Types.Identity.Admin.AppPermission;
using Core.Domain.Types.Identity.Admin.AppRole;
using Core.Domain.Types.Identity.Admin.Site;

namespace Core.Application.RequestClients
{
    public partial class IdentityRequestClient : BaseService, IIdentityRequestClient
    {
        public async Task<AccountDetailDataAdmin> GetAccount(Guid id)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/Account/{id}");

            return await ParseDataResult<AccountDetailDataAdmin>(response);
        }

        public async Task<Guid> CreateAccount(AccountCreateDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                id = input.Id,
                name = input.Name,
                avatarLink = input.AvatarLink,
                username = input.Username,
                password = input.Password,
                phoneNumber = input.PhoneNumber,
                email = input.Email,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/Account", body);

            return await ParseDataResult<Guid>(response);
        }

        public async Task<AccountLoginResponseDataAdmin> LoginAccount(AccountLoginDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                UserName = input.UserName,
                PassWord = input.Password
            };

            var body = JsonContent.Create(jsonBody);

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{Host}/Identity/Login/Password")
            {
                Content = body
            };

            request.Headers.Add("appCode", AppCode);
            var response = await client.SendAsync(request);

            return await ParseDataResult<AccountLoginResponseDataAdmin>(response);
        }

        public async Task<bool> UpdateAccount(Guid id, AccountUpdateDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                name = input.Name,
                avatarLink = input.AvatarLink,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PutAsync($"{Host}/Admin/Account/{id}", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> DeleteAccount(Guid id)
        {
            var client = PrepareClient();
            var response = await client.DeleteAsync($"{Host}/Admin/Account/{id}");

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> RestoreAccount(Guid id)
        {
            var client = PrepareClient();
            var response = await client.PutAsync($"{Host}/Admin/Account/{id}", null);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> SetPassword(Guid id, AccountPasswordDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                password = input.Password,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PutAsync($"{Host}/Admin/Account/{id}/Password", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<Guid> CreateAppAccess(AppAccessCreateDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                accountId = input.AccountId.ToString(),
                appCode = input.AppCode,
                scope = input.Scope,
                roleCode = input.RoleCode,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/AppAccess", body);

            return await ParseDataResult<Guid>(response);
        }

        public async Task<IPaging<AppAccessDataAdmin>> GetAppAccess(AppAccessFilterAdmin filter)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/AppAccess?accountId={filter.AccountId.ToString()}&appCode={filter.AppCode.ToString()}&status={filter.Status.GetHashCode().ToString()}&page={filter.Page}&size={filter.Size}");

            return await ParsePagingResult<AppAccessDataAdmin>(response, filter.Page, filter.Size);
        }

        public async Task<AppAccessDataAdmin> GetFirstAppAccess(AppAccessFilterAdmin filter)
        {
            var response = await GetAppAccess(filter);
            if (response.Items == null)
                throw new NotFoundException($"Không tìm thấy quyền truy cập");

            if (response.Items.Count == 0)
                throw new NotFoundException($"Không tìm thấy quyền truy cập");

            return response.Items.First();
        }

        public async Task<AppAccessDataAdmin> GetAppAccessByAccountId(Guid accountId)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/AppAccess/{IdentityAppsetting.IssuerSigningKey.First().Issuer}/{accountId}");

            return await ParseDataResult<AppAccessDataAdmin>(response);
        }

        public async Task<bool> UpdateAppAccess(Guid id, AppAccessUpdateDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                roleCode = input.RoleCode,
                scope = input.Scope,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PutAsync($"{Host}/Admin/AppAccess/{id}", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> DeleteAppAccess(Guid id)
        {
            var client = PrepareClient();
            var response = await client.DeleteAsync($"{Host}/Admin/AppAccess/{id}");

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> RestoreAppAccess(Guid id)
        {
            var client = PrepareClient();
            var response = await client.PutAsync($"{Host}/Admin/AppAccess/{id}/Restore", null);

            return await ParseDataResult<bool>(response);
        }

        public async Task<IPaging<AppDataAdmin>> GetApp(AppFilterAdmin filter)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/App?code={filter.Code}&status={filter.Status.GetHashCode().ToString()}&page={filter.Page}&size={filter.Size}");

            return await ParsePagingResult<AppDataAdmin>(response, filter.Page, filter.Size);
        }

        public async Task<AppDataAdmin> GetFirstApp(AppFilterAdmin filter)
        {
            var response = await GetApp(filter);
            if (response.Items == null)
                throw new NotFoundException($"Không tìm thấy ứng dụng");

            if (response.Items.Count == 0)
                throw new NotFoundException($"Không tìm thấy ứng dụng");

            return response.Items.First();
        }

        public async Task<Guid> CreateAppRole(AppRoleCreateDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                code = input.Code,
                name = input.Name,
                appId = input.AppId,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/AppRole", body);

            return await ParseDataResult<Guid>(response);
        }

        public async Task<List<AppRoleDataAdmin>> GetAllAppRole(AppRoleFilterAdmin filter)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/AppRole/All?status={filter.Status.GetHashCode().ToString()}&page={filter.Page}&size={filter.Size}&code={filter.Code}&name={filter.Name}&appCode={filter.AppCode}");

            return await ParseDataResult<List<AppRoleDataAdmin>>(response);
        }

        public async Task<IPaging<AppRoleDataAdmin>> GetPageAppRole(AppRoleFilterAdmin filter)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/AppRole?status={filter.Status.GetHashCode().ToString()}&page={filter.Page}&size={filter.Size}&code={filter.Code}&name={filter.Name}&appCode={filter.AppCode}");

            return await ParsePagingResult<AppRoleDataAdmin>(response, filter.Page, filter.Size);
        }

        public async Task<AppRoleDataAdmin> GetDetailAppRole(Guid id)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/AppRole/{id}");

            return await ParseDataResult<AppRoleDataAdmin>(response);
        }

        public async Task<bool> UpdateAppRole(Guid id, AppRoleUpdateDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                name = input.Name,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PutAsync($"{Host}/Admin/AppRole/{id}", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> DeleteAppRole(Guid id)
        {
            var client = PrepareClient();
            var response = await client.DeleteAsync($"{Host}/Admin/AppRole/{id}");

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> RestoreAppRole(Guid id)
        {
            var client = PrepareClient();
            var response = await client.PutAsync($"{Host}/Admin/AppRole/{id}/Restore", null);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> SetPermissionAppRole(Guid id, AppRoleSetPermissionDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                permissions = input.Permissions,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PutAsync($"{Host}/Admin/AppRole/{id}/Permission", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<Guid> CreateAppPermission(AppPermissionCreateDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                code = input.Code,
                name = input.Name,
                appId = input.AppId,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/AppPermission", body);

            return await ParseDataResult<Guid>(response);
        }

        public async Task<List<AppPermissionDataAdmin>> GetAllAppPermission(AppPermissionFilterAdmin filter)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/AppPermission/All?status={filter.Status.GetHashCode().ToString()}&page={filter.Page}&size={filter.Size}&code={filter.Code}&name={filter.Name}&appCode={filter.AppCode}");

            return await ParseDataResult<List<AppPermissionDataAdmin>>(response);
        }

        public async Task<IPaging<AppPermissionDataAdmin>> GetPageAppPermission(AppPermissionFilterAdmin filter)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/AppPermission?status={filter.Status.GetHashCode().ToString()}&page={filter.Page}&size={filter.Size}&code={filter.Code}&name={filter.Name}&appCode={filter.AppCode}");

            return await ParsePagingResult<AppPermissionDataAdmin>(response, filter.Page, filter.Size);
        }

        public async Task<AppPermissionDataAdmin> GetDetailAppPermission(Guid id)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/AppPermission/{id}");

            return await ParseDataResult<AppPermissionDataAdmin>(response);
        }

        public async Task<bool> UpdateAppPermission(Guid id, AppPermissionUpdateDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                name = input.Name,
                group = input.Group,
                description = input.Description,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PutAsync($"{Host}/Admin/AppPermission/{id}", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> DeleteAppPermission(Guid id)
        {
            var client = PrepareClient();
            var response = await client.DeleteAsync($"{Host}/Admin/AppPermission/{id}");

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> RestoreAppPermission(Guid id)
        {
            var client = PrepareClient();
            var response = await client.PutAsync($"{Host}/Admin/AppPermission/{id}/Restore", null);

            return await ParseDataResult<bool>(response);
        }

        public async Task SetupAppPermission(AppPermissionSetupItem[] input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                appCode = AppCode,
                permissions = input,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/AppPermission/Setup", body);
            await GetResponseContent(response);
        }

        public async Task SetupAppRole(AppRoleSetupItem[] input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                appCode = AppCode,
                roles = input,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/AppRole/Setup", body);
            await GetResponseContent(response);
        }

        public async Task ForceLogout(Guid accountId)
        {
            var client = PrepareClient();
            var body = JsonContent.Create(new { });
            var response = await client.PutAsync($"{Host}/Admin/Account/{accountId}/ForceLogout", body);
            await GetResponseContent(response);
        }

        public async Task<Guid> CreateAccountSite(AccountSiteCreateDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                appCode = AppCode,
                accountId = input.AccountId,
                siteid = input.SiteId,
                roleCode = input.RoleCode,
                scope = input.Scope,
            };
            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/AccountSite", body);

            return await ParseDataResult<Guid>(response);
        }

        public async Task<IPaging<AccountSiteDataAdmin>> GetAccountSite(AccountSiteFilterAdmin filter)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/AccountSite?accountId={filter.AccountId.ToString()}&appCode={filter.AppCode.ToString()}&siteId={filter.SiteId.ToString()}&status={filter.Status.GetHashCode().ToString()}&page={filter.Page}&size={filter.Size}");

            return await ParsePagingResult<AccountSiteDataAdmin>(response, filter.Page, filter.Size);
        }

        public async Task<AccountSiteDataAdmin> GetFirstAccountSite(AccountSiteFilterAdmin filter)
        {
            var response = await GetAccountSite(filter);
            if (response.Items == null)
                throw new NotFoundException($"Không tìm thấy quyền truy cập - chi nhánh");

            if (response.Items.Count == 0)
                throw new NotFoundException($"Không tìm thấy quyền truy cập - chi nhánh");

            return response.Items.First();
        }

        public async Task<AccountSiteDataAdmin?> GetFirstOrDefaultAccountSite(AccountSiteFilterAdmin filter)
        {
            var response = await GetAccountSite(filter);
            return response.Items.FirstOrDefault();
        }

        public async Task<AccountSiteDataAdmin> GetAppAccessByAccountSiteAppCode(Guid accountId, Guid siteId)
        {
            var accountSite = await GetFirstAccountSite(new AccountSiteFilterAdmin
            {
                AccountId = accountId,
                SiteId = siteId,
                AppCode = AppCode,
            });

            return accountSite;
        }

        public async Task<bool> UpdateAccountSite(Guid id, AccountSiteUpdateDataAdmin input)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                roleCode = input.RoleCode,
                scope = input.Scope,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PutAsync($"{Host}/Admin/AccountSite/{id}", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> DeleteAccountSite(Guid id)
        {
            var client = PrepareClient();
            var response = await client.DeleteAsync($"{Host}/Admin/AccountSite/{id}");

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> RestoreAccountSite(Guid id)
        {
            var client = PrepareClient();
            var response = await client.PutAsync($"{Host}/Admin/AccountSite/{id}/Restore", null);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> SyncAllSite(SiteSyncAllDataAdmin input)
        {
            var client = PrepareClient();
            var body = JsonContent.Create(input);
            var response = await client.PostAsync($"{Host}/Admin/Site/SyncAll", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<AccountSiteDataAdmin?> GetPermissionBySite(Guid accountId, Guid siteId)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/AccountSite/AppCodeAccountSite?appCode={AppCode}&accountId={accountId.ToString()}&siteId={siteId.ToString()}");

            return await ParseDataOrDefaultResult<AccountSiteDataAdmin>(response);
        }

        public async Task<List<AccountSiteDataAdmin>> GetAllPermissionBySite(Guid accountId)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/Admin/AccountSite/AppCodeAccountSite/All?appCode={AppCode}&accountId={accountId.ToString()}");

            return await ParseDataResult<List<AccountSiteDataAdmin>>(response);
        }

        public async Task<bool> SetupAccountSite(Guid accountId, AccountSiteSetupDataAdmin input)
        {
            var client = PrepareClient();
            client.DefaultRequestHeaders.Add("appCode", AppCode);
            var body = JsonContent.Create(input);
            var response = await client.PutAsync($"{Host}/Admin/AccountSite/{accountId}/Setup", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<List<SiteDataAdmin>> GetAllSiteByScope(Guid accountId, List<string> scopes, List<string>? roleCodes)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                accountId = accountId,
                appCode = AppCode,
                scopes = scopes,
                roleCodes = roleCodes,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/AccountSite/SiteByAppAccountScope/All", body);

            return await ParseDataResult<List<SiteDataAdmin>>(response);
        }

        public async Task<List<AccountDetailDataAdmin>> GetAllAccountByScope(Guid siteId, List<string> scopes, List<string>? roleCodes)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                siteId = siteId,
                appCode = AppCode,
                scopes = scopes,
                roleCodes = roleCodes,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/AccountSite/AccountByAppSiteScope/All", body);

            return await ParseDataResult<List<AccountDetailDataAdmin>>(response);
        }

        public async Task<bool> SetAccountField(Guid accountId, string fieldName)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                appCode = AppCode,
                fieldName = fieldName,
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PutAsync($"{Host}/Admin/AccountField/{accountId}/Set", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> CheckUsername(string username)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                username = username
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/Account/CheckUsername", body);

            return await ParseDataResult<bool>(response);
        }

        public async Task<bool> CheckCurrentPassword(Guid accountId, string password)
        {
            var client = PrepareClient();
            var jsonBody = new
            {
                password = password
            };

            var body = JsonContent.Create(jsonBody);
            var response = await client.PostAsync($"{Host}/Admin/Account/{accountId}/CheckCurrentPassword", body);

            return await ParseDataResult<bool>(response);
        }
    }
}
