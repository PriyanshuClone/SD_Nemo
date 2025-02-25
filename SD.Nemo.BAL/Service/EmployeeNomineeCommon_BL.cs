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
    public class EmployeeNomineeCommon_BL : IEmployeeNomineeCommon_BL
    {
        private readonly IEmployeeNominee_DL _EmployeeNominee_DL;
        private readonly IEmployeeNomineeType_DL _EmployeeNomineeType_DL;
        private readonly IMapper _mapper;


        public EmployeeNomineeCommon_BL(IEmployeeNominee_DL EmployeeNominee_DL, IMapper mapper, IEmployeeNomineeType_DL EmployeeNomineeType_DL)
        {
            _EmployeeNominee_DL = EmployeeNominee_DL;
            _mapper = mapper;
            _EmployeeNomineeType_DL = EmployeeNomineeType_DL;
        }

        public async Task<EmployeeNomineeResponse> CreateEmployeeNomineeCommon(EmployeeNomineeCommonDto obj_EmployeeNomineeCommonDto)
        {
            
            var employeeNomineeType = _mapper.Map<EmployeeNomineeType>(obj_EmployeeNomineeCommonDto);
            var employeeNominee = _mapper.Map<EmployeeNominee>(obj_EmployeeNomineeCommonDto);

            
            var results = await _EmployeeNomineeType_DL.CreateEmployeeNomineeCommon(employeeNomineeType);
            var result = await _EmployeeNominee_DL.CreateEmployeeNomineeCommon(employeeNominee);

            EmployeeNomineeResponse employeeNomineeResponse = new EmployeeNomineeResponse();
            if (result != null || results != null )
            {
                employeeNomineeResponse.IsSuccessfulEmployeeNominee = true;
            }
            else
            {
                employeeNomineeResponse.Errors = new List<string>();
            }
            return employeeNomineeResponse;

        }


        //EmployeeNomineeDto............x...................x.................x........................x.......................x........................x

        public async Task<EmployeeNomineeResponse> CreateEmployeeNominee(EmployeeNomineeDto obj_EmployeeGratuityDto)
        {
            var employeeNominee = _mapper.Map<EmployeeNominee>(obj_EmployeeGratuityDto);
            var result = await _EmployeeNominee_DL.CreateEmployeeNominee(employeeNominee);
            EmployeeNomineeResponse employeeNomineeResponse = new EmployeeNomineeResponse();
            if (result != null)
            {
                employeeNomineeResponse.IsSuccessfulEmployeeNominee = true;
            }
            else
            {
                employeeNomineeResponse.Errors = new List<string>();
            }
            return employeeNomineeResponse;

        }

        public List<EmployeeNomineeFIeldResponseDto> EmployeeNomineeList()
        {
            List<EmployeeNominee> employeeNominee = _EmployeeNominee_DL.EmployeeNomineeList();
            List<EmployeeNomineeFIeldResponseDto> employeeNomineeFIeldResponseDtos = _mapper.Map<List<EmployeeNomineeFIeldResponseDto>>(employeeNominee);
            return employeeNomineeFIeldResponseDtos;
        }

        public async Task<EmployeeNomineeFIeldResponseDto> EmployeeNomineeById(Guid guidEmployeeNomineeById)
        {
            var employeeNomineeDto = await _EmployeeNominee_DL.EmployeeNomineeById(guidEmployeeNomineeById);
            EmployeeNomineeFIeldResponseDto employeeNomineeDto1 = _mapper.Map<EmployeeNomineeFIeldResponseDto>(employeeNomineeDto);
            return employeeNomineeDto1;
        }

        public async Task<List<EmployeeNomineeFIeldResponseDto>> EmployeeNomineeByemployeeId(Guid EmployeeId)
        {
            var employeeNomineeList = await _EmployeeNominee_DL.EmployeeNomineeByemployeeId(EmployeeId);
            List<EmployeeNomineeFIeldResponseDto> employeeNomineeDtoList = _mapper.Map<List<EmployeeNomineeFIeldResponseDto>>(employeeNomineeList);
            return employeeNomineeDtoList;
        }




        public async Task<EmployeeNomineeResponse> EmployeeNomineeUpdate(EmployeeNomineeDto employeeNomineeDto)
        {
            EmployeeNominee employeeNominee = _mapper.Map<EmployeeNominee>(employeeNomineeDto);

            var result = await _EmployeeNominee_DL.EmployeeNomineeUpdate(employeeNominee);
            EmployeeNomineeResponse employeeNomineeResponse = new EmployeeNomineeResponse();
            if (result != null)
            {
                employeeNomineeResponse.IsSuccessfulEmployeeNominee = true;
            }
            else
            {
                employeeNomineeResponse.Errors = new List<string>();
            }
            return employeeNomineeResponse;
        }

        public async Task<bool> DeleteemployeeNominee(Guid guidEmployeeNomineeById)
        {
            var EmployeeNomineeToDelet = await _EmployeeNominee_DL.DeleteemployeeNominee(guidEmployeeNomineeById);
            return EmployeeNomineeToDelet != null;
        }




        //EmployeeNomineeTypeDto..............x......................x.................x.......................x......................x..............x



        public async Task<EmployeeNomineeTypeResponse> CreateEmployeeNomineeTypeDto(EmployeeNomineeTypeDto employeeNomineeTypeDto)
        {
            var employeeNomineeType = _mapper.Map<EmployeeNomineeType>(employeeNomineeTypeDto);
            var result = await _EmployeeNomineeType_DL.CreateEmployeeNomineeTypeDto(employeeNomineeType);
            EmployeeNomineeTypeResponse employeeNomineeTypeResponse = new EmployeeNomineeTypeResponse();
            if (result != null)
            {
                employeeNomineeTypeResponse.IsSuccessfulEmployeeNomineeType = true;
            }
            else
            {
                employeeNomineeTypeResponse.Errors = new List<string>();
            }
            return employeeNomineeTypeResponse;

        }

        public List<EmployeeNomineeTypeDto> EmployeeNomineeTypeList()
        {
            List<EmployeeNomineeType> employeeNomineeTypes = _EmployeeNomineeType_DL.EmployeeNomineeTypeList();
            List<EmployeeNomineeTypeDto> employeeNomineeTypeDtos = _mapper.Map<List<EmployeeNomineeTypeDto>>(employeeNomineeTypes);
            return employeeNomineeTypeDtos;
        }

        public async Task<EmployeeNomineeTypeDto> EmployeeNomineeTypeById(Guid guidEmployeeNomineeTypeById)
        {
            var employeeNomineeTypeDto = await _EmployeeNomineeType_DL.EmployeeNomineeTypeById(guidEmployeeNomineeTypeById);
            EmployeeNomineeTypeDto employeeNomineeTypeDto1 = _mapper.Map<EmployeeNomineeTypeDto>(employeeNomineeTypeDto);
            return employeeNomineeTypeDto1;
        }

        public async Task<EmployeeNomineeTypeResponse> EmployeeNomineeTypeUpdate(EmployeeNomineeTypeDto employeeNomineeTypeDto)
        {
            EmployeeNomineeType employeeNomineeType = _mapper.Map<EmployeeNomineeType>(employeeNomineeTypeDto);

            var result = await _EmployeeNomineeType_DL.EmployeeNomineeTypeUpdate(employeeNomineeType);
            EmployeeNomineeTypeResponse employeeNomineeTypeResponse = new EmployeeNomineeTypeResponse();
            if (result != null)
            {
                employeeNomineeTypeResponse.IsSuccessfulEmployeeNomineeType = true;
            }
            else
            {
                employeeNomineeTypeResponse.Errors = new List<string>();
            }
            return employeeNomineeTypeResponse;
        }

        public async Task<bool> DeleteEmployeeNomineeType(Guid guidEmployeeNomineeTypeById)
        {
            var EmployeeNomineeToDelet = await _EmployeeNomineeType_DL.DeleteEmployeeNomineeType(guidEmployeeNomineeTypeById);
            return EmployeeNomineeToDelet != null;
        }


    }
}
