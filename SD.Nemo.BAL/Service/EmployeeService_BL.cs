using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class EmployeeService_BL : IEmployeeService_BL
    {
        private readonly IEmployeeService_DL _employeeService_DL;
        private readonly IMapper _mapper;


        public EmployeeService_BL(IEmployeeService_DL employeeService_DL, IMapper mapper)
        {
            _employeeService_DL = employeeService_DL;
            _mapper = mapper;
        }

        //public async Task<EmployeeBasicDetailResponseDto> CreateEmployeeBasicDetail(EmployeeBasicDetailRequestDto UserForEmployeeBasicDetail)
        //{
        //    var company = _mapper.Map<Company>(obj_EmployeeBasicDetailRequestDto);
        //    var result = await _employeeService_DL.CreateEmployeeBasicDetail(company);
        //    EmployeeBasicDetailResponseDto employeeBasicDetailResponseDto = new EmployeeBasicDetailResponseDto();
        //    if (result != null)
        //    {
        //        employeeBasicDetailResponseDto.IsSuccessfulEmployeeBasicDetail = true;
        //    }
        //    else
        //    {
        //        employeeBasicDetailResponseDto.Errors = new List<string>();
        //    }
        //    return employeeBasicDetailResponseDto;
        //}
    }
}
