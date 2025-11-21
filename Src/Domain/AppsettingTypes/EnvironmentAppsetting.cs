namespace Core.Domain.AppsettingTypes
{
    public class EnvironmentAppsetting : BaseAppsetting
    {
        public EnvironmentAppsetting(IConfiguration configuration)
            : base(configuration, "Environment")
        {
        }

        public string[] Names { get; set; }
    }
}