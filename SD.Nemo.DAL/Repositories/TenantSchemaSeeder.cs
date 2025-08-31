using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using System;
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
            // 1. Get CompanyId from schema
            var getCompanyIdSql = $"SELECT TOP 1 CompanyId FROM [{schemaName}].[Companies]";


            // 2. Copy financial years from dbo into tenant schema with correct CompanyId
            var copyFinancialYearSql = $@"
        INSERT INTO [{schemaName}].[UtilityFinancialYears]
        (UtilityFinancialYearId, CompanyId, FinancialYearStarts, FinancialYearEnds, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
        SELECT 
            UtilityFinancialYearId,                               -- New PK for each row (if needed)
            '{{0}}',                               -- Inject CompanyId
            FinancialYearStarts, 
            FinancialYearEnds, 
            Status, 
            CreatedBy, 
            GETUTCDATE(), 
            ModifiedBy, 
            GETUTCDATE()
        FROM [dbo].[UtilityFinancialYears];";

            // Format query with CompanyId
            copyFinancialYearSql = string.Format(copyFinancialYearSql, getCompanyIdSql);

            await _context.Database.ExecuteSqlRawAsync(copyFinancialYearSql);
        }

    }
}
