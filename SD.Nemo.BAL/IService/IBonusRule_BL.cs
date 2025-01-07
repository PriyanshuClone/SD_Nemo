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

        List<BonusRuleResponseDto> BonusRuleList();

        Task<BonusRuleResponseDto> BonusRuleById(Guid guidBonusRuleId);
        List<BonusRuleResponseDto> BonusRuleCommanById(Guid guidBonusRuleId);


        Task<BonusRuleResponse> BonusRuleUpdate(BonusRuleDto UserForEsiruleDto);

        Task<bool> DeleteBonusRule(Guid guidBonusRuleId);


    }
}
