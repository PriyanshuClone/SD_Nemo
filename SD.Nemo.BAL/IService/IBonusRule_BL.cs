using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IBonusRule_BL
    {

        Task<BonusRuleResponse> CreateBonusRule(BonusRuleDto UserForEsiruleDto);

        List<BonusRuleDto> BonusRuleList();

        Task<BonusRuleDto> BonusRuleById(Guid guidBonusRuleId);

        Task<BonusRuleResponse> BonusRuleUpdate(BonusRuleDto UserForEsiruleDto);

        Task<bool> DeleteBonusRule(Guid guidBonusRuleId);


    }
}
