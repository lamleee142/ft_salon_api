namespace Core.Domain.AppsettingTypes
{
    public class CorsAppsetting : BaseAppsetting
    {
        public CorsAppsetting(IConfiguration configuration)
            : base(configuration, "Cors")
        {
        }

        public string[] Origins { get; set; }
    }
}