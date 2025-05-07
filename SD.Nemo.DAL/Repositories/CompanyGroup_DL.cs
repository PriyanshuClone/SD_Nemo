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
    public class CompanyGroup_DL : ICompanyGroup_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly ILogger<CompanyGroup_DL> _logger;
        public CompanyGroup_DL(SD_NemoDbContext SD_NemoDbContext, ILogger<CompanyGroup_DL> logger)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
            _logger = logger;   
        }
        public async Task<CompanyGroup> CreateCompanyGroup(CompanyGroup companyGroup)
        {
            _logger.LogInformation("CreateCompanyGroup DAL method called.");
            try
            {
                var result = await _SD_NemoDbContext.AddAsync(companyGroup);
                _SD_NemoDbContext.SaveChanges();

                _logger.LogInformation("CompanyGroup entity successfully added to the database.");
                return companyGroup;
            }
            catch (Exception exp)
            {

                _logger.LogError("An exception occurred in CreateCompanyGroup DAL method: {Error}", exp.Message);
                throw exp;
            }
        }


        //public async Task<CompanyGroup> CreateCompanyGroup(CompanyGroup companyGroup)
        //{
        //    _logger.LogInformation("CreateCompanyGroup DAL method called.");

        //    using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();

        //    try
        //    {
        //        // Insert into the dynamic schema (default schema from DbContext)
        //        await _SD_NemoDbContext.AddAsync(companyGroup);
        //        await _SD_NemoDbContext.SaveChangesAsync();

        //        // Insert into Bubna schema via raw SQL
        //        var sql = @"INSERT INTO Bubna.CompanyGroup (CompanyGroupId, CompanyGroupName, Email, Status)
        //            VALUES (@p0, @p1, @p2, @p3, @p4)";

        //        await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
        //            companyGroup.Id,
        //            companyGroup.CompanyGroupName,
        //            companyGroup.Email,
        //            companyGroup.Status
        //        );

        //        await transaction.CommitAsync();

        //        _logger.LogInformation("CompanyGroup entity successfully added to both schemas.");
        //        return companyGroup;
        //    }
        //    catch (Exception exp)
        //    {
        //        await transaction.RollbackAsync();
        //        _logger.LogError("An exception occurred in CreateCompanyGroup DAL method: {Error}", exp.Message);
        //        throw;
        //    }
        //}


        public async Task<CompanyGroup> CreateCompanyGroupRegistration( CompanyGroup companyGroup, string schema)
        {
            _logger.LogInformation("CreateCompanyGroup DAL method called.");

            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();

            try
            {
                // 1. Insert into the default schema (as per current DbContext)
                await _SD_NemoDbContext.AddAsync(companyGroup);
                await _SD_NemoDbContext.SaveChangesAsync();

               

                // 3. Insert into the specified schema using raw SQL
                companyGroup.CreatedDate = DateTime.UtcNow;
                companyGroup.ModifiedDate = DateTime.UtcNow;
                companyGroup.CreatedBy = "System"; // or pass user ID/email from session
                companyGroup.ModifiedBy = "System";


                var insertSql = $@"
            INSERT INTO [{schema}].[CompanyGroups]
                (CompanyGroupId, CompanyGroupName, Status, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate, Email)
            VALUES
                (@p0, @p1, @p2, @p3, @p4, @p5, @p6,@p7);";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(insertSql,
                    companyGroup.Id,
                    companyGroup.CompanyGroupName,
                    companyGroup.Status,
                    companyGroup.CreatedBy,
                    companyGroup.CreatedDate,
                    companyGroup.ModifiedBy,
                    companyGroup.ModifiedDate,
                    companyGroup.Email

                );

                await transaction.CommitAsync();

                _logger.LogInformation("CompanyGroup entity successfully added to both schemas.");
                return companyGroup;
            }
            catch (Exception exp)
            {
                await transaction.RollbackAsync();
                _logger.LogError("An exception occurred in CreateCompanyGroup DAL method: {Error}", exp.Message);
                throw;
            }
        }






        public List<CompanyGroup> CompanyGroupList()
        {
            _logger.LogInformation($" start here in DL{nameof(CompanyGroupList)}");
            var result = _SD_NemoDbContext;

            _logger.LogInformation(" end here in DL CompanyGroupList{result}", result);
            return result.CompanyGroups.ToList();
        }

        public async Task<CompanyGroup> CompanyGroupById(Guid guidCompanyGroupId)
        {

            _logger.LogInformation("start here in  CompanyGroupById DAl method ....");
            var companyGroup = await _SD_NemoDbContext.CompanyGroups.FindAsync(guidCompanyGroupId);
            
            _logger.LogInformation("end here in  CompanyGroupById DAl method ....");
            return companyGroup;

        }
        public async Task<CompanyGroup> CompanyGroupUpdate(CompanyGroup companyGroup)
        {
            _logger.LogInformation("CompanyGroupUpdate in DAL start here..");
            _SD_NemoDbContext.Entry(companyGroup).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("CompanyGroupUpdate in DAL end here..");
            return companyGroup;
        }

        public async Task<bool> DeleteCompanyGroup(Guid guidCompanyGroupId)
        {
            _logger.LogInformation("DeleteCompanyGroup  start here ..");
            var companyGroupToDelet = await _SD_NemoDbContext.CompanyGroups.FirstOrDefaultAsync(x => x.Id == guidCompanyGroupId);
            var result = _SD_NemoDbContext.CompanyGroups.Remove(companyGroupToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            _logger.LogInformation("DeleteCompanyGroup  end here ..");
            return true;
        }


    }
}
