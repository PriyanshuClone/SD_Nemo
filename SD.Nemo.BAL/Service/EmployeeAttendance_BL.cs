using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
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

        public async Task<EmployeeAttendanceResponseDto> CreateEmployeeAttendance(EmployeeAttendanceDto obj_employeeAttendanceDto)
        {
            var employeeAttendance = _mapper.Map<EmployeeAttendance>(obj_employeeAttendanceDto);
            var result = await _EmployeeAttendance_DL.CreateEmployeeAttendance(employeeAttendance);
            EmployeeAttendanceResponseDto employeeAttendanceResponseDto = new EmployeeAttendanceResponseDto();
            if (result != null)
            {
                employeeAttendanceResponseDto.IsSuccessfulEmployeeAttendenceDetail = true;
            }
            else
            {
                employeeAttendanceResponseDto.Errors = new List<string>();
            }
            return employeeAttendanceResponseDto;

        }

        public List<EmployeeAttendanceDto> EmployeeAttendanceList()
        {
            List<EmployeeAttendance> Employeefromdb = _EmployeeAttendance_DL.EmployeeAttendanceList();
            List<EmployeeAttendanceDto> employeeAttendanceDtos = _mapper.Map<List<EmployeeAttendanceDto>>(Employeefromdb);
            return employeeAttendanceDtos;
        }

        public async Task<EmployeeAttendanceDto> EmployeeAttendanceById(Guid guidEmployeeAttendanceId)
        {
            var Employeerequest = await _EmployeeAttendance_DL.EmployeeAttendanceById(guidEmployeeAttendanceId);
            EmployeeAttendanceDto employeeAttendanceDto = _mapper.Map<EmployeeAttendanceDto>(Employeerequest);
            return employeeAttendanceDto;
        }

        public async Task<EmployeeAttendanceResponseDto> EmployeeAttendanceUpdate(EmployeeAttendanceDto employeeAttendanceDto)
        {
            EmployeeAttendance employeeAttendance = _mapper.Map<EmployeeAttendance>(employeeAttendanceDto);

            var result = await _EmployeeAttendance_DL.EmployeeAttendanceUpdate(employeeAttendance);
            EmployeeAttendanceResponseDto employeeAttendanceResponseDto = new EmployeeAttendanceResponseDto();
            if (result != null)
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

    }
}
