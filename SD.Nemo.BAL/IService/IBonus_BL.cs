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






        //Employee Eligible For Bonus.....................x..........................x................................x...............................x

        Task<BonusRuleResponse> CreateBonusEmployeeEligibilty(EmployeeEligibiltyDetailDto UserForEmployeeEligibiltyDetailDto);

        List<EmployeeEligibiltyDetailDto> BonusEmployeeEligibiltyList();

        Task<EmployeeEligibiltyDetailDto> BonusEmployeeEligibiltyById(Guid BonusEligibiltyDetailId);

        Task<BonusRuleResponse> BonusEmployeeEligibiltyUpdate(EmployeeEligibiltyDetailDto UserForEmployeeEligibiltyDetailDto);

        Task<bool> DeleteBonusEmployeeEligibilty(Guid BonusEligibiltyDetailId);


        List<EmployeeBonusEligibiltyRequestDto> GetBonusEmployeeEligibiltyList();

        Task<List<EmployeeBonusEligibiltyRequestDto>> GetEmployeeDetails( Guid financialYearId, Guid companyBranchId, int startYear, int startMonth, int endYear, int endMonth);


    }
}
