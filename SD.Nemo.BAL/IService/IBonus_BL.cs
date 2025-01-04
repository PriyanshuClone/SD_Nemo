using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IBonus_BL
    {
        Task<BonusRuleResponse> CreateBonusParameter(BonusParameterDto UserForBonusParameterDtoDto);

        List<BonusParameterFieldDto> BonusParameterList();

        Task<BonusParameterFieldDto> BonusParameterById(Guid guidBonusParameterId);

        Task<BonusRuleResponse> BonusParameterUpdate(BonusParameterDto UserForBonusParameterDtoDto);

        Task<bool> DeleteBonusParameter(Guid guidBonusParameterId);



        //Bonus Parameter......................x..........................x................................x...............................x

        Task<BonusRuleResponse> CreateBonusRuleRate(BonusRuleRateDto UserForBonusRuleRateDto);

        List<BonusRuleRateDto> BonusRuleRateList();

        Task<BonusRuleRateDto> BonusRuleRateById(Guid guidBonusRuleRateId);

        Task<BonusRuleResponse> BonusRuleRateUpdate(BonusRuleRateDto UserForBonusRuleRateDto);

        Task<bool> DeleteBonusRuleRate(Guid guidBonusRuleRateId);



        //Employee Eligible For Bonus.....................x..........................x................................x...............................x

        //Task<BonusRuleResponse> CreateBonusEmployeeEligibilty(BonusRuleRateDto UserForBonusRuleRateDto);

        //List<BonusRuleRateDto> BonusEmployeeEligibiltyList();

        //Task<BonusRuleRateDto> BonusEmployeeEligibiltyById(Guid guidBonusRuleRateId);

        //Task<BonusRuleResponse> BonusEmployeeEligibiltyUpdate(BonusRuleRateDto UserForBonusRuleRateDto);

        //Task<bool> DeleteBonusEmployeeEligibilty(Guid guidBonusRuleRateId);



    }
}
