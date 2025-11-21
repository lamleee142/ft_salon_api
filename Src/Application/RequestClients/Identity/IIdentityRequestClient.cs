using Core.Domain.Types.Identity.Admin.Account;
using Core.Domain.Types.Identity.Admin.Account.Response;
using Core.Domain.Types.Identity.Admin.AccountSite;
using Core.Domain.Types.Identity.Admin.App;
using Core.Domain.Types.Identity.Admin.AppAccess;
using Core.Domain.Types.Identity.Admin.AppPermission;
using Core.Domain.Types.Identity.Admin.AppRole;
using Core.Domain.Types.Identity.Admin.Site;

namespace Core.Application.RequestClients.Identity
{
    public interface IIdentityRequestClient : IService
    {
        Task<AccountDetailDataAdmin> GetAccount(Guid id);

        Task<AccountLoginResponseDataAdmin> LoginAccount(AccountLoginDataAdmin input);

        Task<Guid> CreateAccount(AccountCreateDataAdmin input);

        Task<bool> UpdateAccount(Guid id, AccountUpdateDataAdmin input);

        Task<bool> DeleteAccount(Guid id);

        Task<bool> RestoreAccount(Guid id);

        Task<bool> SetPassword(Guid id, AccountPasswordDataAdmin input);

        Task<Guid> CreateAppAccess(AppAccessCreateDataAdmin input);

        Task<IPaging<AppAccessDataAdmin>> GetAppAccess(AppAccessFilterAdmin filter);

        Task<AppAccessDataAdmin> GetFirstAppAccess(AppAccessFilterAdmin filter);

        Task<AppAccessDataAdmin> GetAppAccessByAccountId(Guid accountId);

        Task<bool> UpdateAppAccess(Guid id, AppAccessUpdateDataAdmin input);

        Task<bool> DeleteAppAccess(Guid id);

        Task<bool> RestoreAppAccess(Guid id);

        Task<IPaging<AppDataAdmin>> GetApp(AppFilterAdmin filter);

        Task<AppDataAdmin> GetFirstApp(AppFilterAdmin filter);

        Task<Guid> CreateAppRole(AppRoleCreateDataAdmin input);

        Task<List<AppRoleDataAdmin>> GetAllAppRole(AppRoleFilterAdmin filter);

        Task<IPaging<AppRoleDataAdmin>> GetPageAppRole(AppRoleFilterAdmin filter);

        Task<AppRoleDataAdmin> GetDetailAppRole(Guid id);

        Task<bool> UpdateAppRole(Guid id, AppRoleUpdateDataAdmin input);

        Task<bool> DeleteAppRole(Guid id);

        Task<bool> RestoreAppRole(Guid id);

        Task<bool> SetPermissionAppRole(Guid id, AppRoleSetPermissionDataAdmin input);

        Task<Guid> CreateAppPermission(AppPermissionCreateDataAdmin input);

        Task<List<AppPermissionDataAdmin>> GetAllAppPermission(AppPermissionFilterAdmin filter);

        Task<IPaging<AppPermissionDataAdmin>> GetPageAppPermission(AppPermissionFilterAdmin filter);

        Task<AppPermissionDataAdmin> GetDetailAppPermission(Guid id);

        Task<bool> UpdateAppPermission(Guid id, AppPermissionUpdateDataAdmin input);

        Task<bool> DeleteAppPermission(Guid id);

        Task<bool> RestoreAppPermission(Guid id);

        Task SetupAppPermission(AppPermissionSetupItem[] input);

        Task SetupAppRole(AppRoleSetupItem[] input);

        Task ForceLogout(Guid accountId);

        Task<Guid> CreateAccountSite(AccountSiteCreateDataAdmin input);

        Task<IPaging<AccountSiteDataAdmin>> GetAccountSite(AccountSiteFilterAdmin filter);

        Task<AccountSiteDataAdmin> GetFirstAccountSite(AccountSiteFilterAdmin filter);

        Task<AccountSiteDataAdmin?> GetFirstOrDefaultAccountSite(AccountSiteFilterAdmin filter);

        Task<AccountSiteDataAdmin> GetAppAccessByAccountSiteAppCode(Guid accountId, Guid siteId);

        Task<bool> UpdateAccountSite(Guid id, AccountSiteUpdateDataAdmin input);

        Task<bool> DeleteAccountSite(Guid id);

        Task<bool> RestoreAccountSite(Guid id);

        Task<bool> SyncAllSite(SiteSyncAllDataAdmin input);

        Task<AccountSiteDataAdmin?> GetPermissionBySite(Guid accountId, Guid siteId);

        Task<List<AccountSiteDataAdmin>> GetAllPermissionBySite(Guid accountId);

        Task<bool> SetupAccountSite(Guid accountId, AccountSiteSetupDataAdmin input);

        Task<List<SiteDataAdmin>> GetAllSiteByScope(Guid accountId, List<string> scopes, List<string>? roleCodes);

        Task<List<AccountDetailDataAdmin>> GetAllAccountByScope(Guid siteId, List<string> scopes, List<string>? roleCodes);

        Task<bool> SetAccountField(Guid accountId, string field);

        Task<bool> CheckUsername(string username);

        Task<bool> CheckCurrentPassword(Guid accountId, string password);
    }
}
