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


        //Bonus Parameter......................x..........................x................................x...............................x

        public async Task<BonusRuleResponse> CreateBonusRuleRate(BonusRuleRateDto obj_BonusRuleRateDto)
        {
            var bonusRule = _mapper.Map<BonusRuleRate>(obj_BonusRuleRateDto);
            var result = await _Bonus_DL.CreateBonusRuleRate(bonusRule);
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

        public List<BonusRuleRateDto> BonusRuleRateList()
        {
            List<BonusRuleRate> BonusRulefromdb = _Bonus_DL.BonusRuleRateList();
            List<BonusRuleRateDto> bonusRuleRateDtos = _mapper.Map<List<BonusRuleRateDto>>(BonusRulefromdb);
            return bonusRuleRateDtos;
        }

        public async Task<BonusRuleRateDto> BonusRuleRateById(Guid guidBonusRuleRateId)
        {
            var bonusRuleDto = await _Bonus_DL.BonusRuleRateById(guidBonusRuleRateId);
            BonusRuleRateDto bonusRuleRateDto = _mapper.Map<BonusRuleRateDto>(bonusRuleDto);
            return bonusRuleRateDto;
        }

        public async Task<BonusRuleResponse> BonusRuleRateUpdate(BonusRuleRateDto bonusRuleRateDto)
        {
            BonusRuleRate bonusRuleRate = _mapper.Map<BonusRuleRate>(bonusRuleRateDto);

            var result = await _Bonus_DL.BonusRuleRateUpdate(bonusRuleRate);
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

        public async Task<bool> DeleteBonusRuleRate(Guid guidBonusRuleRateId)
        {
            var BonusToDelet = await _Bonus_DL.DeleteBonusRuleRate(guidBonusRuleRateId);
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


        public List<EmployeeBonusEligibiltyRequestDto> GetBonusEmployeeEligibiltyList(string startYear, string endYear)
        {
            List<EmployeeBasicDetail> employeeBasicDetails = _Bonus_DL.GetBonusEmployeeEligibiltyList(startYear, endYear);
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
