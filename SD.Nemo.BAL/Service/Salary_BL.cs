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
    public class Salary_BL : ISalary_BL
    {
        private readonly ISalary_DL _Salary_DL;
        private readonly IMapper _mapper;


        public Salary_BL(ISalary_DL Salary_DL, IMapper mapper)
        {
            _Salary_DL = Salary_DL;
            _mapper = mapper;
        }

        public List<EmployeeDetailsRequestDto> EmployeeDetails(Guid guidEmployeeId, string EmployeeCode, string AttendanceMonth)
        {
            List<EmployeeBasicDetail> EmployeeDetailsfromdb = _Salary_DL.EmployeeDetails(guidEmployeeId, EmployeeCode, AttendanceMonth);
            List<EmployeeDetailsRequestDto> EmployeeDetailsResponseDtos = _mapper.Map<List<EmployeeDetailsRequestDto>>(EmployeeDetailsfromdb);
            return EmployeeDetailsResponseDtos;
        }

        public async Task<SalaryResponse> CreateSalary(SalaryDto obj_SalaryDto)
        {
            var salary = _mapper.Map<Salary>(obj_SalaryDto);
            var result = await _Salary_DL.CreateSalary(salary);
            SalaryResponse salaryResponse = new SalaryResponse();
            if (result != null)
            {
                salaryResponse.IsSuccessSalaryResponse = true;
            }
            else
            {
                salaryResponse.Errors = new List<string>();
            }
            return salaryResponse;

        }

        public List<SalaryFieldResponseDto> SalaryList()
        {
            List<Salary> Salaryfromdb = _Salary_DL.SalaryList();
            List<SalaryFieldResponseDto> salaryFieldResponseDtos = _mapper.Map<List<SalaryFieldResponseDto>>(Salaryfromdb);
            return salaryFieldResponseDtos;
        }

        public async Task<SalaryFieldResponseDto> SalaryById(Guid guidSalaryId)
        {
            var salaryrequest = await _Salary_DL.SalaryById(guidSalaryId);
            SalaryFieldResponseDto salaryFieldResponseDto = _mapper.Map<SalaryFieldResponseDto>(salaryrequest);
            return salaryFieldResponseDto;
        }

        public async Task<SalaryResponse> SalaryUpdate(SalaryDto salaryDto)
        {
            Salary salary = _mapper.Map<Salary>(salaryDto);

            var result = await _Salary_DL.SalaryUpdate(salary);
            SalaryResponse salaryResponse = new SalaryResponse();
            if (result != null)
            {
                salaryResponse.IsSuccessSalaryResponse = true;
            }
            else
            {
                salaryResponse.Errors = new List<string>();
            }
            return salaryResponse;
        }

        public async Task<bool> DeleteSalary(Guid guidSalaryId)
        {
            var salaryToDelet = await _Salary_DL.DeleteSalary(guidSalaryId);
            return salaryToDelet != null;


        }
    }
}
