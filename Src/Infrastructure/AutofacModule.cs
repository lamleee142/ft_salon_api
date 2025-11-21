using Autofac;
using Core.Infrastructure.DataContext;
using TripleSix.Core.AutofacModules;

namespace Core.Infrastructure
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

            builder.RegisterDbContext<ApplicationDbContext>()
                .WithParameter("configuration", Configuration);
            builder.RegisterAllAutoInjection(assembly);
        }
    }
}
