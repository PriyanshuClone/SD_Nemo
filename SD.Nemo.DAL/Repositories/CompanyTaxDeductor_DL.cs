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
        private readonly ITenantDbContextFactory _dbContextFactory;
        private readonly ILogger<CompanyTaxDeductor_DL> _logger;
        public CompanyTaxDeductor_DL(ITenantDbContextFactory dbContextFactory, ILogger<CompanyTaxDeductor_DL> logger)
        {
            _dbContextFactory = dbContextFactory;
            _logger = logger;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<CompanyTaxDeductor> CreatCompanyTaxDeductor(CompanyTaxDeductor companyTaxDeductor)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CreatCompanyTaxDeductor In DAl start here ..");
            var result = await _SD_NemoDbContext.AddAsync(companyTaxDeductor);
            _SD_NemoDbContext.SaveChanges();

            _logger.LogInformation("CreatCompanyTaxDeductor In DAl end here ..");

            return companyTaxDeductor;
        }

        public List<CompanyTaxDeductor> CompanyTaxDeductorList(Guid branchID)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyTaxDeductorList In DAl start here ..");
            var result = _SD_NemoDbContext.CompanyTaxDeductors
                .Where(x => x.CompanyBranchId == branchID).ToList();

            _logger.LogInformation("CompanyTaxDeductorList In DAl end here ..");

            return result;
        }

        public async Task<CompanyTaxDeductor> CompanyTaxDeductorById(Guid guidCompanyId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyTaxDeductorById In DAl start here ..");
            var companyTaxDeductor = await _SD_NemoDbContext.CompanyTaxDeductors.FindAsync(guidCompanyId);

            _logger.LogInformation("CompanyTaxDeductorById In DAl end here ..");

            return companyTaxDeductor;

        }
        public async Task<CompanyTaxDeductor> CompanyTaxDeductorUpdate(CompanyTaxDeductor companyTaxDeductor)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyTaxDeductorUpdate In DAl start here ..");

            _SD_NemoDbContext.Entry(companyTaxDeductor).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("CompanyTaxDeductorUpdate In DAl end here ..");

            return companyTaxDeductor;
        }

        public async Task<bool> DeleteTaxDeductorCompany(Guid guidCompanyId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("DeleteTaxDeductorCompany In DAl start here ..");

            var CompanytaxDeductorToDelet = await _SD_NemoDbContext.CompanyTaxDeductors.FirstOrDefaultAsync(x => x.Id == guidCompanyId);
            var result = _SD_NemoDbContext.CompanyTaxDeductors.Remove(CompanytaxDeductorToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DeleteTaxDeductorCompany In DAl end here ..");

            return true;
        }


    }
}
