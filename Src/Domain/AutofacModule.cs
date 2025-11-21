using System.Reflection;
using Autofac;
using Core.Domain.Identity;

namespace Core.Domain
{
    public class AutofacModule : BaseModule
    {
        public AutofacModule(IConfiguration configuration)
            : base(configuration)
        {
        }

        protected override void Load(ContainerBuilder builder)
        {
            base.Load(builder);
            var assembly = Assembly.GetExecutingAssembly();

            builder.RegisterIdentityContext<IdentityContext>();
            builder.RegisterAllAppsetting(assembly);
            builder.RegisterHangfireCore();
        }
    }
}
