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

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public GratuityRule_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<GratuityRule> CreateCompany(GratuityRule gratuityRule)
        {
            var result = await _SD_NemoDbContext.AddAsync(gratuityRule);
            _SD_NemoDbContext.SaveChanges();
            return gratuityRule;
        }

        public List<GratuityRule> CompanyList()
        {
            var result = _SD_NemoDbContext;
            return result.GratuityRules.ToList();
        }

        public async Task<GratuityRule> CompanyById(Guid guidCompanyId)
        {

            var GratuityRuledto = await _SD_NemoDbContext.GratuityRules.FindAsync(guidCompanyId);

            return GratuityRuledto;

        }
        public async Task<GratuityRule> CompanyUpdate(GratuityRule gratuityRule)
        {
            _SD_NemoDbContext.Entry(gratuityRule).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return gratuityRule;
        }

        public async Task<bool> DeleteCompany(Guid guidCompanyId)
        {
            var GratuityRuleToDelet = await _SD_NemoDbContext.GratuityRules.FirstOrDefaultAsync(x => x.Id == guidCompanyId);
            var result = _SD_NemoDbContext.GratuityRules.Remove(GratuityRuleToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;


        }
    }
}
