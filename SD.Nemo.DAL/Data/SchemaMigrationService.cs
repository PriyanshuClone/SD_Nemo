using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SD.Nemo.DAL.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Data
{
    public class SchemaMigrationService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly string _connectionString;

        public SchemaMigrationService(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _connectionString = configuration.GetConnectionString("SD_Nemo_DB_Connection")!;
        }

        public async Task ApplyMigrationsToAllTenantsAsync()
        {
            // Step 1: Manually build a default context for 'dbo' to fetch schemas
            var optionsBuilder = new DbContextOptionsBuilder<SD_NemoDbContext>();
            optionsBuilder.UseSqlServer(_connectionString);
            var defaultTenantProvider = new TenantProvider();
            defaultTenantProvider.SetCurrentTenant("dbo"); // default schema
            var defaultUserProvider = new UserProvider();
            var defaultContext = new SD_NemoDbContext(optionsBuilder.Options, defaultTenantProvider, defaultUserProvider);

            var schemas = await defaultContext.Employees
                .Where(e => !string.IsNullOrEmpty(e.TenantSchema))
                .Select(e => e.TenantSchema)
                .Distinct()
                .ToListAsync();

            await defaultContext.DisposeAsync();

            // Step 2: Apply migrations for each schema
            foreach (var schema in schemas)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var tenantProvider = scope.ServiceProvider.GetRequiredService<ITenantProvider>();
                    var userProvider = scope.ServiceProvider.GetRequiredService<IUserProvider>();

                    tenantProvider.SetCurrentTenant(schema);
                    userProvider.SetCurrentUser("migration@system.com");

                    var db = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();
                    Console.WriteLine($"➡️ Applying migrations for schema: {schema}");
                    await db.Database.MigrateAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Migration failed for schema '{schema}': {ex.Message}");
                }
            }
        }

        public async Task ApplyMigrationToSingleSchemaAsync(string schema)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var tenantProvider = scope.ServiceProvider.GetRequiredService<ITenantProvider>();
                var userProvider = scope.ServiceProvider.GetRequiredService<IUserProvider>();

                tenantProvider.SetCurrentTenant(schema);
                userProvider.SetCurrentUser("migration@system.com");

                var db = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();
                Console.WriteLine($"➡️ Applying migration for schema: {schema}");
                await db.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Migration failed for schema '{schema}': {ex.Message}");
            }
        }

    }
}
