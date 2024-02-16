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
    public class CompanyTaxDeductor_DL : ICompanyTaxDeductor_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public CompanyTaxDeductor_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<CompanyTaxDeductor> CreatCompanyTaxDeductor(CompanyTaxDeductor companyTaxDeductor)
        {
            var result = await _SD_NemoDbContext.AddAsync(companyTaxDeductor);
            _SD_NemoDbContext.SaveChanges();
            return companyTaxDeductor;
        }

        public List<CompanyTaxDeductor> CompanyTaxDeductorList()
        {
            var result = _SD_NemoDbContext;
            return result.CompanyTaxDeductors.ToList();
        }

        public async Task<CompanyTaxDeductor> CompanyTaxDeductorById(Guid guidCompanyId)
        {

            var companyTaxDeductor = await _SD_NemoDbContext.CompanyTaxDeductors.FindAsync(guidCompanyId);
          
            return companyTaxDeductor;

        }
        public async Task<CompanyTaxDeductor> CompanyTaxDeductorUpdate(CompanyTaxDeductor companyTaxDeductor)
        {
            _SD_NemoDbContext.Entry(companyTaxDeductor).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return companyTaxDeductor;
        }

        public async Task<bool> DeleteTaxDeductorCompany(Guid guidCompanyId)
        {
            var CompanytaxDeductorToDelet = await _SD_NemoDbContext.CompanyTaxDeductors.FirstOrDefaultAsync(x => x.Id == guidCompanyId);
            var result = _SD_NemoDbContext.CompanyTaxDeductors.Remove(CompanytaxDeductorToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
