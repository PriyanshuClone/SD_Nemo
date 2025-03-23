using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;

namespace SD.Nemo.DAL.Data
{
    public class TenantDbContextFactory : ITenantDbContextFactory
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _connectionString;
        public readonly ITenantProvider _tenantProvider;
        public TenantDbContextFactory(IHttpContextAccessor httpContextAccessor, IConfiguration configuration, ITenantProvider tenantProvider)
        {
            _httpContextAccessor = httpContextAccessor;
            _connectionString = configuration.GetConnectionString("SD_Nemo_DB_Connection");
            _tenantProvider = tenantProvider;   
        }

        public SD_NemoDbContext CreateDbContext()
        {
            var builder = new DbContextOptionsBuilder<SD_NemoDbContext>();
            builder.UseSqlServer(_connectionString);

          //  var schema = _httpContextAccessor.HttpContext?.Items["TenantSchema"] as string ?? "dbo";
           // var userEmail = _httpContextAccessor.HttpContext?.Items["UserEmail"] as string ?? "anonymous@user.com";

            //var schema = _httpContextAccessor.HttpContext?.Items["TenantSchema"] as string ;
            var userEmail = _httpContextAccessor.HttpContext?.Items["UserEmail"] as string ;

            var context = new SD_NemoDbContext(builder.Options, _tenantProvider, userEmail);

            builder.ReplaceService<IModelCacheKeyFactory, CustomModelCacheKeyFactory>(); // Ensure Model Caching Works

            return context;
        }
    }
}
