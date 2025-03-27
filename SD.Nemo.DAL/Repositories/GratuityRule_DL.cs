using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class GratuityRule_DL
    {

        private readonly ITenantDbContextFactory _dbContextFactory;
        public GratuityRule_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<GratuityRule> CreateCompany(GratuityRule gratuityRule)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(gratuityRule);
            _SD_NemoDbContext.SaveChanges();
            return gratuityRule;
        }

        public List<GratuityRule> CompanyList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.GratuityRules.ToList();
        }

        public async Task<GratuityRule> CompanyById(Guid guidCompanyId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var GratuityRuledto = await _SD_NemoDbContext.GratuityRules.FindAsync(guidCompanyId);

            return GratuityRuledto;

        }
        public async Task<GratuityRule> CompanyUpdate(GratuityRule gratuityRule)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(gratuityRule).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return gratuityRule;
        }

        public async Task<bool> DeleteCompany(Guid guidCompanyId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var GratuityRuleToDelet = await _SD_NemoDbContext.GratuityRules.FirstOrDefaultAsync(x => x.Id == guidCompanyId);
            var result = _SD_NemoDbContext.GratuityRules.Remove(GratuityRuleToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;


        }
    }
}
