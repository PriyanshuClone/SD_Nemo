using AutoMapper;
using Microsoft.Extensions.Logging;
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
    public class Department_BL : IDepartment_BL
    {

        private readonly IDepartment_DL _Department_DL;
        private readonly IMapper _mapper;
        private readonly ILogger<Department_BL> _logger;


        public Department_BL(IDepartment_DL Department_DL, IMapper mapper , ILogger<Department_BL> logger)
        {
            _Department_DL = Department_DL;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<DepartmentResponseDto> CreateDepartment(DepartmentDto obj_DepartmentDto)
        {
            _logger.LogInformation("CreateDepartment in BAL start here with Request{DepartmentDto}", obj_DepartmentDto);
            var department = _mapper.Map<Department>(obj_DepartmentDto);
            var result = await _Department_DL.CreateDepartment(department);
            DepartmentResponseDto departmentResponseDto = new DepartmentResponseDto();
            if (result != null)
            {
                departmentResponseDto.IsSuccessfulDepartment = true;
            }
            else
            {
                _logger.LogError("failed to create data {departmentResponseDto.Errors}", departmentResponseDto.Errors);
                departmentResponseDto.Errors = new List<string>();
            }

            _logger.LogInformation("CreateDepartment in BAL end here with Request{departmentResponseDto}", departmentResponseDto);
            return departmentResponseDto;

        }

        public List<DepartmentDto> DepartmentList()
        {
            _logger.LogInformation("DepartmentList in BAL start here ..");

            List<Department> Departmentfromdb = _Department_DL.DepartmentList();
            List<DepartmentDto> departmentDtos = _mapper.Map<List<DepartmentDto>>(Departmentfromdb);

            _logger.LogInformation("DepartmentList in BAL end here with response{departmentDtos} ..", departmentDtos);

            return departmentDtos;
        }

        public async Task<DepartmentDto> DepartmentById(Guid guidDepartmentById)
        {
            _logger.LogInformation("DepartmentById in BAL start here ..with request{guidDepartmentById}", guidDepartmentById);
            var departmentrequest = await _Department_DL.DepartmentById(guidDepartmentById);
            DepartmentDto departmentDto = _mapper.Map<DepartmentDto>(departmentrequest);

            _logger.LogInformation("DepartmentById in BAL end here ..with Response{departmentDto}", departmentDto);

            return departmentDto;
        }

        public async Task<DepartmentResponseDto> DepartmentUpdate(DepartmentDto departmentDto)
        {

            _logger.LogInformation("DepartmentUpdate in BAl start here with Request{DepartmentDto}", departmentDto);
            Department department = _mapper.Map<Department>(departmentDto);

            var result = await _Department_DL.DepartmentUpdate(department);
            DepartmentResponseDto departmentResponseDto = new DepartmentResponseDto();
            if (result != null)
            {
                departmentResponseDto.IsSuccessfulDepartment = true;
            }
            else
            {
                _logger.LogError("failed to update data {departmentResponseDto.Errors}" , departmentResponseDto.Errors);
                departmentResponseDto.Errors = new List<string>();
            }

            _logger.LogInformation("DepartmentUpdate in BAl end here with Request{departmentResponseDto}", departmentResponseDto);
            return departmentResponseDto;
        }

        public async Task<bool> DeleteDepartment(Guid guidDepartmentById)
        {
            _logger.LogInformation("DeleteDepartment in BAl start here with Request{guidDepartmentById}", guidDepartmentById);

            var DepartmentToDelet = await _Department_DL.DeleteDepartment(guidDepartmentById);

            _logger.LogInformation("DeleteDepartment in BAl end here with Response{DepartmentToDelet}", DepartmentToDelet);

            return DepartmentToDelet != null;

        }


    }
}
