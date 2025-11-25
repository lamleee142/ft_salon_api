using Core.Application.Dto.Admins;
using Core.Application.Helpers;

namespace Core.Application.Services
{
    public interface IAccountService : IStrongService<Account>
    {
        Task<AccountLoginResponseDataAdminDto> Login(AccountLoginDataAdminDto input);

        Task<Account> Create(AccountCreateDataAdminDto input);

        Task<Account?> GetByUsername(string username);
    }

    public partial class AccountService : StrongService<Account>, IAccountService
    {
        public AccountService(IDbDataContext db)
            : base(db)
        {
        }

        public IIdentityContext IdentityContext { get; set; }

        public IApplicationDbContext Db { get; set; }

        public IConfiguration Configuration { get; set; }

        public async Task<AccountLoginResponseDataAdminDto> Login(AccountLoginDataAdminDto input)
        {
            var account = await Db.Account
                .Include(x => x.Staff)
                .Include(x => x.Customer)
                .Where(x => x.Username == input.Username && x.State == AccountStates.Active)
                .FirstOrDefaultAsync();

            if (account == null)
                throw new UnauthorizedException("Tên đăng nhập hoặc mật khẩu không đúng");

            if (account.Password != input.Password)
                throw new UnauthorizedException("Tên đăng nhập hoặc mật khẩu không đúng");

            var name = account.Staff?.Name ?? account.Customer?.Name ?? account.Username;
            var accessToken = JwtTokenHelper.GenerateToken(
                Configuration,
                account.Id,
                account.Username,
                name,
                account.Role,
                account.StaffId,
                account.CustomerId);

            return new AccountLoginResponseDataAdminDto
            {
                AccessToken = accessToken,
                Username = account.Username,
                Role = account.Role,
                Name = name,
                StaffId = account.StaffId,
                CustomerId = account.CustomerId,
            };
        }

        public async Task<Account> Create(AccountCreateDataAdminDto input)
        {
            var existingAccount = await GetByUsername(input.Username);
            if (existingAccount != null)
                throw new InputDataException($"Tên đăng nhập {input.Username} đã tồn tại");

            if (input.StaffId.HasValue)
            {
                var staff = await Db.Staff.FirstOrDefaultAsync(x => x.Id == input.StaffId.Value);
                if (staff == null)
                    throw new InputDataException($"Nhân viên với Id {input.StaffId.Value} không tồn tại");
            }

            if (input.CustomerId.HasValue)
            {
                var customer = await Db.Customer.FirstOrDefaultAsync(x => x.Id == input.CustomerId.Value);
                if (customer == null)
                    throw new InputDataException($"Khách hàng với Id {input.CustomerId.Value} không tồn tại");
            }

            var account = await CreateWithMapper<Account>(input);
            return account;
        }

        public async Task<Account?> GetByUsername(string username)
        {
            return await Db.Account
                .Where(x => x.Username == username)
                .FirstOrDefaultAsync();
        }
    }
}