using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SD.Nemo.DAL.Repositories.Bonus_DL;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IBonus_DL
    {
        Task<BonusParameter> CreateBonusParameter(BonusParameter bonusParameter);
        List<BonusParameter> BonusParameterList();
        Task<BonusParameter> BonusParameterById(Guid guidBonusParameterId);

        Task<BonusParameter> BonusParameterUpdate(BonusParameter bonusParameter);

        Task<bool> DeleteBonusParameter(Guid guidBonusParameterId);





        //Bonus Employee Eligible......................x..........................x................................x...............................x


        Task<EmployeeEligibiltyDetail> CreateBonusEmployeeEligibilty(EmployeeEligibiltyDetail bonusRuleRate);
        List<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyList(Guid BranchID, Guid FinancialYearID);
        Task<List<BonusCalculation>> BonusCalculationDetailOFEmployee(Guid employeeEligibilityDetailId);

        Task<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyById(Guid BonusEligibiltyDetailId);

        Task<EmployeeEligibiltyDetail> BonusEmployeeEligibiltyUpdate(EmployeeEligibiltyDetail bonusRuleRate);

        Task<bool> DeleteBonusEmployeeEligibilty(Guid BonusEligibiltyDetailId);

        Task<PayHead> GetBonusPayHeadByBranchAsync(Guid companyBranchId, string payHeadName);
        Task<List<EmployeeDetailsResponseModelDto>> GetEmployeeDetails(Guid companyBranchId, int startYear, int startMonth, int? endYear, int? endMonth);
        Task<BonusFreezing?> GetLatestBonusFreezingByFinancialYearAsync(
   Guid companyBranchId,
   Guid financialYearId,
   int financialYearStartMonth,
   int financialYearEndMonth);

        Task<BonusPeriodResult> GetBonusPeriodCalculationAsync(
      string category,
      string? lastMonth,
      int financialStartYear,
      int financialStartMonth,
      int financialEndYear,
      int financialEndMonth);

        List<BonusRule> BonusRuleList(Guid companyBranchId);


        //BONUS CALCULATION...........................X....................X............................X.......................X...........................X........................X

        Task<List<EmployeeEligibiltyDetail>> CreateBonusEmployeeEligibiltyBulk(List<EmployeeEligibiltyDetail> bonusRuleRate);
        Task AddBonusCalculationAsync(BonusCalculation bonusCalculation);


        UtilityFinancialYear GetFinancialYearById(Guid financialYearId);
        List<(int Year, int Month)> GetYearMonthRange(string startingYearMonth, string endingYearMonth);

        Task<List<FixedSalaryResponseModelDto>> GetEmployeeDetailFixedSalary(Guid employeeId, int year, int month);

        List<EmployeeEligibiltyDetail> EmployeeEligibiltyByFinancialYearId(Guid financialYearId, string startMonth, string endMonth);
        Task<List<FixedSalaryResponseModelDto>> GetEmployeeDetailDynamicSalary(Guid employeeId, int year, int month);

        Task<MinimumWages> MinimumwagesAmountByStateAndCategory(Guid? LocationId , Guid? MinimumWagesCategoryId);




        //Bonus Freezing ------------------------------------------------------------------------------------

        Task<List<object>> GetDistinctMonthPairsByFinancialYearAsync(Guid utilityFinancialYearId);
        Task<BonusFreezing> CreateBonusFreezing(BonusFreezing bonusParameter);
        List<BonusFreezing> BonusFreezingList();
        Task<BonusFreezing> BonusFreezingById(Guid bonuFreezingID);

        Task<BonusFreezing> BonusFreezingUpdate(BonusFreezing bonusParameter);

        Task<bool> DeleteBonusFreezing(Guid bonuFreezingID);


        List<DepartmentBonusReportDto> GetDepartmentBonusReport();


        //BonusDisburment --------------------x---------------------------------x------------------------------x-----------------------------x-------------------------------------------x

        Task<List<object>> GetBonusFreezingsByBranchAndYearAsync(Guid branchId, Guid financialYearId);
        Task<BonusDisbursement> CreateBonusDisbursement(BonusDisbursement bonusDisbursement);
        List<BonusDisbursement> BonusDisbursementList();
        Task<BonusDisbursement> BonusDisbursementById(Guid BonusDisbursementId);

        Task<BonusDisbursement> BonusDisbursementUpdate(BonusDisbursement bonusDisbursement);

        Task<bool> DeleteBonusDisbursement(Guid BonusDisbursementId);

        Task<decimal?> GetTotalBonusCalculationValueByEligibilityIdAsync(Guid employeeEligibilityDetailId);

        Task AddEmployeeBonusDisbursmenDetail(EmployeeBonusDisbursmentDetail bonusCalculation);

        Task InsertBonusDisbursementPartsAsync(List<EmployeeBonusDisbursmentPartAmount> entries);

        Task<List<EmployeeBonusDisbursementDto>> GetFromDisbursementDetails(string disbursementMonth, Guid utilityFinancialYearId);
        Task<List<EmployeeBonusDisbursementDto>> GetFromPartAmounts(string disbursementMonth, Guid utilityFinancialYearId);


        Task<List<BonusReportResponseDto>> GetBonusReport(Guid financialYearId, Guid branchId);
        Task<List<EmployeeBonusReportDto>> GetEmployeeBonusReport(
    Guid financialYearId, Guid branchId, Guid? departmentId, Guid? designationId);

    }
}
