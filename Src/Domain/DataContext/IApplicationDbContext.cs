namespace Core.Domain.DataContext
{
    public interface IApplicationDbContext : IDbDataContext
    {
        DbSet<Setting> Setting { get; set; }
    }
}
