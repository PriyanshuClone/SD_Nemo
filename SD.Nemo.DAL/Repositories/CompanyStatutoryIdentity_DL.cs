using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class CompanyStatutoryIdentity_DL : ICompanyStatutoryIdentity_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly ILogger<CompanyStatutoryIdentity_DL> _Logger;
        public CompanyStatutoryIdentity_DL(SD_NemoDbContext SD_NemoDbContext, ILogger<CompanyStatutoryIdentity_DL> Logger)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
            _Logger = Logger;
        }
        public async Task<CompanyStatutoryIdentity> CreateCompanyStatutoryIdentity(CompanyStatutoryIdentity companyStatutoryIdentity)
        {
            _Logger.LogInformation("CreateCompanyStatutoryIdentity in DAl start here..");
            var result = await _SD_NemoDbContext.AddAsync(companyStatutoryIdentity);
            _SD_NemoDbContext.SaveChanges();
            _Logger.LogInformation("CreateCompanyStatutoryIdentity in DAl end here..");

            return companyStatutoryIdentity;
        }

        public List<CompanyStatutoryIdentity> CompanyStatutoryList()
        {
            _Logger.LogInformation("CompanyStatutoryList in DAl start here..");

            var result = _SD_NemoDbContext;

            _Logger.LogInformation("CompanyStatutoryList in DAl end here..");

            return result.CompanyStatutoryIdentities.ToList();

        }


        public List<CompanyStatutoryIdentity> CompanyStatutoryListByCompanyBranchId(Guid CompanyBranchId)
        {
            _Logger.LogInformation("CompanyStatutoryList in DAl start here..");

            var companyStatutory = _SD_NemoDbContext.CompanyStatutoryIdentities.Where(x => x.CompanyBranchId == CompanyBranchId).ToList();
            _Logger.LogInformation("CompanyStatutoryList in DAl end here..");

            return companyStatutory;
        }



        public async Task<CompanyStatutoryIdentity> CompanyStatutoryById(Guid guidCompanyId)
        {
            _Logger.LogInformation("CompanyStatutoryById in DAl start here..");

            var company = await _SD_NemoDbContext.CompanyStatutoryIdentities.FindAsync(guidCompanyId);

            _Logger.LogInformation("CompanyStatutoryById in DAl end here..");

            return company;

        }
        public async Task<CompanyStatutoryIdentity> CompanyStatutoryUpdate(CompanyStatutoryIdentity companyStatutoryIdentity)
        {
            _Logger.LogInformation("CompanyStatutoryUpdate in DAl start here..");

            _SD_NemoDbContext.Entry(companyStatutoryIdentity).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _Logger.LogInformation("CompanyStatutoryUpdate in DAl end here..");

            return companyStatutoryIdentity;
        }

        public async Task<bool> DeleteCompanyStatutory(Guid Id)
        {
            _Logger.LogInformation("DeleteCompanyStatutory in DAl start here..");

            var CompanyStatutoryToDelet = await _SD_NemoDbContext.CompanyStatutoryIdentities.FirstOrDefaultAsync(x => x.Id == Id);
            var result = _SD_NemoDbContext.CompanyStatutoryIdentities.Remove(CompanyStatutoryToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _Logger.LogInformation("DeleteCompanyStatutory in DAl start here..");

            return true;
        }

    }
}
