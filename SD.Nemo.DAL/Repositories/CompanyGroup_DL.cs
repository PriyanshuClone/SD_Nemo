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

        private readonly ITenantDbContextFactory _dbContextFactory;
        private readonly ILogger<CompanyGroup_DL> _logger;
        public CompanyGroup_DL(ITenantDbContextFactory dbContextFactory, ILogger<CompanyGroup_DL> logger)
        {
            _dbContextFactory = dbContextFactory;
            _logger = logger;   
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<CompanyGroup> CreateCompanyGroup(CompanyGroup companyGroup)
        {
            using var _SD_NemoDbContext = GetDbContext();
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

        public List<CompanyGroup> CompanyGroupList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation($" start here in DL{nameof(CompanyGroupList)}");
            var result = _SD_NemoDbContext;

            _logger.LogInformation(" end here in DL CompanyGroupList{result}", result);
            return result.CompanyGroups.ToList();
        }

        public async Task<CompanyGroup> CompanyGroupById(Guid guidCompanyGroupId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("start here in  CompanyGroupById DAl method ....");
            var companyGroup = await _SD_NemoDbContext.CompanyGroups.FindAsync(guidCompanyGroupId);
            
            _logger.LogInformation("end here in  CompanyGroupById DAl method ....");
            return companyGroup;

        }
        public async Task<CompanyGroup> CompanyGroupUpdate(CompanyGroup companyGroup)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyGroupUpdate in DAL start here..");
            _SD_NemoDbContext.Entry(companyGroup).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("CompanyGroupUpdate in DAL end here..");
            return companyGroup;
        }

        public async Task<bool> DeleteCompanyGroup(Guid guidCompanyGroupId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("DeleteCompanyGroup  start here ..");
            var companyGroupToDelet = await _SD_NemoDbContext.CompanyGroups.FirstOrDefaultAsync(x => x.Id == guidCompanyGroupId);
            var result = _SD_NemoDbContext.CompanyGroups.Remove(companyGroupToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            _logger.LogInformation("DeleteCompanyGroup  end here ..");
            return true;
        }


    }
}
