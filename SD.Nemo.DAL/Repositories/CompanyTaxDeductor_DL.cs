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
    public class CompanyTaxDeductor_DL : ICompanyTaxDeductor_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly ILogger<CompanyTaxDeductor_DL> _logger;
        public CompanyTaxDeductor_DL(SD_NemoDbContext SD_NemoDbContext , ILogger<CompanyTaxDeductor_DL> logger)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
            _logger = logger;
        }
        public async Task<CompanyTaxDeductor> CreatCompanyTaxDeductor(CompanyTaxDeductor companyTaxDeductor)
        {
            _logger.LogInformation("CreatCompanyTaxDeductor In DAl start here ..");
            var result = await _SD_NemoDbContext.AddAsync(companyTaxDeductor);
            _SD_NemoDbContext.SaveChanges();

            _logger.LogInformation("CreatCompanyTaxDeductor In DAl end here ..");

            return companyTaxDeductor;
        }

        public List<CompanyTaxDeductor> CompanyTaxDeductorList(Guid branchID)
        {
            _logger.LogInformation("CompanyTaxDeductorList In DAl start here ..");
            var result = _SD_NemoDbContext.CompanyTaxDeductors
                .Where(x => x.CompanyBranchId == branchID).ToList();

            _logger.LogInformation("CompanyTaxDeductorList In DAl end here ..");

            return result;
        }

        public async Task<CompanyTaxDeductor> CompanyTaxDeductorById(Guid guidCompanyId)
        {

            _logger.LogInformation("CompanyTaxDeductorById In DAl start here ..");
            var companyTaxDeductor = await _SD_NemoDbContext.CompanyTaxDeductors.FindAsync(guidCompanyId);

            _logger.LogInformation("CompanyTaxDeductorById In DAl end here ..");

            return companyTaxDeductor;

        }
        public async Task<CompanyTaxDeductor> CompanyTaxDeductorUpdate(CompanyTaxDeductor companyTaxDeductor)
        {
            _logger.LogInformation("CompanyTaxDeductorUpdate In DAl start here ..");

            _SD_NemoDbContext.Entry(companyTaxDeductor).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("CompanyTaxDeductorUpdate In DAl end here ..");

            return companyTaxDeductor;
        }

        public async Task<bool> DeleteTaxDeductorCompany(Guid guidCompanyId)
        {
            _logger.LogInformation("DeleteTaxDeductorCompany In DAl start here ..");

            var CompanytaxDeductorToDelet = await _SD_NemoDbContext.CompanyTaxDeductors.FirstOrDefaultAsync(x => x.Id == guidCompanyId);
            var result = _SD_NemoDbContext.CompanyTaxDeductors.Remove(CompanytaxDeductorToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DeleteTaxDeductorCompany In DAl end here ..");

            return true;
        }


    }
}
