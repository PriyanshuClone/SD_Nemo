using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Bonus_DL : IBonus_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Bonus_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<BonusParameter> CreateBonusParameter(BonusParameter bonusParameter)
        {
            var result = await _SD_NemoDbContext.AddAsync(bonusParameter);
            _SD_NemoDbContext.SaveChanges();
            return bonusParameter;
        }

        public List<BonusParameter> BonusParameterList()
        {
            var result = _SD_NemoDbContext;
            return result.BonusParameters.Include(u => u.utilityFinancialYear)
                .ToList();
        }

        public async Task<BonusParameter> BonusParameterById(Guid guidBonusParameterId)
        {

            var bonus = await _SD_NemoDbContext.BonusParameters.Include(u => u.utilityFinancialYear)
                               .FirstOrDefaultAsync(x => x.BonusParameterId == guidBonusParameterId);
            return bonus;

        }
        public async Task<BonusParameter> BonusParameterUpdate(BonusParameter bonusParameter)
        {
            _SD_NemoDbContext.Entry(bonusParameter).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return bonusParameter;
        }

        public async Task<bool> DeleteBonusParameter(Guid guidBonusParameterId)
        {
            var bonusToDelet = await _SD_NemoDbContext.BonusParameters.FirstOrDefaultAsync(x => x.BonusParameterId == guidBonusParameterId);
            var result = _SD_NemoDbContext.BonusParameters.Remove(bonusToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




        //Bonus Parameter......................x..........................x................................x...............................x



        public async Task<BonusRuleRate> CreateBonusRuleRate(BonusRuleRate bonusRuleRate)
        {
            var result = await _SD_NemoDbContext.AddAsync(bonusRuleRate);
            _SD_NemoDbContext.SaveChanges();
            return bonusRuleRate;
        }

        public List<BonusRuleRate> BonusRuleRateList()
        {
            var result = _SD_NemoDbContext;
            return result.BonusRuleRates.ToList();
        }

        public async Task<BonusRuleRate> BonusRuleRateById(Guid guidBonusRuleRateId)
        {

            var bonus = await _SD_NemoDbContext.BonusRuleRates.FindAsync(guidBonusRuleRateId);

            return bonus;

        }
        public async Task<BonusRuleRate> BonusRuleRateUpdate(BonusRuleRate bonusRuleRate)
        {
            _SD_NemoDbContext.Entry(bonusRuleRate).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return bonusRuleRate;
        }

        public async Task<bool> DeleteBonusRuleRate(Guid guidBonusRuleRateId)
        {
            var bonusToDelet = await _SD_NemoDbContext.BonusRuleRates.FirstOrDefaultAsync(x => x.BonusRuleRateId == guidBonusRuleRateId);
            var result = _SD_NemoDbContext.BonusRuleRates.Remove(bonusToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



    }
}
