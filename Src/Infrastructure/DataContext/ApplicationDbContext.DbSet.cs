namespace Core.Infrastructure.DataContext
{
    public partial class ApplicationDbContext : IApplicationDbContext
    {
        public DbSet<Setting> Setting { get; set; }
    }
}
