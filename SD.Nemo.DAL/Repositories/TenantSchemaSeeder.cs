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

            // --- CustomFormulas ---
            var copyCustomFormulaSql = $@"
            INSERT INTO [{schemaName}].[CustomFormulas]
            (CustomFormulaId, CustomFormulaName, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
            SELECT CustomFormulaId, CustomFormulaName, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
            FROM [dbo].[CustomFormulas];";
            await _context.Database.ExecuteSqlRawAsync(copyCustomFormulaSql);

            // --- RegularizationTypeMaster ---
            var copyRegularizationTypeMasterSql = $@"
                INSERT INTO [{schemaName}].[RegularizationTypeMasters]
                (RegularizationTypeId, RegularizationTypeName, Description, CheckType, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                SELECT RegularizationTypeId, RegularizationTypeName, Description, CheckType, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[RegularizationTypeMasters];";
            await _context.Database.ExecuteSqlRawAsync(copyRegularizationTypeMasterSql);

            // Try to get CompanyBranchId if it exists (for tables that require it)
            var getCompanyBranchIdSql = $"SELECT TOP 1 CompanyBranchId FROM [{schemaName}].[CompanyBranches]";
            Guid? companyBranchId = null;
            try
            {
                var branchId = await _context.CompanyBranches
                    .FromSqlRaw(getCompanyBranchIdSql)
                    .Select(c => c.Id)
                    .FirstOrDefaultAsync();
                if (branchId != Guid.Empty)
                {
                    companyBranchId = branchId;
                }
            }
            catch
            {
                // CompanyBranchId not available yet, skip tables that require it
            }

            // --- Shifts (requires CompanyBranchId) ---
            if (companyBranchId.HasValue)
            {
                var copyShiftSql = $@"
                    INSERT INTO [{schemaName}].[Shifts]
                    (ShiftID, ShiftName, StartTime, EndTime, StartTimeGracePeriod, EndTimeGracePeriod, WorkDuration, HalfDayDuration, MaximumBreakDuration, MaximumNumberOfBreak, AutoClockOut, ThresholdHours, EarlyEntryIncl, ShiftStartDays, ShiftEndDays, NoOFEmployeesInShift, CompanyBranchId, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                    SELECT ShiftID, ShiftName, StartTime, EndTime, StartTimeGracePeriod, EndTimeGracePeriod, WorkDuration, HalfDayDuration, MaximumBreakDuration, MaximumNumberOfBreak, AutoClockOut, ThresholdHours, EarlyEntryIncl, ShiftStartDays, ShiftEndDays, NoOFEmployeesInShift, @CompanyBranchId, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                    FROM [dbo].[Shifts];";
                await _context.Database.ExecuteSqlRawAsync(copyShiftSql,
                    new SqlParameter("@CompanyBranchId", companyBranchId.Value));
            }

            // --- AttendenceSources / SourceMaster (requires CompanyBranchId) ---
            if (companyBranchId.HasValue)
            {
                var copyAttendenceSourceSql = $@"
                    INSERT INTO [{schemaName}].[AttendenceSources]
                    (SourceID, Name, Type, Location, Status, CompanyBranchId, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                    SELECT SourceID, Name, Type, Location, Status, @CompanyBranchId, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                    FROM [dbo].[AttendenceSources];";
                await _context.Database.ExecuteSqlRawAsync(copyAttendenceSourceSql,
                    new SqlParameter("@CompanyBranchId", companyBranchId.Value));
            }

            // --- ESICalculationMonthLimits (requires CompanyBranchId) ---
            if (companyBranchId.HasValue)
            {
                var copyESICalculationMonthLimitSql = $@"
                    INSERT INTO [{schemaName}].[ESICalculationMonthLimits]
                    (ESICalculationMonthLimitID, BranchID, FirstMonth, SecondMonth, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                    SELECT ESICalculationMonthLimitID, @CompanyBranchId, FirstMonth, SecondMonth, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                    FROM [dbo].[ESICalculationMonthLimits];";
                await _context.Database.ExecuteSqlRawAsync(copyESICalculationMonthLimitSql,
                    new SqlParameter("@CompanyBranchId", companyBranchId.Value));
            }

            // --- BranchOvertimeSettings (requires CompanyBranchId) ---
            if (companyBranchId.HasValue)
            {
                var copyBranchOvertimeSettingSql = $@"
                    INSERT INTO [{schemaName}].[BranchOvertimeSettings]
                    (BranchOvertimeSettingID, CompanyBranchId, OTDailyLimit, OTWeeklyLimit, OTMonthlyLimit, OTQuarterlyLimit, OTAnuualyLimit, NormalOTRateMultiplierBase, NormalOTRate, HolidayOTRateMultiplierBase, HolidayOTRate, OverTimeWorkingDay, WorkkingHours, BranchOTHoursRule, BookKeeping, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                    SELECT BranchOvertimeSettingID, @CompanyBranchId, OTDailyLimit, OTWeeklyLimit, OTMonthlyLimit, OTQuarterlyLimit, OTAnuualyLimit, NormalOTRateMultiplierBase, NormalOTRate, HolidayOTRateMultiplierBase, HolidayOTRate, OverTimeWorkingDay, WorkkingHours, BranchOTHoursRule, BookKeeping, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                    FROM [dbo].[BranchOvertimeSettings];";
                await _context.Database.ExecuteSqlRawAsync(copyBranchOvertimeSettingSql,
                    new SqlParameter("@CompanyBranchId", companyBranchId.Value));
            }

        }
        // Seed UtilityFinancialYear AFTER company creation
        public async Task SeedUtilityFinancialYearAsync(string schemaName)
        {
            try
            {
                // 1. Get CompanyId (scalar query)
                var getCompanyIdSql = $"SELECT TOP 1 CompanyId FROM [{schemaName}].[Companies]";
                var getCompanyBranchIdSql = $"SELECT TOP 1 CompanyBranchId FROM [{schemaName}].[CompanyBranches]";
                Guid companyId = await _context.Companies
                    .FromSqlRaw(getCompanyIdSql)
                    .Select(c => c.CompanyId)
                    .FirstOrDefaultAsync();
                Guid companyBranchId = await _context.CompanyBranches
                    .FromSqlRaw(getCompanyBranchIdSql)
                    .Select(c => c.Id)
                    .FirstOrDefaultAsync();
                if (companyId == Guid.Empty)
                    throw new Exception($"No CompanyId found in schema {schemaName}");

                if (companyBranchId == Guid.Empty)
                    throw new Exception($"No CompanyBranchId found in schema {schemaName}");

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
                SELECT PayHeadGroupMappingId, PayHeadGroupId, @CompanyBranchId, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[PayHeadGroupMappings];";
                await _context.Database.ExecuteSqlRawAsync(copyPayHeadGroupMappingSql,
                    new SqlParameter("@CompanyBranchId", companyBranchId));

                // --- PayHeads ---
                var copyPayHeadsSql = $@"
                INSERT INTO [{schemaName}].[PayHeads]
                (PayHeadId, PayHeadName, PayHeadDisplayName, Status, CreatedDate, ModifiedDate, CreatedBy, ModifiedBy,
                 EligibilityMaxSalaryLimit, EligibilityMinSalaryLimit, IsIncludeInCTC, IsOverrideAtCompanyLevel, IsOverrideAtEmployeeLevel,
                 MaxSalaryAmt, MinSalaryAmt, PayHeadFrequency, PayHeadGroupId, PayHeadMaxAmount, PayHeadMaxSalaryAmountAsPerCompany,
                 PayHeadMaxSalaryAmountEmployee, PayHeadType, SerialNumber, IncludeInSalarySlip, DisbursementFrequency,
                 MonthsToSpread, StartMonthOfDisbursement)
                SELECT PayHeadId, PayHeadName, PayHeadDisplayName, Status, GETUTCDATE(), GETUTCDATE(), CreatedBy, ModifiedBy,
                       EligibilityMaxSalaryLimit, EligibilityMinSalaryLimit, IsIncludeInCTC, IsOverrideAtCompanyLevel, IsOverrideAtEmployeeLevel,
                       MaxSalaryAmt, MinSalaryAmt, PayHeadFrequency, PayHeadGroupId, PayHeadMaxAmount, PayHeadMaxSalaryAmountAsPerCompany,
                       PayHeadMaxSalaryAmountEmployee, PayHeadType, SerialNumber, IncludeInSalarySlip, DisbursementFrequency,
                       MonthsToSpread, StartMonthOfDisbursement
                FROM [dbo].[PayHeads];";
                await _context.Database.ExecuteSqlRawAsync(copyPayHeadsSql);

                // --- PayHeadDetails ---
                var copyPayHeadDetailsSql = $@"
                INSERT INTO [{schemaName}].[PayHeadDetails]
                (PayHeadDetailId, PayHeadId, CreatedDate, ModifiedDate, CreatedBy, ModifiedBy, CalculationType, PayHeadValue)
                SELECT PayHeadDetailId, PayHeadId, GETUTCDATE(), GETUTCDATE(), CreatedBy, ModifiedBy, CalculationType, PayHeadValue
                FROM [dbo].[PayHeadDetails];";
                await _context.Database.ExecuteSqlRawAsync(copyPayHeadDetailsSql);

                // --- PayHeadCalculations ---
                var copyPayHeadCalculationsSql = $@"
                INSERT INTO [{schemaName}].[PayHeadCalculations]
                (PayHeadCalculationId, PayHeadId, PayHeadDetailId, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                SELECT PayHeadCalculationId, PayHeadId, PayHeadDetailId, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[PayHeadCalculations];";
                await _context.Database.ExecuteSqlRawAsync(copyPayHeadCalculationsSql);

                // --- PayHeadTemplates ---
                var copyPayHeadTemplatesSql = $@"
                INSERT INTO [{schemaName}].[PayHeadTemplates]
                (PayHeadTemplateId, PayHeadTemplateName, PayHeadTemplateDescription, Status, CreatedDate, ModifiedDate, CreatedBy, ModifiedBy, SerialNumber)
                SELECT PayHeadTemplateId, PayHeadTemplateName, PayHeadTemplateDescription, Status, GETUTCDATE(), GETUTCDATE(), CreatedBy, ModifiedBy, SerialNumber
                FROM [dbo].[PayHeadTemplates];";
                await _context.Database.ExecuteSqlRawAsync(copyPayHeadTemplatesSql);

                // --- PayHeadTemplateMappings ---
                var copyPayHeadTemplateMappingsSql = $@"
                INSERT INTO [{schemaName}].[PayHeadTemplateMappings]
                (PayHeadTemplateMappingId, PayHeadId, PayHeadTemplateId, PayHeadCalculationBasedOnFixedOrPercent, PayHeadValue, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                SELECT PayHeadTemplateMappingId, PayHeadId, PayHeadTemplateId, PayHeadCalculationBasedOnFixedOrPercent, PayHeadValue, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[PayHeadTemplateMappings];";
                await _context.Database.ExecuteSqlRawAsync(copyPayHeadTemplateMappingsSql);

                // --- PayHeadTemplateDetails ---
                var copyPayHeadTemplateDetailsSql = $@"
                INSERT INTO [{schemaName}].[PayHeadTemplateDetails]
                (PayHeadTemplateDetailsId, Status, CreatedDate, ModifiedDate, CreatedBy, ModifiedBy, PayHeadTemplateMappingId, PayHeadTemplateId, CustomFormulaId, PayHeadId)
                SELECT PayHeadTemplateDetailsId, Status, GETUTCDATE(), GETUTCDATE(), CreatedBy, ModifiedBy, PayHeadTemplateMappingId, PayHeadTemplateId, CustomFormulaId, PayHeadId
                FROM [dbo].[PayHeadTemplateDetails];";
                await _context.Database.ExecuteSqlRawAsync(copyPayHeadTemplateDetailsSql);


                // Insert into InitialSetupStatuses
                var copyInitialSetupStatusesSql = $@"
                INSERT INTO [{schemaName}].[InitialSetupStatuses]
                (InitialSetupStatusID, CompanyBranchId, IsSetupComplete, CompletedOn, LastUpdated, UpdatedBy, CreatedDate, ModifiedDate, CreatedBy, ModifiedBy)
                SELECT InitialSetupStatusID, @CompanyBranchId, IsSetupComplete, CompletedOn, GETUTCDATE(), UpdatedBy, GETUTCDATE(), ModifiedDate, CreatedBy, ModifiedBy
                FROM [dbo].[InitialSetupStatuses];";
                await _context.Database.ExecuteSqlRawAsync(copyInitialSetupStatusesSql,
                    new SqlParameter("@CompanyBranchId", companyBranchId));

                // Insert into InitialSetupSteps
                var copyInitialSetupStepsSql = $@"
                INSERT INTO [{schemaName}].[InitialSetupSteps]
                (SetupStepId, CompanyBranchId, StepName, IsCompleted, CompletedOn, LastUpdated, UpdatedBy, CreatedDate, ModifiedDate, CreatedBy, ModifiedBy)
                SELECT SetupStepId, @CompanyBranchId, StepName, IsCompleted, CompletedOn, GETUTCDATE(), UpdatedBy, GETUTCDATE(), ModifiedDate, CreatedBy, ModifiedBy
                FROM [dbo].[InitialSetupSteps];";
                await _context.Database.ExecuteSqlRawAsync(copyInitialSetupStepsSql,
                    new SqlParameter("@CompanyBranchId", companyBranchId));

                // --- ESICalculationMonthLimit ---
                var copyESICalculationMonthLimitSql = $@"
                INSERT INTO [{schemaName}].[ESICalculationMonthLimits]
                (ESICalculationMonthLimitID, BranchID, FirstMonth, SecondMonth, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                SELECT ESICalculationMonthLimitID, @CompanyBranchId, FirstMonth, SecondMonth, Status, CreatedBy, GETUTCDATE(), ModifiedBy, GETUTCDATE()
                FROM [dbo].[ESICalculationMonthLimits];";
                await _context.Database.ExecuteSqlRawAsync(copyESICalculationMonthLimitSql,
                    new SqlParameter("@CompanyBranchId", companyBranchId));
            }
            catch
            {
                throw;
            }

        }
    }
}
