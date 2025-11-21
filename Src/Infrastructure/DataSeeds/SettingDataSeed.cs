namespace Core.Infrastructure.Seeds
{
    public class SettingDataSeed : BaseDataSeed<Setting>
    {
        public override void OnDataSeeding(ModelBuilder builder, DatabaseFacade database)
        {
            var settings = new List<Setting>();
            foreach (var settingCode in Enum.GetValues<SettingCodes>())
            {
                string? settingValue = null;
                MemberInfo? memberInfo = typeof(SettingCodes).GetMember(settingCode.ToString()).FirstOrDefault();
                if (memberInfo != null) settingValue = memberInfo.GetCustomAttribute<DefaultValueAttribute>()?.Value as string;

                settings.Add(new Setting
                {
                    Code = settingCode.ToString(),
                    Description = settingCode.GetDescription(),
                    Value = settingValue,
                });
            }

            builder.Entity<Setting>().HasData(settings);
        }
    }
}
