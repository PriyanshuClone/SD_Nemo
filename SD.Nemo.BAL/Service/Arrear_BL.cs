using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Arrear_BL : IArrear_BL
    {
        private readonly IArrear_DL _Arrear_DL;
        private readonly IMapper _mapper;


        public Arrear_BL(IArrear_DL Arrear_DL, IMapper mapper)
        {
            _Arrear_DL = Arrear_DL;
            _mapper = mapper;
        }

        public async Task<ArrearMasterResponseDto> CreateArrearMaster(ArrearMasterDto obj_ArrearMaster)
        {
            var Arrear = _mapper.Map<ArrearMaster>(obj_ArrearMaster);
            var result = await _Arrear_DL.CreateArrearMaster(Arrear);
            ArrearMasterResponseDto arrearMasterResponseDto = new ArrearMasterResponseDto();
            if (result != null)
            {
                arrearMasterResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                arrearMasterResponseDto.Errors = new List<string>();
            }
            return arrearMasterResponseDto;

        }

        public List<ArrearMasterDto> ArrearMasterList()
        {
            List<ArrearMaster> Arrearfromdb = _Arrear_DL.ArrearMasterList();
            List<ArrearMasterDto> arrearMasterDtos = _mapper.Map<List<ArrearMasterDto>>(Arrearfromdb);
            return arrearMasterDtos;
        }

        public async Task<ArrearMasterDto> ArrearMasterById(Guid guidBonusRuleId)
        {
            var Arrearfromdb = await _Arrear_DL.ArrearMasterById(guidBonusRuleId);
            ArrearMasterDto arrearMasterDtos = _mapper.Map<ArrearMasterDto>(Arrearfromdb);
            return arrearMasterDtos;
        }



        public async Task<ArrearMasterResponseDto> ArrearMasterUpdate(ArrearMasterDto arrearMasterDto)
        {
            ArrearMaster arrearMaster = _mapper.Map<ArrearMaster>(arrearMasterDto);

            var result = await _Arrear_DL.ArrearMasterUpdate(arrearMaster);
            ArrearMasterResponseDto arrearMasterResponseDto = new ArrearMasterResponseDto();
            if (result != null)
            {
                arrearMasterResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                arrearMasterResponseDto.Errors = new List<string>();
            }
            return arrearMasterResponseDto;
        }

        public async Task<bool> DeleteArrearMaster(Guid guidBonusRuleId)
        {
            var ArrearToDelet = await _Arrear_DL.DeleteArrearMaster(guidBonusRuleId);
            return ArrearToDelet != null;
        }



        //public async Task<List<EmployeeCtc>> GetFilteredEmployeeCtcs(int fromMonth, int fromYear, int toMonth, int toYear)
        //{
        //    var fromDate = new DateTime(fromYear, fromMonth, 1);
        //    var toDate = new DateTime(toYear, toMonth, DateTime.DaysInMonth(toYear, toMonth));

        //    return await _Arrear_DL.GetFilteredEmployeeCtcs(fromDate, toDate);
        //}

        public async Task<List<EmployeeCtcMonthListResponse>> GetEmployeeCtcMonthList(int fromMonth, int fromYear, int toMonth, int toYear)
        {
            var fromDate = new DateTime(fromYear, fromMonth, 1);
            var toDate = new DateTime(toYear, toMonth, DateTime.DaysInMonth(toYear, toMonth));

            var ctcList = await _Arrear_DL.GetFilteredEmployeeCtcs(fromDate, toDate);

            var response = ctcList.Select(ctc =>
            {
                var monthList = new List<DateTime>();
                var current = new DateTime(ctc.EffectiveDate.Year, ctc.EffectiveDate.Month, 1);
                var end = new DateTime(ctc.CreatedDate.Year, ctc.CreatedDate.Month, 1);

                while (current <= end)
                {
                    monthList.Add(current);
                    current = current.AddMonths(1);
                }

                return new EmployeeCtcMonthListResponse
                {
                    EmployeeId = ctc.EmployeeId,
                    EmployeeCode = ctc.EmployeeBasicDetail.EmployeeCode,
                    EmployeeFirstName = ctc.EmployeeBasicDetail.EmployeeFirstName,
                    EmployeeLastName = ctc.EmployeeBasicDetail.EmployeeLastName,
                    DepartmentName = ctc.EmployeeBasicDetail.Department.DepartmentName,


                    EmployeeCtcId = ctc.EmployeeCtcId,
                    MonthStartDates = monthList
                };
            }).ToList();

            return response;
        }




        public async Task<List<EmployeeDataResponseDto>> GetEmployeeFullDetails(List<EmployeeRequestDto> employeeRequests)
        {
            return await _Arrear_DL.GetEmployeeFullDetails(employeeRequests);
        }

        public async Task AddBulkEmployeeArrearsAsync(BulkEmployeeArrearDto bulkDto)
        {
            var arrears = _mapper.Map<List<EmployeeArrear>>(bulkDto.EmployeeArrears);

            foreach (var arrear in arrears)
            {
                foreach (var detail in arrear.EmployeeArrearDetails)
                {
                    detail.EmployeeArrearId = arrear.EmployeeArrearId; // Link detail with parent
                }
            }

            await _Arrear_DL.AddBulkEmployeeArrearsAsync(arrears);
        }



        public async Task<List<EmployeeArrearResponseDto>> GetEmployeeArrearsAsync(
    Guid? branchId,
    Guid? departmentId,
    Guid? designationId,
    Guid? financialYearId,
    Guid? arrearMasterId,
    DateTime? fromDate,
    DateTime? toDate)
        {
            var arrears = await _Arrear_DL.GetEmployeeArrearsAsync(
                branchId, departmentId, designationId,
                financialYearId, arrearMasterId,
                fromDate, toDate);

            return _mapper.Map<List<EmployeeArrearResponseDto>>(arrears);
        }



    }
}
