using Autofac;
using Autofac.Extensions.DependencyInjection;
using AutoMapper;
using Hangfire.Dashboard.Management.v2;
using Hangfire.PostgreSql;
using TripleSix.Core.DataContext;
using TripleSix.Core.Mappers;

namespace Core.WebApi
{
    public static class Startup
    {
        private static readonly Assembly DomainAssembly = typeof(Domain.AutofacModule).Assembly;
        private static readonly Assembly WebApiAssembly = typeof(AutofacModule).Assembly;

        public static async Task<WebApplication> BuildApp(string[] args)
        {
            var configuration = LoadConfiguration(args);
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            // builder & services
            var builder = WebApplication.CreateBuilder(args);
            builder.Configuration.AddConfiguration(configuration);
            builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 1099511627776);
            builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
            builder.Host.ConfigureContainer<ContainerBuilder>(builder => builder.ConfigureContainer(configuration));
            builder.Services.ConfigureServices(configuration);

            // build app
            var app = builder.Build();
            app.ConfigureApp(configuration);
            await app.OnStartup(configuration);
            return app;
        }

        private static IConfiguration LoadConfiguration(string[] args)
        {
            var envName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

            return new ConfigurationBuilder()
               .AddJsonFile(Path.Combine("Appsettings", "appsettings.json"), true)
               .AddJsonFile(Path.Combine("Appsettings", $"appsettings.{envName}.json"), true)
               .AddEnvironmentVariables()
               .AddCommandLine(args)
               .Build();
        }

        private static void ConfigureContainer(this ContainerBuilder builder, IConfiguration configuration)
        {
            builder.RegisterModule(new Domain.AutofacModule(configuration));
            builder.RegisterModule(new Application.AutofacModule(configuration));
            builder.RegisterModule(new Infrastructure.AutofacModule(configuration));
            builder.RegisterModule(new AutofacModule(configuration));
        }

        private static void ConfigureServices(this IServiceCollection services, IConfiguration configuration)
        {
            BaseValidator.SetupGlobal();
            BaseValidator.ValidateDtoValidator(DomainAssembly);
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            services.AddHttpClient();
            services.AddHttpContextAccessor();
            services.AddSwagger(configuration);
            services.AddMvcServices(WebApiAssembly);
            services.AddAuthentication().AddJwtAccessToken(configuration);
            services.AddHangfireWorker(configuration, (options, setting) =>
            {
                options.UsePostgreSqlStorage(c => c.UseNpgsqlConnection(setting.ConnectionString));
                options.UseManagementPages(WebApiAssembly);
            });
        }

        private static void ConfigureApp(this WebApplication app, IConfiguration configuration)
        {
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.Use404JsonError();
            app.UseReDocUI(configuration);
            app.UseMvcService(configuration);
            app.UseHangfireDashboard(configuration);
            app.UseMiddleware<ExceptionMiddleware>();
        }

        private static async Task OnStartup(this WebApplication app, IConfiguration configuration)
        {
            using var scope = app.Services.CreateScope();
            var serviceProvider = scope.ServiceProvider;

            // validate mapper profile
            var mapperConfiguration = serviceProvider.GetService<MapperConfiguration>();
            mapperConfiguration?.ValidateConfiguration();

            // apply migrations
            var migrationAppsetting = new MigrationAppsetting(configuration);
            if (migrationAppsetting.ApplyOnStartup)
            {
                var db = serviceProvider.GetRequiredService<IDbMigrationContext>();
                await db.MigrateAsync();
            }

            // start hangfire
            await serviceProvider.StartHangfire();
        }
    }
}
