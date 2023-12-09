using Microsoft.EntityFrameworkCore;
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
        public CompanyStatutoryIdentity_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<CompanyStatutoryIdentity> CreateCompanyStatutoryIdentity(CompanyStatutoryIdentity companyStatutoryIdentity)
        {
            var result = await _SD_NemoDbContext.AddAsync(companyStatutoryIdentity);
            _SD_NemoDbContext.SaveChanges();
            return companyStatutoryIdentity;
        }

        public List<CompanyStatutoryIdentity> CompanyStatutoryList()
        {
            var result = _SD_NemoDbContext;
            return result.CompanyStatutoryIdentities.ToList();
        }


        public List<CompanyStatutoryIdentity> CompanyStatutoryListByCompanyBranchId(Guid CompanyBranchId)
        {
            var companyStatutory = _SD_NemoDbContext.CompanyStatutoryIdentities.Where(x => x.CompanyBranchId == CompanyBranchId).ToList();
            return companyStatutory;
        }



        public async Task<CompanyStatutoryIdentity> CompanyStatutoryById(Guid guidCompanyId)
        {

            var company = await _SD_NemoDbContext.CompanyStatutoryIdentities.FindAsync(guidCompanyId);
           
            return company;

        }
        public async Task<CompanyStatutoryIdentity> CompanyStatutoryUpdate(CompanyStatutoryIdentity companyStatutoryIdentity)
        {
            _SD_NemoDbContext.Entry(companyStatutoryIdentity).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return companyStatutoryIdentity;
        }

        public async Task<bool> DeleteCompanyStatutory(Guid Id)
        {
            var CompanyStatutoryToDelet = await _SD_NemoDbContext.CompanyStatutoryIdentities.FirstOrDefaultAsync(x => x.Id == Id);
            var result = _SD_NemoDbContext.CompanyStatutoryIdentities.Remove(CompanyStatutoryToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
