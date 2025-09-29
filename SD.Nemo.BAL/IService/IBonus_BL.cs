using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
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

        List<EmployeeEligibiltyDetailReponseDto> BonusEmployeeEligibiltyList(Guid BranchID, Guid FinancialYearID);
        Task<List<BonusCalculationDto>> BonusCalculationDetailOFEmployee(Guid employeeEligibilityDetailId);

        Task<EmployeeEligibiltyDetailReponseDto> BonusEmployeeEligibiltyById(Guid BonusEligibiltyDetailId);

        Task<BonusRuleResponse> BonusEmployeeEligibiltyUpdate(EmployeeEligibiltyDetailDto UserForEmployeeEligibiltyDetailDto);

        Task<bool> DeleteBonusEmployeeEligibilty(Guid BonusEligibiltyDetailId);



        Task<List<EmployeeBonusEligibiltyRequestDto>> GetEmployeeDetails(Guid BonusParameterId, Guid financialYearId, Guid companyBranchId, int startYear, int startMonth, int endYear, int endMonth);


        //BONUS CALCULATION...........................X....................X............................X.......................X...........................X........................X

        Task<BonusRuleResponse> CreateBonusEmployeeEligibiltyBulk(List<EmployeeEligibiltyDetailDto> UserForEmployeeEligibiltyDetailDto);

        List<YearMonthDto> GetFormattedYearMonthRange(Guid financialYearId);

        //  Task<List<EmployeeSalaryDto>> GetFormattedYearMonthRangeAsync(Guid financialYearId);


        Task<List<FixedSalaryResponseDto>> GetEmployeeDetailFixedSalaryAsync(Guid employeeId, int year, int month);

        //   List<EmployeeEligibiltyDetailDto> EmployeeEligibiltyByFinancialYearId(Guid financialYearId);


        Task<List<FixedSalaryResponseDto>> GetEmployeeDetaildynamicSalaryAsync(Guid employeeId, int year, int month);




        // Bonus FreeeZing ---------------------------------------------------------------------------------------------------

        Task<object> GetBonusPayHeadByBranchAsync(Guid branchId);

        Task<List<object>> GetMonthPairsByFinancialYearAsync(Guid utilityFinancialYearId);

        Task<BonusRuleResponse> CreateBonusFreezing(BonusFreezingDto UserForBonusParameterDtoDto);

        List<BonusFreezingDto> BonusFreezingList();

        Task<BonusFreezingDto> BonusFreezingById(Guid bonuFreezingID);

        Task<BonusRuleResponse> BonusFreezingUpdate(BonusFreezingDto UserForBonusParameterDtoDto);

        Task<bool> DeleteBonusFreezing(Guid bonuFreezingID);

        List<DepartmentBonusReportDto> GetDepartmentBonusReport();


        //bonusDisbursment-----------------x----------------------x------------------------x---------------------x-----------------------------x----------------------------x-----------------x
        Task<List<object>> GetBonusFreezingsByBranchAndYearAsync(Guid branchId, Guid financialYearId);

        Task<BonusRuleResponse> CreateBonusDisbursement(BonusDisbursementDto UserForBonusDisbursementDto);

        List<BonusDisbursementFieldResponseDto> BonusDisbursementList();

        Task<BonusDisbursementFieldResponseDto> BonusDisbursementById(Guid BonusDisbursementId);

        Task<BonusRuleResponse> BonusDisbursementUpdate(BonusDisbursementDto UserForBonusDisbursementDto);

        Task<bool> DeleteBonusDisbursement(Guid BonusDisbursementId);


        Task<List<EmployeeBonusDisbursementDto>> GetDisbursementDataAsync(string disbursementMonth, Guid utilityFinancialYearId , Guid BranchID);

        Task<List<BonusReportResponseDto>> GetBonusReport(Guid financialYearId, Guid branchId);
        Task<List<EmployeeBonusReportDto>> GetEmployeeBonusReport(
    Guid financialYearId, Guid branchId, Guid? departmentId, Guid? designationId);

    }
}
