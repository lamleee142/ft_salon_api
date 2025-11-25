namespace Core.Domain.DataContext
{
    public interface IApplicationDbContext : IDbDataContext
    {
        DbSet<Setting> Setting { get; set; }

        DbSet<Branch> Branch { get; set; }

        DbSet<ServiceCatalog> ServiceCatalog { get; set; }

        DbSet<Staff> Staff { get; set; }

        DbSet<Shift> Shift { get; set; }

        DbSet<Booking> Booking { get; set; }

        DbSet<BookingServiceItem> BookingServiceItem { get; set; }

        DbSet<Payment> Payment { get; set; }

        DbSet<Customer> Customer { get; set; }

        DbSet<LoyaltyTier> LoyaltyTier { get; set; }

        DbSet<PrepaidTransaction> PrepaidTransaction { get; set; }

        DbSet<Account> Account { get; set; }

        DbSet<StaffBranch> StaffBranch { get; set; }
    }
}
