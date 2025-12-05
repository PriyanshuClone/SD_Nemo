using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class CompanyService_DL:ICompanyService_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly ILogger<CompanyService_DL> _logger;
        public CompanyService_DL(SD_NemoDbContext SD_NemoDbContext, ILogger<CompanyService_DL> logger)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
            _logger = logger;
        }



        public async Task<Company> CreateCompany(Company company)
        {
            _logger.LogInformation("CreateCompany in DAl start here...");
            try
            {
                var result = await _SD_NemoDbContext.AddAsync(company);
                _SD_NemoDbContext.SaveChanges();
                _logger.LogInformation("Company successfully created.");
                return company;
            }
            catch(Exception exp) 
            {
                _logger.LogError("Error occurred while creating company. Exception: {ExceptionMessage}", exp.Message);
                throw exp;
            }
        }

        //public async Task<Company> CreateCompany(Company company)
        //{
        //    _logger.LogInformation("CreateCompany in DAL started...");

        //    using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();

        //    try
        //    {
        //        // Primary insert into current tenant schema
        //        await _SD_NemoDbContext.Companies.AddAsync(company);
        //        await _SD_NemoDbContext.SaveChangesAsync();

        //        // Raw SQL insert into Bubna.Company
        //        var sql = @"INSERT INTO Bubna.Company 
        //            (CompanyId, CompanyName, CompanyCode, CompanyGroupId, Industry, DateFormat, DateFieldSeperator, TimeFormat, TimeDisplayFormat, Timezone, AdjustForDST, Status) 
        //            VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6,@p7,@p8,@p9,@p10,@p11,)";

        //        await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
        //            company.CompanyId,
        //            company.CompanyName,
        //            company.CompanyCode,
        //            company.CompanyGroupId,
        //            company.Industry,
        //            company.DateFormat,
        //            company.DateFieldSeperator,
        //            company.TimeFormat,
        //            company.TimeDisplayFormat,
        //            company.Timezone,
        //            company.AdjustForDST,
        //            company.Status
        //        );

        //        await transaction.CommitAsync();

        //        _logger.LogInformation("Company successfully created in both schemas.");
        //        return company;
        //    }
        //    catch (Exception exp)
        //    {
        //        await transaction.RollbackAsync();
        //        _logger.LogError("Error occurred while creating company. Exception: {ExceptionMessage}", exp.Message);
        //        throw;
        //    }
        //}

        public async Task<Company> CreateCompanyRegistration(Company company, string schema)
        {
            _logger.LogInformation("CreateCompany in DAL started...");

            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();

            try
            {
                

                // 2. Insert into current schema (via EF)
                await _SD_NemoDbContext.Companies.AddAsync(company);
                await _SD_NemoDbContext.SaveChangesAsync();

                

                // 3. Insert into the specified schema using raw SQL
                company.CreatedDate = DateTime.UtcNow;
                company.ModifiedDate = DateTime.UtcNow;
                company.CreatedBy = "System"; // or pass user ID/email from session
                company.ModifiedBy = "System";


                // 3. Raw SQL insert into dynamic schema
                var sql = $@"
            INSERT INTO [{schema}].[Companies] 
            (CompanyId, CompanyName, CompanyCode, CompanyGroupId, Industry, DateFormat, DateFieldSeperator, TimeFormat, TimeDisplayFormat, Timezone, AdjustForDST, Status,CreatedDate, ModifiedDate, CreatedBy, ModifiedBy) 
            VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11, @p12, @p13, @p14, @p15)";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                    company.CompanyId,
                    company.CompanyName,
                    company.CompanyCode,
                    company.CompanyGroupId,
                    company.Industry,
                    company.DateFormat,
                    company.DateFieldSeperator,
                    company.TimeFormat,
                    company.TimeDisplayFormat,
                    company.Timezone,
                    company.AdjustForDST,
                    company.Status,
                     company.CreatedDate,
                     company.ModifiedDate,
                     company.CreatedBy,
                     company.ModifiedBy

                );

                // ---------------------------
                // 3. Insert default branch only in tenant schema
                // ---------------------------
                var fixedBranchId = new Guid("C969F260-FE89-486C-54C2-08DDD0F4AACD");
                var fixedCurrencyId = new Guid("571D98C0-6B29-4C8D-3D45-08DDE4576057");
                var branchCreatedDate = DateTime.UtcNow;

                var sqlBranch = $@"
                INSERT INTO [{schema}].[CompanyBranches] 
                (CompanyBranchId, CompanyBranchName, CurrencyId, Status, CompanyId, CreatedDate, ModifiedDate, CreatedBy, ModifiedBy)
                VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8)";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sqlBranch,
                    fixedBranchId,
                    company.CompanyName,          // branch name = company name
                    fixedCurrencyId,              // fixed CurrencyId
                    true,                         // Status = Active
                    company.CompanyId,
                    branchCreatedDate,
                    branchCreatedDate,
                    "System",
                    "System"
                );

                await transaction.CommitAsync();
                var seeder = new TenantSchemaSeeder(_SD_NemoDbContext);
                await seeder.SeedUtilityFinancialYearAsync(schema);
                _logger.LogInformation("Company successfully created in both schemas.");
                return company;
            }
            catch (Exception exp)
            {
                await transaction.RollbackAsync();
                _logger.LogError("Error occurred while creating company. Exception: {ExceptionMessage}", exp.Message);
                throw;
            }

        }







        //public List<Company> CompanyList()
        //{
        //    _logger.LogInformation("CompanyList in DAl start here..");
        //    var result = _SD_NemoDbContext;
        //    _logger.LogInformation("CompanyList in DAl end here..");
        //    return result.Companies.Include(G => G.CompanyGroup)
        //        .ToList();
        //}

        public List<Company> CompanyList()
        {
            _logger.LogInformation("CompanyList in DAl start here..");
            var result = _SD_NemoDbContext.Companies
                .Include(g => g.CompanyGroup).ToList();
            _logger.LogInformation("CompanyList in DAl end here..");
            return result;
        }



        //public async Task<Company> CompanyById(Guid guidCompanyId)
        //{

        //    var companydto = await _SD_NemoDbContext.Companies.Include(G => G.CompanyGroup)
        //        .FirstOrDefaultAsync(x => x.Id == guidCompanyId);
        //    // .FindAsync(guidCompanyId);
        //    //if (companydto == null)
        //    //{
        //    //    return NotFound(companydto);
        //    //}
        //    return companydto;

        //}

        public async Task<Company> CompanyById(Guid guidCompanyId)
        {

            _logger.LogInformation("CompanyById in DAl start here ..");
            var companydto = await _SD_NemoDbContext.Companies.Include(C => C.CompanyGroup).FirstOrDefaultAsync(x => x.CompanyId == guidCompanyId);
            _logger.LogInformation("CompanyById in DAl end here..");
            return companydto;

        }


        public async Task<Company> CompanyUpdate(Company company)
        {
            _logger.LogInformation("CompanyUpdate in DAl start here ..");
            _SD_NemoDbContext.Entry(company).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            //_SD_NemoDbContext.SaveChanges();
            _logger.LogInformation("CompanyUpdate in DAl end here..");
            return company;
        }

        public async Task<bool> DeleteCompany(Guid guidCompanyId)
        {
            _logger.LogInformation("DeleteCompany in DAl start here ..");
            var CompanyToDelet = await _SD_NemoDbContext.Companies.FirstOrDefaultAsync(x => x.CompanyId == guidCompanyId);
            var result = _SD_NemoDbContext.Companies.Remove(CompanyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            _logger.LogInformation("DeleteCompany in DAl end here..");
            return true;
        }

        public async Task<bool> CheckCompanyNameExists(string companyName)
        {
            _logger.LogInformation("CheckCompanyNameExists in DAL start here with companyName: {CompanyName}", companyName);
            
            if (string.IsNullOrWhiteSpace(companyName))
            {
                _logger.LogWarning("Company name is null or empty");
                return false;
            }

            // Check if company name exists in Companies table
            var companyExists = await _SD_NemoDbContext.Companies
                .AnyAsync(x => x.CompanyName.ToLower() == companyName.ToLower());

            // Check if company name exists in CompanyGroups table (CompanyGroupName)
            var companyGroupExists = await _SD_NemoDbContext.CompanyGroups
                .AnyAsync(x => x.CompanyGroupName.ToLower() == companyName.ToLower());

            var exists = companyExists || companyGroupExists;
            
            _logger.LogInformation("CheckCompanyNameExists in DAL end here. Company exists: {Exists}, CompanyGroup exists: {CompanyGroupExists}, Result: {Result}", 
                companyExists, companyGroupExists, exists);
            
            return exists;
        }
    }
}
