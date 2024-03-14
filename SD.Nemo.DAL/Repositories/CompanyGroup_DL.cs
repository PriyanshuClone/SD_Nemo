using Microsoft.EntityFrameworkCore;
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
        public CompanyGroup_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<CompanyGroup> CreateCompanyGroup(CompanyGroup companyGroup)
        {
            try
            {
                var result = await _SD_NemoDbContext.AddAsync(companyGroup);
                _SD_NemoDbContext.SaveChanges();
                return companyGroup;
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        public List<CompanyGroup> CompanyGroupList()
        {
            var result = _SD_NemoDbContext;
            return result.CompanyGroups.ToList();
        }

        public async Task<CompanyGroup> CompanyGroupById(Guid guidCompanyGroupId)
        {

            var companyGroup = await _SD_NemoDbContext.CompanyGroups.FindAsync(guidCompanyGroupId);
            
            return companyGroup;

        }
        public async Task<CompanyGroup> CompanyGroupUpdate(CompanyGroup companyGroup)
        {
            _SD_NemoDbContext.Entry(companyGroup).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return companyGroup;
        }

        public async Task<bool> DeleteCompanyGroup(Guid guidCompanyGroupId)
        {
            var companyGroupToDelet = await _SD_NemoDbContext.CompanyGroups.FirstOrDefaultAsync(x => x.Id == guidCompanyGroupId);
            var result = _SD_NemoDbContext.CompanyGroups.Remove(companyGroupToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
