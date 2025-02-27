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
    public class EmployeeAttendance_BL : IEmployeeAttendance_BL
    {
        private readonly IEmployeeAttendance_DL _EmployeeAttendance_DL;
        private readonly IMapper _mapper;


        public EmployeeAttendance_BL(IEmployeeAttendance_DL EmployeeAttendance_DL, IMapper mapper)
        {
            _EmployeeAttendance_DL = EmployeeAttendance_DL;
            _mapper = mapper;
        }


        //public async Task<EmployeeAttendanceResponseDto> CreateEmployeeAttendance(EmployeeAttendanceListDto obj_EmployeeAttendanceListDto)
        //{
        //    var employeeAttendanceList = _mapper.Map<List<EmployeeAttendance>>(obj_EmployeeAttendanceListDto.employeeAttendanceDtos);
        //    foreach (var Employee in employeeAttendanceList)
        //    {
        //        var PreviaouEmployeeData = await _EmployeeAttendance_DL.EmployeeAttendanceByEmployeeIdMonthAndYear(Employee.EmployeeId, Employee.AttendanceMonth, Employee.AttendanceYear);
        //        if(PreviaouEmployeeData != null)
        //        {
        //            var EmployeeToDelet = await _EmployeeAttendance_DL.DeleteEmployeeAttendance(PreviaouEmployeeData.EmployeeAttendanceId);
        //        }
        //        var resultsemployeeAttendance = await _EmployeeAttendance_DL.CreateEmployeeAttendance(Employee);

        //    }

        //    EmployeeAttendanceResponseDto employeeAttendanceResponseDto = new EmployeeAttendanceResponseDto();
        //    if (resultsemployeeAttendance != null)
        //    {
        //        employeeAttendanceResponseDto.IsSuccessfulEmployeeAttendenceDetail = true;
        //    }
        //    else
        //    {
        //        employeeAttendanceResponseDto.Errors = new List<string>();
        //    }
        //    return employeeAttendanceResponseDto;


        //}


        public async Task<EmployeeAttendanceResponseDto> CreateEmployeeAttendance(EmployeeAttendanceListDto obj_EmployeeAttendanceListDto)
        {
            var employeeAttendanceList = _mapper.Map<List<EmployeeAttendance>>(obj_EmployeeAttendanceListDto.employeeAttendanceDtos);

            EmployeeAttendanceResponseDto employeeAttendanceResponseDto = new EmployeeAttendanceResponseDto
            {
                IsSuccessfulEmployeeAttendenceDetail = false,
                Errors = new List<string>() // Ensure Errors list is initialized
            };

            foreach (var employee in employeeAttendanceList)
            {
                var previousEmployeeData = await _EmployeeAttendance_DL.EmployeeAttendanceByEmployeeIdMonthAndYear(employee.EmployeeId, employee.AttendanceMonth, employee.AttendanceYear);

                if (previousEmployeeData != null)
                {
                    await _EmployeeAttendance_DL.DeleteEmployeeAttendance(previousEmployeeData.EmployeeAttendanceId);
                }

                var createdAttendance = await _EmployeeAttendance_DL.CreateEmployeeAttendance(employee);

                if (createdAttendance == null)
                {
                    employeeAttendanceResponseDto.Errors = employeeAttendanceResponseDto.Errors?.Concat(new List<string> { $"Failed to create attendance for EmployeeId: {employee.EmployeeId}" })
                        ?? new List<string> { $"Failed to create attendance for EmployeeId: {employee.EmployeeId}" };
                }
            }

            // If there are no errors, mark the response as successful
            if (!employeeAttendanceResponseDto.Errors.Any())
            {
                employeeAttendanceResponseDto.IsSuccessfulEmployeeAttendenceDetail = true;
            }

            return employeeAttendanceResponseDto;
        }





        public List<EmployeeAttendanceFieldDto> EmployeeAttendanceListByMonth(string Month)
        {
            List<EmployeeAttendance> Employeefromdb = _EmployeeAttendance_DL.EmployeeAttendanceListByMonth(Month);
            List<EmployeeAttendanceFieldDto> employeeAttendanceFieldDtos = _mapper.Map<List<EmployeeAttendanceFieldDto>>(Employeefromdb);
            return employeeAttendanceFieldDtos;
        }

        public async Task<EmployeeAttendanceFieldDto> EmployeeAttendanceById(Guid guidEmployeeAttendanceId)
        {
            var Employeerequest = await _EmployeeAttendance_DL.EmployeeAttendanceById(guidEmployeeAttendanceId);
            EmployeeAttendanceFieldDto employeeAttendanceFieldDto = _mapper.Map<EmployeeAttendanceFieldDto>(Employeerequest);
            return employeeAttendanceFieldDto;
        }


        public async Task<EmployeeAttendanceResponseDto> EmployeeAttendanceUpdate(EmployeeAttendanceListDto employeeAttendanceListDto)
        {
            var employeeAttendanceDtosList = _mapper.Map<List<EmployeeAttendance>>(employeeAttendanceListDto.employeeAttendanceDtos);

          

            var resultesemployeeAttendanceDtosList = await _EmployeeAttendance_DL.EmployeeAttendanceUpdate(employeeAttendanceDtosList);


            EmployeeAttendanceResponseDto employeeAttendanceResponseDto = new EmployeeAttendanceResponseDto();
            if (resultesemployeeAttendanceDtosList != null )
            {
                employeeAttendanceResponseDto.IsSuccessfulEmployeeAttendenceDetail = true;
            }
            else
            {
                employeeAttendanceResponseDto.Errors = new List<string>();
            }
            return employeeAttendanceResponseDto;
        }






        public async Task<bool> DeleteEmployeeAttendance(Guid guidEmployeeAttendanceId)
        {
            var EmployeeToDelet = await _EmployeeAttendance_DL.DeleteEmployeeAttendance(guidEmployeeAttendanceId);
            return EmployeeToDelet != null;

        
        }




        //public async Task<Dictionary<string, List<EmployeeAttendanceFieldDto>>> GetMonthlyEmployeeAttendanceAsync()
        //{
        //    var monthlyAttendance = await _EmployeeAttendance_DL.GetMonthlyEmployeeAttendanceAsync();

        //    var result = new Dictionary<string, List<EmployeeAttendanceFieldDto>>();
        //    foreach (var month in monthlyAttendance)
        //    {
        //        var dtoList = month.Value.Select(a => _mapper.Map<EmployeeAttendanceFieldDto>(a)).ToList();
        //        result.Add(month.Key, dtoList);
        //    }

        //    return result;
        //}
        public async Task<Dictionary<string, List<EmployeeAttendanceFieldDto>>> GetMonthlyEmployeeAttendanceAsync()
        {
            var monthlyAttendance = await _EmployeeAttendance_DL.GetMonthlyEmployeeAttendanceAsync();

            var result = new Dictionary<string, List<EmployeeAttendanceFieldDto>>();
            foreach (var monthYear in monthlyAttendance)
            {
                var dtoList = monthYear.Value
                    .Select(a => _mapper.Map<EmployeeAttendanceFieldDto>(a))
                    .ToList();
                result.Add(monthYear.Key, dtoList);
            }

            return result;
        }




    }
}
