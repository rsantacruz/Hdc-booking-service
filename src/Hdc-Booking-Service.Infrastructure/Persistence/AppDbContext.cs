using Hdc_Booking_Service.Application.Interfaces.Tenancy;
using Hdc_Booking_Service.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hdc_Booking_Service.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        private readonly ITenantContext _tenantContext;

        public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext) : base(options)
        {
            _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<TenantUser> TenantUsers => Set<TenantUser>();
        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
                .HasQueryFilter(c => c.TenantId == _tenantContext.TenantId);

            modelBuilder.Entity<TenantUser>()
                .HasQueryFilter(tu => tu.TenantId == _tenantContext.TenantId);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
