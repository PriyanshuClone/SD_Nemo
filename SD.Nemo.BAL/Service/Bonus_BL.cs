using AutoMapper;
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

        public async Task<List<EmployeeBonusEligibiltyRequestDto>> GetEmployeeDetails(Guid financialYearId, Guid companyBranchId, int startYear, int startMonth, int endYear, int endMonth)
        {
            // Retrieve data from the repository
            var employeeEligibleDtos = await _Bonus_DL.GetEmployeeDetails(companyBranchId, startYear, startMonth, endYear, endMonth);
            var bonusRuleDtos = _Bonus_DL.BonusRuleList(companyBranchId);
            var bonusParameterDto = await _Bonus_DL.BonusParameterById(financialYearId);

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
                    BonusRuleLimit = bonusRuleLimit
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





    }
}
