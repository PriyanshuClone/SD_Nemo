using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;

namespace SD.Nemo.DAL.Data
{
    public class TenantDbContextFactory : ITenantDbContextFactory
    {
        private readonly string _connectionString;
        public readonly ITenantProvider _tenantProvider;
        public readonly IUserProvider _userProvider;
        public TenantDbContextFactory(IHttpContextAccessor httpContextAccessor, IConfiguration configuration, ITenantProvider tenantProvider, IUserProvider userProvider)
        {
            _userProvider = userProvider;
            _tenantProvider = tenantProvider;
            _connectionString = configuration.GetConnectionString("SD_Nemo_DB_Connection");
        }

        public SD_NemoDbContext CreateDbContext()
        {
            var builder = new DbContextOptionsBuilder<SD_NemoDbContext>();
            builder.UseSqlServer(_connectionString);
            var context = new SD_NemoDbContext(builder.Options, _tenantProvider, _userProvider);
            builder.ReplaceService<IModelCacheKeyFactory, CustomModelCacheKeyFactory>(); // Ensure Model Caching Works
            return context;
        }
    }
}
