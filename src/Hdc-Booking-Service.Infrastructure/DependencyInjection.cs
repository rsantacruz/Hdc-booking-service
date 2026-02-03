using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Hdc_Booking_Service.Infrastructure.Persistence;

namespace Hdc_Booking_Service.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            var provider = configuration["Database:Provider"];

            if (provider == "InMemory")
            {
                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase("HdcBookingService"));
            }
            else if(provider == "SqlServer")
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlServer(connectionString));
            } else
            {
                throw new InvalidOperationException($"Unsupported database provider: {provider}");
            }

            return services;
        }
    }
}
