namespace SD.Nemo.DAL.Data
{
    public interface ITenantDbContextFactory
    {
        SD_NemoDbContext CreateDbContext();
    }
}
