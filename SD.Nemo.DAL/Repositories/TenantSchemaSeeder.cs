using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using Microsoft.Data.SqlClient;
using System;
using System.ComponentModel.Design;
using System.Threading.Tasks;

namespace SD_Nemo_API.Data
{
    public class TenantSchemaSeeder
    {
        private readonly SD_NemoDbContext _context;

        public TenantSchemaSeeder(SD_NemoDbContext context)
        {
            _context = context;
        }

        public async Task SeedTenantSchemaAsync(string schemaName)
        {

            // --- Currency ---
            var copyCurrencySql = $@"
                INSERT INTO [{schemaName}].[Currencies]
                (CurrencyId, CurrencyName, CurrencySymbol, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                SELECT CurrencyId, CurrencyName, CurrencySymbol, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[Currencies];";
            await _context.Database.ExecuteSqlRawAsync(copyCurrencySql);

            // --- LocationType ---
            var copyLocationTypeSql = $@"
                INSERT INTO [{schemaName}].[LocationTypes]
                (LocationTypeId, LocationTypeName, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                SELECT LocationTypeId, LocationTypeName, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[LocationTypes];";
            await _context.Database.ExecuteSqlRawAsync(copyLocationTypeSql);

            // --- Location ---
            var copyLocationSql = $@"
                INSERT INTO [{schemaName}].[Locations]
                (LocationId, ParentLocationId, LocationName, LocationTypeId, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                SELECT LocationId, ParentLocationId, LocationName, LocationTypeId, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[Locations];";
            await _context.Database.ExecuteSqlRawAsync(copyLocationSql);

            // --- MinimumWagesCategory ---
            var copyMinWagesCatSql = $@"
                INSERT INTO [{schemaName}].[MinimumWagesCategories]
                (MinimumWagesCategoryId, MinimumWagesCategoryName, SerialNumber, Description, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                SELECT MinimumWagesCategoryId, MinimumWagesCategoryName, SerialNumber, Description, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[MinimumWagesCategories];";
            await _context.Database.ExecuteSqlRawAsync(copyMinWagesCatSql);

            // --- MinimumWages ---
            var copyMinWagesSql = $@"
                INSERT INTO [{schemaName}].[MinimumWages]
                (MinimumWagesId, MinWages, EffectiveDate, LocationId, MinimumWagesCategoryId, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                SELECT MinimumWagesId, MinWages, EffectiveDate, LocationId, MinimumWagesCategoryId, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[MinimumWages];";
            await _context.Database.ExecuteSqlRawAsync(copyMinWagesSql);

            // --- PayHeadGroup ---
            var copyPayHeadGroupSql = $@"
                INSERT INTO [{schemaName}].[PayHeadGroups]
                (PayHeadGroupId, SerialNumber, PayHeadGroupName, RoundedOff, EffectiveDate, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                SELECT PayHeadGroupId, SerialNumber, PayHeadGroupName, RoundedOff, EffectiveDate, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[PayHeadGroups];";
            await _context.Database.ExecuteSqlRawAsync(copyPayHeadGroupSql);

            // --- PayHeadGroupMapping ---
            var copyPayHeadGroupMappingSql = $@"
                INSERT INTO [{schemaName}].[PayHeadGroupMappings]
                (PayHeadGroupMappingId, PayHeadGroupId, CompanyBranchId, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                SELECT PayHeadGroupMappingId, PayHeadGroupId, CompanyBranchId, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[PayHeadGroupMappings];";
            await _context.Database.ExecuteSqlRawAsync(copyPayHeadGroupMappingSql);
        }
        /// Seed UtilityFinancialYear AFTER company creation
        /// </summary>
        public async Task SeedUtilityFinancialYearAsync(string schemaName)
        {
            try
            {
                // 1. Get CompanyId (scalar query)
                var getCompanyIdSql = $"SELECT TOP 1 CompanyId FROM [{schemaName}].[Companies]";
                Guid companyId = await _context.Companies
                    .FromSqlRaw(getCompanyIdSql)
                    .Select(c => c.CompanyId)
                    .FirstOrDefaultAsync();

                if (companyId == Guid.Empty)
                    throw new Exception($"No CompanyId found in schema {schemaName}");

                // 2. Copy UtilityFinancialYears with parameterized CompanyId
                var copyFinancialYearSql = $@"
            INSERT INTO [{schemaName}].[UtilityFinancialYears]
            (UtilityFinancialYearId, CompanyId, FinancialYearStarts, FinancialYearEnds, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
            SELECT 
                NEWID(),
                @CompanyId,
                FinancialYearStarts, 
                FinancialYearEnds, 
                Status, 
                CreatedBy, 
                GETUTCDATE(), 
                ModifiedBy, 
                GETUTCDATE()
            FROM [dbo].[UtilityFinancialYears];";

                await _context.Database.ExecuteSqlRawAsync(copyFinancialYearSql,
                    new SqlParameter("@CompanyId", companyId));
            }
            catch
            {
                throw;
            }

        }
    }
}
