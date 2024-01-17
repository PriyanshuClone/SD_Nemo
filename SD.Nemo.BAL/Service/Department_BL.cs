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
    public class Department_BL : IDepartment_BL
    {

        private readonly IDepartment_DL _Department_DL;
        private readonly IMapper _mapper;


        public Department_BL(IDepartment_DL Department_DL, IMapper mapper)
        {
            _Department_DL = Department_DL;
            _mapper = mapper;
        }

        public async Task<DepartmentResponseDto> CreateDepartment(DepartmentDto obj_DepartmentDto)
        {
            var department = _mapper.Map<Department>(obj_DepartmentDto);
            var result = await _Department_DL.CreateDepartment(department);
            DepartmentResponseDto departmentResponseDto = new DepartmentResponseDto();
            if (result != null)
            {
                departmentResponseDto.IsSuccessfulDepartment = true;
            }
            else
            {
                departmentResponseDto.Errors = new List<string>();
            }
            return departmentResponseDto;

        }

        public List<DepartmentDto> DepartmentList()
        {
            List<Department> Departmentfromdb = _Department_DL.DepartmentList();
            List<DepartmentDto> departmentDtos = _mapper.Map<List<DepartmentDto>>(Departmentfromdb);
            return departmentDtos;
        }

        public async Task<DepartmentDto> DepartmentById(Guid guidDepartmentById)
        {
            var departmentrequest = await _Department_DL.DepartmentById(guidDepartmentById);
            DepartmentDto departmentDto = _mapper.Map<DepartmentDto>(departmentrequest);
            return departmentDto;
        }

        public async Task<DepartmentResponseDto> DepartmentUpdate(DepartmentDto departmentDto)
        {

            Department department = _mapper.Map<Department>(departmentDto);

            var result = await _Department_DL.DepartmentUpdate(department);
            DepartmentResponseDto departmentResponseDto = new DepartmentResponseDto();
            if (result != null)
            {
                departmentResponseDto.IsSuccessfulDepartment = true;
            }
            else
            {
                departmentResponseDto.Errors = new List<string>();
            }
            return departmentResponseDto;
        }

        public async Task<bool> DeleteDepartment(Guid guidDepartmentById)
        {
            var DepartmentToDelet = await _Department_DL.DeleteDepartment(guidDepartmentById);
            return DepartmentToDelet != null;

        }


    }
}
