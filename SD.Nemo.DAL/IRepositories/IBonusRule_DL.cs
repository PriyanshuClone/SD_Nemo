using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IBonusRule_DL
    {

        Task<BonusRule> CreateBonusRule(BonusRule bonusRule);
        List<BonusRule> BonusRuleList();
        Task<BonusRule> BonusRuleById(Guid guidBonusRuleId);
        List<BonusRule> BonusRuleCommanById(Guid guidBonusRuleId);


        Task<BonusRule> BonusRuleUpdate(BonusRule bonusRule);

        Task<bool> DeleteBonusRule(Guid guidBonusRuleId);

    }
}
