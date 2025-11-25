using Core.Application.Dto.Admins;
using Core.Application.Dto.Apps;
using Core.Application.Helpers;

namespace Core.Application.Services
{
    public interface ICustomerService : IStrongService<Customer>
    {
        Task<IPaging<TResult>> GetPage<TResult>(CustomerFilterAdminDto filter)
            where TResult : class;

        Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class;

        Task<Customer> Create(CustomerCreateDataAdminDto input);

        Task<Customer> Update(Guid id, CustomerUpdateDataAdminDto input);

        Task<Customer> Delete(Guid id);

        Task UpdateLoyaltyTier(Guid customerId);

        //APP - Auth
        Task SendOtp(CustomerSendOtpDataAppDto input);

        Task<CustomerLoginResponseDataAppDto> Register(CustomerRegisterDataAppDto input);

        Task<CustomerLoginResponseDataAppDto> VerifyOtpAndRegister(CustomerVerifyOtpDataAppDto input, CustomerRegisterDataAppDto registerData);

        Task<CustomerLoginResponseDataAppDto> Login(CustomerLoginDataAppDto input);

        Task SendOtpForResetPassword(CustomerSendOtpDataAppDto input);

        Task ResetPassword(CustomerResetPasswordDataAppDto input);
    }

    public partial class CustomerService : StrongService<Customer>, ICustomerService
    {
        private const SettingCodes SettingCode = SettingCodes.CUSTOMER_CODE;

        private const string ShortenName = "KH";

        public CustomerService(IDbDataContext db)
            : base(db)
        {
        }

        public IIdentityContext IdentityContext { get; set; }

        public IApplicationDbContext Db { get; set; }

        public ISettingService SettingService { get; set; }

        public ILoyaltyTierService LoyaltyTierService { get; set; }

        public IAccountService AccountService { get; set; }

        public async Task<IPaging<TResult>> GetPage<TResult>(CustomerFilterAdminDto filter)
            where TResult : class
        {
            if (filter.Sort == null)
            {
                filter.Sort = new BaseSortingAdminDto
                {
                    Direction = SortingDirections.Descending,
                    ColumnName = nameof(Customer.CreateAt),
                };
            }

            return await GetPageByQueryModel<TResult>(filter, filter.Page, filter.Size);
        }

        public async Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class
        {
            return await GetFirstById<TResult>(id);
        }

        public async Task<Customer> Create(CustomerCreateDataAdminDto input)
        {
            if (input.Code.IsNotNullOrEmpty())
            {
                input.Code = input.Code!.ToUpper();
            }

            var customer = await CreateWithMapper<Customer>(input, async e =>
            {
                e.Code = await SettingService.GenerateCode(SettingCode, ShortenName, input.Code);
                e.TotalSpent = 0;
            });

            if (input.Username.IsNotNullOrEmpty() && input.Password.IsNotNullOrEmpty())
            {
                var account = new AccountCreateDataAdminDto
                {
                    Username = input.Username,
                    Password = input.Password,
                    Role = "Customer",
                    CustomerId = customer.Id,
                    State = AccountStates.Active,
                };

                await AccountService.Create(account);
            }

            await UpdateLoyaltyTier(customer.Id);
            return customer;
        }

        public async Task<Customer> Update(Guid id, CustomerUpdateDataAdminDto input)
        {
            var customer = await GetFirstById(id);
            if (customer == null)
                throw new InputDataException($"Khách hàng với Id {id} không tồn tại");

            await UpdateWithMapper(customer, input);
            return customer;
        }

        public async Task<Customer> Delete(Guid id)
        {
            return await SoftDelete<Customer>(id);
        }

        public async Task UpdateLoyaltyTier(Guid customerId)
        {
            var customer = await GetFirstById(customerId);
            if (customer == null)
                return;

            var loyaltyTiers = await Db.LoyaltyTier
                .WhereNotDeleted()
                .OrderByDescending(x => x.MinSpendAmount)
                .ToListAsync();

            LoyaltyTier? newTier = null;
            foreach (var tier in loyaltyTiers)
            {
                if (customer.TotalSpent >= tier.MinSpendAmount)
                {
                    if (tier.MaxSpendAmount == null || customer.TotalSpent <= tier.MaxSpendAmount.Value)
                    {
                        newTier = tier;
                        break;
                    }
                }
            }

            if (newTier != null && customer.CurrentLoyaltyTierId != newTier.Id)
            {
                customer.CurrentLoyaltyTierId = newTier.Id;
                await Db.SaveChangesAsync();
            }
        }

        public async Task SendOtp(CustomerSendOtpDataAppDto input)
        {
            var customer = await Db.Customer
                .Where(x => x.Phone == input.Phone)
                .FirstOrDefaultAsync();

            var otpCode = new Random().Next(100000, 999999).ToString();
            var otpExpiry = DateTime.UtcNow.AddMinutes(5);

            if (customer == null)
            {
                customer = new Customer
                {
                    Phone = input.Phone,
                    Name = string.Empty,
                    TotalSpent = 0,
                    OtpCode = otpCode,
                    OtpExpiry = otpExpiry,
                };

                await Db.Customer.AddAsync(customer);
            }
            else
            {
                customer.OtpCode = otpCode;
                customer.OtpExpiry = otpExpiry;
                Db.Customer.Update(customer);
            }

            await Db.SaveChangesAsync();

            // TODO: Send OTP via SMS service
            // For now, just log it (in production, integrate with SMS service)
        }

