namespace Core.Application.Services
{
    public interface ISettingService : IService<Setting>
    {
        Task<string?> GetValue(SettingCodes code);

        Task<T?> GetValue<T>(SettingCodes code);

        Task UpdateValue(SettingCodes code, string newValue);

        Task<string> GenerateCode(SettingCodes code, string shortenName, string? inputCode);
    }

    public class SettingService : BaseService<Setting>, ISettingService
    {
        public SettingService(IDbDataContext db)
            : base(db)
        {
        }

        public IApplicationDbContext Db { get; set; }

        public async Task<string?> GetValue(SettingCodes code)
        {
            var query = Db.Setting.Where(x => x.Code == code.ToString());
            var data = await GetFirst(query);

            return data.Value;
        }

        public async Task<T?> GetValue<T>(SettingCodes code)
        {
            var value = await GetValue(code);
            if (value == null) return default;

            return (T)Convert.ChangeType(value, typeof(T));
        }

        public async Task UpdateValue(SettingCodes code, string newValue)
        {
            var query = Db.Setting.Where(x => x.Code == code.ToString());
            var data = await GetFirst(query);

            data.Value = newValue;
            await Update(data);
        }

        public async Task<string> GenerateCode(SettingCodes code, string shortenName, string? inputCode)
        {
            var currentCode = await GetValue<ulong>(code);
            if (inputCode.IsNotNullOrEmpty())
            {
                string pattern = $@"^{shortenName}\d+$";
                var match = Regex.IsMatch(inputCode, pattern);
                if (match)
                {
                    var numberInputCode = ulong.Parse(inputCode[shortenName.Length..]);
                    if (numberInputCode > currentCode)
                    {
                        await UpdateValue(code, numberInputCode.ToString());
                    }
                }

                return inputCode.ToUpper();
            }

            var createCode = currentCode + 1;
            await UpdateValue(code, createCode.ToString());
            return $"{shortenName}{createCode.ToString().PadLeft(6, '0')}".ToUpper();
        }
    }
}
