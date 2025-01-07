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
    public class BonusRule_DL : IBonusRule_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public BonusRule_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<BonusRule> CreateBonusRule(BonusRule employeeGratuity)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeGratuity);
            _SD_NemoDbContext.SaveChanges();
            return employeeGratuity;
        }

        public List<BonusRule> BonusRuleList()
        {
            var result = _SD_NemoDbContext;
            return result.BonusRules
                //.Include(B => B.CompanyBranch)
                //.Include(D => D.Designation).Include(d => d.Department)
                //.Include(w => w.MinimumWagesCategory)
                .ToList();
        }


        public async Task<BonusRule> BonusRuleById(Guid guidBonusRuleId)
        {

            var bonusRule = await _SD_NemoDbContext.BonusRules
                //.Include(B => B.CompanyBranch)
                //.Include(D => D.Designation).Include(d => d.Department)
                //.Include(w => w.MinimumWagesCategory)
            .FirstOrDefaultAsync(x => x.Id == guidBonusRuleId);
            return bonusRule;

        }



        public List<BonusRule> BonusRuleCommanById(Guid guidBonusRuleId)
        {

            return _SD_NemoDbContext.BonusRules.Where(x => x.Id == guidBonusRuleId)
                 .AsNoTracking()
                   .Include(B => B.CompanyBranch)
                .Include(D => D.Designation).Include(d => d.Department)
                .Include(w => w.MinimumWagesCategory)
                .ToList();

        }

        public async Task<BonusRule> BonusRuleUpdate(BonusRule bonusRule)
        {
            _SD_NemoDbContext.Entry(bonusRule).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return bonusRule;
        }

        public async Task<bool> DeleteBonusRule(Guid guidBonusRuleId)
        {
            var bonusRuleToDelet = await _SD_NemoDbContext.BonusRules.FirstOrDefaultAsync(x => x.Id == guidBonusRuleId);
            var result = _SD_NemoDbContext.BonusRules.Remove(bonusRuleToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
