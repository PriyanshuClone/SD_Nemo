using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IBonus_DL
    {
        Task<BonusParameter> CreateBonusParameter(BonusParameter bonusParameter);
        List<BonusParameter> BonusParameterList();
        Task<BonusParameter> BonusParameterById(Guid guidBonusParameterId);

        Task<BonusParameter> BonusParameterUpdate(BonusParameter bonusParameter);

        Task<bool> DeleteBonusParameter(Guid guidBonusParameterId);

        //Bonus Parameter......................x..........................x................................x...............................x


        Task<BonusRuleRate> CreateBonusRuleRate(BonusRuleRate bonusRuleRate);
        List<BonusRuleRate> BonusRuleRateList();
        Task<BonusRuleRate> BonusRuleRateById(Guid guidBonusRuleRateId);

        Task<BonusRuleRate> BonusRuleRateUpdate(BonusRuleRate bonusRuleRate);

        Task<bool> DeleteBonusRuleRate(Guid guidBonusRuleRateId);



        //Bonus Employee Eligible......................x..........................x................................x...............................x


        Task<EmployeeEligibiltyDetail> CreateBonusEmployeeEligibilty(EmployeeEligibiltyDetail bonusRuleRate);
        List<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyList();
        Task<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyById(Guid BonusEligibiltyDetailId);

        Task<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyUpdate(EmployeeEligibiltyDetail bonusRuleRate);

        Task<bool> DeleteBonusEmployeeEligibilty(Guid BonusEligibiltyDetailId);
        List<EmployeeBasicDetail> GetBonusEmployeeEligibiltyList(string startYear, string endYear);


    }
}
