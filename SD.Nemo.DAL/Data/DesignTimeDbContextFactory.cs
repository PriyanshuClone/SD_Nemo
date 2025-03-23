using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SD.Nemo.DAL.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<SD_NemoDbContext>
    {
        public SD_NemoDbContext CreateDbContext(string[] args)
        {
            var schema = args.Length > 0 ? args[0] : "dbo"; // Default schema if none is provided

            IConfigurationRoot configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).
                AddJsonFile(@Directory.GetCurrentDirectory() + "/../SD.Nemo.WebAPI/appsettings.json").Build();

            var builder = new DbContextOptionsBuilder<SD_NemoDbContext>();

            var connectionString = configuration.GetConnectionString("SD_Nemo_DB_Connection");

            builder.UseSqlServer(connectionString);

            return new SD_NemoDbContext(builder.Options, null, null);
        }
    }
}
