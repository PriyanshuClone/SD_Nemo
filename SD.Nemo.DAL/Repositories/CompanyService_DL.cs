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

        private readonly ITenantDbContextFactory _dbContextFactory;
        private readonly ILogger<CompanyService_DL> _logger;
        public CompanyService_DL(ITenantDbContextFactory dbContextFactory, ILogger<CompanyService_DL> logger)
        {
            _dbContextFactory = dbContextFactory;
            _logger = logger;
        }

        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();

        public async Task<Company> CreateCompany(Company company)
        {
            using var _SD_NemoDbContext = GetDbContext();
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

        public List<Company> CompanyList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyList in DAl start here..");
            var result = _SD_NemoDbContext.Companies
                .Include(g => g.CompanyGroup).ToList();
            _logger.LogInformation("CompanyList in DAl end here..");
            return result;
        }
        public async Task<Company> CompanyById(Guid guidCompanyId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyById in DAl start here ..");
            var companydto = await _SD_NemoDbContext.Companies.Include(C => C.CompanyGroup).FirstOrDefaultAsync(x => x.CompanyId == guidCompanyId);
            _logger.LogInformation("CompanyById in DAl end here..");
            return companydto;

        }


        public async Task<Company> CompanyUpdate(Company company)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CompanyUpdate in DAl start here ..");
            _SD_NemoDbContext.Entry(company).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            //_SD_NemoDbContext.SaveChanges();
            _logger.LogInformation("CompanyUpdate in DAl end here..");
            return company;
        }

        public async Task<bool> DeleteCompany(Guid guidCompanyId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("DeleteCompany in DAl start here ..");
            var CompanyToDelet = await _SD_NemoDbContext.Companies.FirstOrDefaultAsync(x => x.CompanyId == guidCompanyId);
            var result = _SD_NemoDbContext.Companies.Remove(CompanyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            _logger.LogInformation("DeleteCompany in DAl end here..");
            return true;
        }
    }
}
