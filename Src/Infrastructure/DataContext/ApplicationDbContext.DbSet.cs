namespace Core.Infrastructure.DataContext
{
    public partial class ApplicationDbContext : IApplicationDbContext
    {
        public DbSet<Setting> Setting { get; set; }

        public DbSet<Branch> Branch { get; set; }

        public DbSet<ServiceCatalog> ServiceCatalog { get; set; }

        public DbSet<Staff> Staff { get; set; }

        public DbSet<Shift> Shift { get; set; }

        public DbSet<Booking> Booking { get; set; }

        public DbSet<BookingServiceItem> BookingServiceItem { get; set; }

        public DbSet<Payment> Payment { get; set; }

        public DbSet<Customer> Customer { get; set; }

        public DbSet<LoyaltyTier> LoyaltyTier { get; set; }

        public DbSet<PrepaidTransaction> PrepaidTransaction { get; set; }

        public DbSet<Account> Account { get; set; }

        public DbSet<StaffBranch> StaffBranch { get; set; }
    }
}
