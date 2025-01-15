using AutoMapper;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Primitives;
using Org.BouncyCastle.Utilities;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Bonus_BL : IBonus_BL
    {
        private readonly IBonus_DL _Bonus_DL;
        private readonly IMapper _mapper;


        public Bonus_BL(IBonus_DL Bonus_DL, IMapper mapper)
        {
            _Bonus_DL = Bonus_DL;
            _mapper = mapper;
        }

        public async Task<BonusRuleResponse> CreateBonusParameter(BonusParameterDto obj_BonusDto)
        {
            var bonusRule = _mapper.Map<BonusParameter>(obj_BonusDto);
            var result = await _Bonus_DL.CreateBonusParameter(bonusRule);
            BonusRuleResponse bonusRuleResponse = new BonusRuleResponse();
            if (result != null)
            {
                bonusRuleResponse.IsSuccessfulBonusRule = true;
            }
            else
            {
                bonusRuleResponse.Errors = new List<string>();
            }
            return bonusRuleResponse;

        }

        public List<BonusParameterFieldDto> BonusParameterList()
        {
            List<BonusParameter> BonusRulefromdb = _Bonus_DL.BonusParameterList();
            List<BonusParameterFieldDto> bonusParameterDtos = _mapper.Map<List<BonusParameterFieldDto>>(BonusRulefromdb);
            return bonusParameterDtos;
        }

        public async Task<BonusParameterFieldDto> BonusParameterById(Guid guidBonusParameterId)
        {
            var bonusRuleDto = await _Bonus_DL.BonusParameterById(guidBonusParameterId);
            BonusParameterFieldDto bonusParameterDto = _mapper.Map<BonusParameterFieldDto>(bonusRuleDto);
            return bonusParameterDto;
        }

        public async Task<BonusRuleResponse> BonusParameterUpdate(BonusParameterDto bonusRuleDto)
        {
            BonusParameter bonusRule = _mapper.Map<BonusParameter>(bonusRuleDto);

            var result = await _Bonus_DL.BonusParameterUpdate(bonusRule);
            BonusRuleResponse bonusRuleResponse = new BonusRuleResponse();
            if (result != null)
            {
                bonusRuleResponse.IsSuccessfulBonusRule = true;
            }
            else
            {
                bonusRuleResponse.Errors = new List<string>();
            }
            return bonusRuleResponse;
        }

        public async Task<bool> DeleteBonusParameter(Guid guidBonusParameterId)
        {
            var BonusToDelet = await _Bonus_DL.DeleteBonusParameter(guidBonusParameterId);
            return BonusToDelet != null;
        }






        //Bonus EmployeeEligible......................x..........................x................................x...............................x

        public async Task<BonusRuleResponse> CreateBonusEmployeeEligibilty(EmployeeEligibiltyDetailDto obj_EmployeeEligibiltyDetailDto)
        {
            var employeeEligibiltyDetail = _mapper.Map<EmployeeEligibiltyDetail>(obj_EmployeeEligibiltyDetailDto);
            var result = await _Bonus_DL.CreateBonusEmployeeEligibilty(employeeEligibiltyDetail);
            BonusRuleResponse bonusRuleResponse = new BonusRuleResponse();
            if (result != null)
            {
                bonusRuleResponse.IsSuccessfulBonusRule = true;
            }
            else
            {
                bonusRuleResponse.Errors = new List<string>();
            }
            return bonusRuleResponse;

        }


        //public async Task<List<EmployeeBonusEligibiltyRequestDto>> GetEmployeeDetails(Guid companyBranchId, int startYear, int startMonth, int endYear, int endMonth)
        //{
        //    var bonusDto = await _Bonus_DL.GetEmployeeDetails(companyBranchId, startYear, startMonth, endYear, endMonth);
        //List<BonusRule> bonusRuleDto = _Bonus_DL.BonusRuleList(companyBranchId);

        //List<EmployeeBonusEligibiltyRequestDto> employeeBonusEligibiltyRequests = _mapper.Map<List<EmployeeBonusEligibiltyRequestDto>>(bonusDto);

        //    return employeeBonusEligibiltyRequests;
        //}

        //best Code ------------------------------------------------------------------------------------------
        //public async Task<List<EmployeeBonusEligibiltyRequestDto>> GetEmployeeDetails(Guid FinanciaYearID, Guid companyBranchId, int startYear, int startMonth, int endYear, int endMonth)
        //{
        //    var employeeEligibleDtos = await _Bonus_DL.GetEmployeeDetails(companyBranchId, startYear, startMonth, endYear, endMonth);
        //    var bonusRuleDtos = _Bonus_DL.BonusRuleList(companyBranchId);
        //    var bonusParameterDto = await _Bonus_DL.BonusParameterById(FinanciaYearID);

        //    foreach (var employee in employeeEligibleDtos)
        //    {
        //        // Check if the CompanyBranchID matches
        //        var matchingBonusRules = bonusRuleDtos
        //            .Where(br => br.CompanyBranchID != null && br.CompanyBranchID == employee.CompanyBranchID)
        //            .ToList();

        //        foreach (var bonusRule in matchingBonusRules)
        //        {
        //            // Check DepartmentId match
        //            if (bonusRule.DepartmentId != null && bonusRule.DepartmentId == employee.DepartmentId)
        //            {
        //                employee.BonusRuleLimit = bonusRule.BonusRuleLimit;
        //                continue;
        //            }

        //            // Check DesignationId match
        //            if (bonusRule.DesignationId != null && bonusRule.DesignationId == employee.DesignationId)
        //            {
        //                employee.BonusRuleLimit = bonusRule.BonusRuleLimit;
        //                continue;
        //            }

        //            // Check MinimumWagesCategoryId match
        //            if (bonusRule.MinimumWagesCategoryId != null)
        //            {
        //                employee.BonusRuleLimit = bonusRule.BonusRuleLimit;
        //                continue;
        //            }
        //        }

        //        // If no matching bonus rule, check bonusParameterDto
        //        if (bonusParameterDto != null)
        //        {
        //            employee.BonusRuleLimit = bonusParameterDto.MaximumBonusPercentage;
        //        }
        //    }

        //    return _mapper.Map<List<EmployeeBonusEligibiltyRequestDto>>(employeeEligibleDtos);
        //}
        //best Code end -------------------------------------------------------------------------------------------------------

        public async Task<List<EmployeeBonusEligibiltyRequestDto>> GetEmployeeDetails(Guid BonusParameterId, Guid financialYearId, Guid companyBranchId, int startYear, int startMonth, int endYear, int endMonth)
        {
            // Retrieve data from the repository
            var employeeEligibleDtos = await _Bonus_DL.GetEmployeeDetails(companyBranchId, startYear, startMonth, endYear, endMonth);
            var bonusRuleDtos = _Bonus_DL.BonusRuleList(companyBranchId);
            var bonusParameterDto = await _Bonus_DL.BonusParameterById(BonusParameterId);

            // Map and apply logic to calculate BonusRuleLimit
            var result = employeeEligibleDtos.Select(employee =>
            {
                // Find matching bonus rules
                var matchingBonusRule = bonusRuleDtos.FirstOrDefault(br =>
                    (br.CompanyBranchID == employee.CompanyBranchID) &&
                    ((br.DepartmentId != null && br.DepartmentId == employee.DepartmentId) ||
                     (br.DesignationId != null && br.DesignationId == employee.DesignationId) ||
                     (br.MinimumWagesCategoryId != null))
                );
                if (matchingBonusRule == null)
                {
                    matchingBonusRule = bonusRuleDtos.FirstOrDefault(br =>
                        br.CompanyBranchID == employee.CompanyBranchID &&
                        br.DepartmentId == null &&
                        br.DesignationId == null &&
                        br.MinimumWagesCategoryId == null
                    );
                }

                // Set BonusRuleLimit based on matching bonus rule or default to MaximumBonusPercentage
                var bonusRuleLimit = matchingBonusRule?.BonusRuleLimit ?? bonusParameterDto?.MaximumBonusPercentage ?? 0;
                var BonusRuleId = matchingBonusRule.Id;


                // Map to EmployeeBonusEligibiltyRequestDto
                return new EmployeeBonusEligibiltyRequestDto
                {
                    EmployeeId = employee.EmployeeId,
                    EmployeeCode = employee.EmployeeCode,
                    EmployeeName = employee.EmployeeName,
                    DepartmentName = employee.DepartmentName,
                    DesignationName = employee.DesignationName,
                    TotalAttendanceDays = employee.TotalAttendanceDays,
                    FixedSalary = employee.FixedSalary,
                    BonusRuleLimit = bonusRuleLimit,
                    BonusRuleId = BonusRuleId

                };
            }).ToList();

            return result;
        }







        public List<EmployeeBonusEligibiltyRequestDto> GetBonusEmployeeEligibiltyList()
        {
            List<EmployeeBasicDetail> employeeBasicDetails = _Bonus_DL.GetBonusEmployeeEligibiltyList();

            List<EmployeeBonusEligibiltyRequestDto> employeeBonusEligibiltyRequests = _mapper.Map<List<EmployeeBonusEligibiltyRequestDto>>(employeeBasicDetails);
            return employeeBonusEligibiltyRequests;
        }


        public List<EmployeeEligibiltyDetailDto> BonusEmployeeEligibiltyList()
        {
            List<EmployeeEligibiltyDetail> Bonusfromdb = _Bonus_DL.BonusEmployeeEligibiltyList();
            List<EmployeeEligibiltyDetailDto> employeeEligibiltyDetailDtos = _mapper.Map<List<EmployeeEligibiltyDetailDto>>(Bonusfromdb);
            return employeeEligibiltyDetailDtos;
        }

        public async Task<EmployeeEligibiltyDetailDto> BonusEmployeeEligibiltyById(Guid BonusEligibiltyDetailId)
        {
            var bonusDto = await _Bonus_DL.BonusEmployeeEligibiltyById(BonusEligibiltyDetailId);
            EmployeeEligibiltyDetailDto employeeEligibiltyDetailDto = _mapper.Map<EmployeeEligibiltyDetailDto>(bonusDto);
            return employeeEligibiltyDetailDto;
        }

        public async Task<BonusRuleResponse> BonusEmployeeEligibiltyUpdate(EmployeeEligibiltyDetailDto employeeEligibiltyDetailDto)
        {
            EmployeeEligibiltyDetail employeeEligibiltyDetail = _mapper.Map<EmployeeEligibiltyDetail>(employeeEligibiltyDetailDto);

            var result = await _Bonus_DL.BonusEmployeeEligibiltyUpdate(employeeEligibiltyDetail);
            BonusRuleResponse bonusRuleResponse = new BonusRuleResponse();
            if (result != null)
            {
                bonusRuleResponse.IsSuccessfulBonusRule = true;
            }
            else
            {
                bonusRuleResponse.Errors = new List<string>();
            }
            return bonusRuleResponse;
        }

        public async Task<bool> DeleteBonusEmployeeEligibilty(Guid BonusEligibiltyDetailId)
        {
            var BonusToDelet = await _Bonus_DL.DeleteBonusEmployeeEligibilty(BonusEligibiltyDetailId);
            return BonusToDelet != null;
        }


        //BONUS CALCULATION...........................X....................X............................X.......................X...........................X........................X


        public async Task<BonusRuleResponse> CreateBonusEmployeeEligibiltyBulk(List<EmployeeEligibiltyDetailDto> employeeEligibiltyDetailDtos)
        {
            var employeeEligibiltyDetails = _mapper.Map<List<EmployeeEligibiltyDetail>>(employeeEligibiltyDetailDtos);
            var result = await _Bonus_DL.CreateBonusEmployeeEligibiltyBulk(employeeEligibiltyDetails);

            //calculation code --------------------------------------------------------------------------------------------------------------------
            foreach (var data in employeeEligibiltyDetails)
            {

                var EmployeeeligibleData = _Bonus_DL.EmployeeEligibiltyByFinancialYearId(data.UtilityFinancialYearId);
                if (EmployeeeligibleData != null)
                {

                    foreach (var dataEmployee in EmployeeeligibleData)
                    {

                        if (dataEmployee != null)
                        {

                            var financialYear = _Bonus_DL.GetFinancialYearById(data.UtilityFinancialYearId);

                            if (financialYear == null)
                            {
                                throw new KeyNotFoundException($"FinancialYear with ID {data.UtilityFinancialYearId} not found.");
                            }

                            // Calculate the year-month range
                            var yearMonthRange = _Bonus_DL.GetYearMonthRange(
                                financialYear.FinancialYearStarts,
                                financialYear.FinancialYearEnds
                            );


                            foreach (var ym in yearMonthRange)
                            {
                                // Retrieve Fixed salry employee details for each year and month
                                var employeefixedsaalry = await _Bonus_DL.GetEmployeeDetailFixedSalary(dataEmployee.EmployeeId, ym.Year, ym.Month);
                                // Add retrieved data to the result list
                                if (employeefixedsaalry != null)
                                {
                                    foreach (var fixedsalry in employeefixedsaalry)
                                    {

                                        if (fixedsalry.FixedBasicValue <= dataEmployee.BonusRule.BonusParameter.EligbiltyMaxSalaryLimit)
                                        {

                                            var employeedynamicSalry = await _Bonus_DL.GetEmployeeDetailDynamicSalary(dataEmployee.EmployeeId, ym.Year, ym.Month);

                                            foreach( var dynamicsalary  in employeedynamicSalry)
                                            {

                                                foreach ( var locationid in dynamicsalary.CompanyBranchs.BranchAddressDetails)
                                                {

                                                    var MinimumWageAmount = await _Bonus_DL.MinimumwagesAmountByStateAndCategory(locationid.StateId);

                                                    decimal maximumWageCeiling = Math.Max(Convert.ToDecimal(MinimumWageAmount.MinWages), Convert.ToDecimal(dataEmployee.BonusRule.BonusParameter.BonusCalculationCelling));

                                                    //// Step 2: Compare maximum wage ceiling and every month's basic, and take the minimum
                                                    decimal bonusWage = Math.Min(maximumWageCeiling, dynamicsalary.FixedBasicValue);

                                                    //// Step 3: Multiply bonus wage and employee eligibility bonus rate
                                                    decimal bonusCalculationValue = (decimal)(bonusWage * (dataEmployee.BonusRatePercentage/100));


                                                    var bonusCalculationDto = new BonusCalculationDto
                                                    {
                                                        BonusCalculationId = Guid.NewGuid(),
                                                        EmployeeEligibiltyDetailId = dataEmployee.EmployeeEligibiltyDetailId,            //Guid.NewGuid(), // Example default value
                                                        Month = new DateTime(ym.Year,ym.Month, 1),
                                                        FixedSalary = fixedsalry.FixedBasicValue, // Example default value
                                                        PaidSalary = dynamicsalary.FixedBasicValue, // Example default value
                                                        MinimumWageAmount = decimal.Parse(MinimumWageAmount.MinWages), // Example default value
                                                        Eligibility = "Eligible", // Example default value
                                                        MaximumWageCelling = maximumWageCeiling, // Will be calculated
                                                        BonusWage = bonusWage, // Will be calculated
                                                        BonusCalculationValue = bonusCalculationValue, // Will be calculated
                                                        Status = 1 // Active status
                                                    };



                                                    var bonusCalculationEntity = _mapper.Map<BonusCalculation>(bonusCalculationDto);


                                                    // Pass the entity to the repository layer
                                                    await _Bonus_DL.AddBonusCalculationAsync(bonusCalculationEntity);



                                                }

                                            }


                                        }

                                    }

                                }
                            }

                        }





                    }

                }


            }


            //calculation code end  --------------------------------------------------------------------------------------------------------------------

            BonusRuleResponse bonusRuleResponse = new BonusRuleResponse();
            if (result != null)
            {
                bonusRuleResponse.IsSuccessfulBonusRule = true;
            }
            else
            {
                bonusRuleResponse.Errors = new List<string> { "Bulk insertion failed." };
            }
            return bonusRuleResponse;
        }

        //GetFormattedYearMonthRange-----------------------------------------------------------------------------------------------------------------------------------------------------------------

        //public List<(int StartYear, int StartMonth)> GetFormattedYearMonthRange(Guid financialYearId)
        //{
        //    // Fetch the financial year details by ID
        //    var financialYear = _Bonus_DL.GetFinancialYearById(financialYearId);

        //    if (financialYear == null)
        //    {
        //        throw new KeyNotFoundException($"FinancialYear with ID {financialYearId} not found.");
        //    }

        //    // Calculate the year-month range
        //    var yearMonthRange = _Bonus_DL.GetYearMonthRange(
        //        financialYear.FinancialYearStarts,
        //        financialYear.FinancialYearEnds
        //    );

        //    // Format the output as "YYYY-MM"
        //    // return yearMonthRange.Select(ym => $"{ym.Year}-{ym.Month:D2}").ToList();
        //    return yearMonthRange.Select(ym => (StartYear: ym.Year, StartMonth: ym.Month)).ToList();

        //}



        public List<YearMonthDto> GetFormattedYearMonthRange(Guid financialYearId)
        {
            // Fetch the financial year details by ID
            var financialYear = _Bonus_DL.GetFinancialYearById(financialYearId);

            if (financialYear == null)
            {
                throw new KeyNotFoundException($"FinancialYear with ID {financialYearId} not found.");
            }

            // Calculate the year-month range
            var yearMonthRange = _Bonus_DL.GetYearMonthRange(
                financialYear.FinancialYearStarts,
                financialYear.FinancialYearEnds
            );

            // Map the year and month into a list of YearMonthDto
            return yearMonthRange
                .Select(ym => new YearMonthDto { StartYear = ym.Year, StartMonth = ym.Month })
                .ToList();
        }


        //GetFormattedYearMonthRange-----------------------------------------------------------------------------------------------------------------------------------------------------------------


        //public async Task<List<EmployeeSalaryDto>> GetFormattedYearMonthRangeAsync(Guid financialYearId)
        //{
        //    // Fetch the financial year details by ID
        //    var financialYear = _Bonus_DL.GetFinancialYearById(financialYearId);

        //    if (financialYear == null)
        //    {
        //        throw new KeyNotFoundException($"FinancialYear with ID {financialYearId} not found.");
        //    }

        //    // Calculate the year-month range
        //    var yearMonthRange = _Bonus_DL.GetYearMonthRange(
        //        financialYear.FinancialYearStarts,
        //        financialYear.FinancialYearEnds
        //    );

        //    var employeeSalaries = new List<EmployeeSalaryDto>();

        //    foreach (var ym in yearMonthRange)
        //    {
        //        // Retrieve employee details for each year and month
        //        var employeeEligibleDtos = await _Bonus_DL.GetEmployeeDetailFixedSalry(ym.Year, ym.Month);

        //        // Add retrieved data to the result list
        //        if (employeeEligibleDtos != null)
        //        {
        //            employeeSalaries.AddRange(employeeEligibleDtos);
        //        }
        //    }

        //    return employeeSalaries;
        //}


        public async Task<List<FixedSalaryResponseDto>> GetEmployeeDetailFixedSalaryAsync(Guid employeeId, int year, int month)
        {
            var employeeBasicDetails = await _Bonus_DL.GetEmployeeDetailFixedSalary(employeeId, year, month);
            List<FixedSalaryResponseDto> fixedSalaryResponseDtos = _mapper.Map<List<FixedSalaryResponseDto>>(employeeBasicDetails);

            return fixedSalaryResponseDtos;


        }





        public List<EmployeeEligibiltyDetailDto> EmployeeEligibiltyByFinancialYearId(Guid financialYearId)
        {
            List<EmployeeEligibiltyDetail> Bonusfromdb = _Bonus_DL.EmployeeEligibiltyByFinancialYearId(financialYearId);
            List<EmployeeEligibiltyDetailDto> employeeEligibiltyDetailDtos = _mapper.Map<List<EmployeeEligibiltyDetailDto>>(Bonusfromdb);
            return employeeEligibiltyDetailDtos;
        }



        public async Task<List<FixedSalaryResponseDto>> GetEmployeeDetaildynamicSalaryAsync(Guid employeeId, int year, int month)
        {
            var employeeBasicDetails = await _Bonus_DL.GetEmployeeDetailDynamicSalary(employeeId, year, month);
            List<FixedSalaryResponseDto> fixedSalaryResponseDtos = _mapper.Map<List<FixedSalaryResponseDto>>(employeeBasicDetails);

            return fixedSalaryResponseDtos;


        }


        public async Task<EmployeeEligibiltyDetailDto> MinimumwagesAmountByStateAndCategory(Guid LocationId)
        {
            var bonusDto = await _Bonus_DL.MinimumwagesAmountByStateAndCategory(LocationId);
            EmployeeEligibiltyDetailDto employeeEligibiltyDetailDto = _mapper.Map<EmployeeEligibiltyDetailDto>(bonusDto);
            return employeeEligibiltyDetailDto;
        }


    }
}
