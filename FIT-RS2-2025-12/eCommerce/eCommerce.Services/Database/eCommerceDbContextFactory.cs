using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace eCommerce.Services.Database
{
    public class eCommerceDbContextFactory : IDesignTimeDbContextFactory<eCommerceDbContext>
    {
        public eCommerceDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<eCommerceDbContext>();

            // Same connection string you have in appsettings.json
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=eCommerceDb4;Trusted_Connection=True;TrustServerCertificate=True;ConnectRetryCount=0"
            );

            return new eCommerceDbContext(optionsBuilder.Options);
        }
    }
}