        public async Task<CustomerLoginResponseDataAppDto> Register(CustomerRegisterDataAppDto input)
        {
            var existingCustomer = await Db.Customer
                .Where(x => x.Phone == input.Phone && x.Code != null)
                .FirstOrDefaultAsync();

            if (existingCustomer != null)
            {
                var existingAccount = await AccountService.GetByUsername(input.Phone);
                if (existingAccount != null)
                {
                    throw new InputDataException("Số điện thoại đã được đăng ký");
                }
            }

            await SendOtp(new CustomerSendOtpDataAppDto { Phone = input.Phone });
            throw new InputDataException("Vui lòng xác thực OTP để hoàn tất đăng ký. Sử dụng endpoint VerifyOtpAndRegister.");
        }

        public async Task<CustomerLoginResponseDataAppDto> VerifyOtpAndRegister(CustomerVerifyOtpDataAppDto input, CustomerRegisterDataAppDto registerData)
        {
            var customer = await Db.Customer
                .Where(x => x.Phone == input.Phone)
                .FirstOrDefaultAsync();

            if (customer == null)
            {
                throw new InputDataException("Vui lòng gửi OTP trước");
            }

            if (customer.OtpCode == null || customer.OtpExpiry == null)
            {
                throw new InputDataException("OTP đã hết hạn, vui lòng gửi lại OTP");
            }

            if (DateTime.UtcNow > customer.OtpExpiry.Value)
            {
                throw new InputDataException("OTP đã hết hạn, vui lòng gửi lại OTP");
            }

            if (customer.OtpCode != input.OtpCode)
            {
                throw new InputDataException("Mã OTP không đúng");
            }

            customer.Name = registerData.Name;
            customer.Email = registerData.Email;
            customer.Gender = registerData.Gender;
            customer.OtpCode = null;
            customer.OtpExpiry = null;

            if (customer.Code == null)
            {
                customer.Code = await SettingService.GenerateCode(SettingCodes.CUSTOMER_CODE, "KH", null);
            }

            Db.Customer.Update(customer);
            await Db.SaveChangesAsync();

            var existingAccount = await AccountService.GetByUsername(input.Phone);
            if (existingAccount == null)
            {
                var account = new AccountCreateDataAdminDto
                {
                    Username = input.Phone,
                    Password = registerData.Password,
                    Role = "Customer",
                    CustomerId = customer.Id,
                    State = AccountStates.Active,
                };

                await AccountService.Create(account);
                existingAccount = await AccountService.GetByUsername(input.Phone);
            }

            var accessToken = JwtTokenHelper.GenerateTokenForApp(
                Configuration,
                existingAccount!.Id,
                input.Phone,
                customer.Name,
                customer.Id);

            return new CustomerLoginResponseDataAppDto
            {
                AccessToken = accessToken,
                Name = customer.Name,
                Phone = customer.Phone!,
                CustomerId = customer.Id,
            };
        }

        public async Task<CustomerLoginResponseDataAppDto> Login(CustomerLoginDataAppDto input)
        {
            var account = await Db.Account
                .Include(x => x.Customer)
                .Where(x => x.Username == input.Phone && x.State == AccountStates.Active)
                .FirstOrDefaultAsync();

            if (account == null || account.CustomerId == null)
            {
                throw new UnauthorizedException("Số điện thoại hoặc mật khẩu không đúng");
            }

            if (account.Password != input.Password)
            {
                throw new UnauthorizedException("Số điện thoại hoặc mật khẩu không đúng");
            }

            var customer = account.Customer;
            if (customer == null)
            {
                throw new UnauthorizedException("Không tìm thấy thông tin khách hàng");
            }

            var accessToken = JwtTokenHelper.GenerateTokenForApp(
                Configuration,
                account.Id,
                input.Phone,
                customer.Name,
                customer.Id);

            return new CustomerLoginResponseDataAppDto
            {
                AccessToken = accessToken,
                Name = customer.Name,
                Phone = customer.Phone!,
                CustomerId = customer.Id,
            };
        }

        public async Task SendOtpForResetPassword(CustomerSendOtpDataAppDto input)
        {
            var customer = await Db.Customer
                .Where(x => x.Phone == input.Phone)
                .FirstOrDefaultAsync();

            if (customer == null)
            {
                throw new InputDataException("Số điện thoại chưa được đăng ký");
            }

            var account = await AccountService.GetByUsername(input.Phone);
            if (account == null)
            {
                throw new InputDataException("Số điện thoại chưa được đăng ký");
            }

            var otpCode = new Random().Next(100000, 999999).ToString();
            var otpExpiry = DateTime.UtcNow.AddMinutes(5);

            customer.OtpCode = otpCode;
            customer.OtpExpiry = otpExpiry;

            Db.Customer.Update(customer);
            await Db.SaveChangesAsync();

            // TODO: Send OTP via SMS service
        }

        public async Task ResetPassword(CustomerResetPasswordDataAppDto input)
        {
            var customer = await Db.Customer
                .Where(x => x.Phone == input.Phone)
                .FirstOrDefaultAsync();

            if (customer == null)
            {
                throw new InputDataException("Số điện thoại chưa được đăng ký");
            }

            if (customer.OtpCode == null || customer.OtpExpiry == null)
            {
                throw new InputDataException("OTP đã hết hạn, vui lòng gửi lại OTP");
            }

            if (DateTime.UtcNow > customer.OtpExpiry.Value)
            {
                throw new InputDataException("OTP đã hết hạn, vui lòng gửi lại OTP");
            }

            if (customer.OtpCode != input.OtpCode)
            {
                throw new InputDataException("Mã OTP không đúng");
            }

            var account = await AccountService.GetByUsername(input.Phone);
            if (account == null)
            {
                throw new InputDataException("Không tìm thấy tài khoản");
            }

            account.Password = input.NewPassword;
            customer.OtpCode = null;
            customer.OtpExpiry = null;

            Db.Account.Update(account);
            Db.Customer.Update(customer);
            await Db.SaveChangesAsync();
        }
    }
}