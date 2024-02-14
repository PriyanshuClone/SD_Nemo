using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Repositories;

namespace SD.Nemo.DAL.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<SD_NemoDbContext>
    {
        private readonly IHttpContextAccessor _context;
        public SD_NemoDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile(@Directory.GetCurrentDirectory() + "/../SD.Nemo.WebAPI/appsettings.json").Build();
            var builder = new DbContextOptionsBuilder<SD_NemoDbContext>();

            var connectionString = configuration.GetConnectionString("SD_Nemo_DB_Connection");

            builder.UseSqlServer(connectionString);

            IUserResolverService? userService = new UserResolverService(_context);


            return new SD_NemoDbContext(builder.Options, userService);
        }
    }
}
