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
    public class EmployeeGratuity_BL : IEmployeeGratuity_BL
    {

        private readonly IEmployeeGratuity_DL _EmployeeGratuity_DL;
        private readonly IMapper _mapper;


        public EmployeeGratuity_BL(IEmployeeGratuity_DL EmployeeGratuity_DL, IMapper mapper)
        {
            _EmployeeGratuity_DL = EmployeeGratuity_DL;
            _mapper = mapper;
        }

        public async Task<EmployeeGratuityResponse> CreateEmployeeGratuity(EmployeeGratuityDto obj_EmployeeGratuityDto)
        {
            var employeeGratuity = _mapper.Map<EmployeeGratuity>(obj_EmployeeGratuityDto);
            var result = await _EmployeeGratuity_DL.CreateEmployeeGratuity(employeeGratuity);
            EmployeeGratuityResponse employeeGratuityResponse = new EmployeeGratuityResponse();
            if (result != null)
            {
                employeeGratuityResponse.IsSuccessfulEmployeeGratuity = true;
            }
            else
            {
                employeeGratuityResponse.Errors = new List<string>();
            }
            return employeeGratuityResponse;

        }

        public List<EmployeeGratuityDto> EmployeeGratuityList()
        {
            List<EmployeeGratuity> EmployeeGratuityfromdb = _EmployeeGratuity_DL.EmployeeGratuityList();
            List<EmployeeGratuityDto> employeeGratuityDtos = _mapper.Map<List<EmployeeGratuityDto>>(EmployeeGratuityfromdb);
            return employeeGratuityDtos;
        }

        public async Task<EmployeeGratuityDto> EmployeeGratuityById(Guid guidEmployeeGratuityId)
        {
            var EmployeeGratuity = await _EmployeeGratuity_DL.EmployeeGratuityById(guidEmployeeGratuityId);
            EmployeeGratuityDto employeeGratuityDto = _mapper.Map<EmployeeGratuityDto>(EmployeeGratuity);
            return employeeGratuityDto;
        }

        public async Task<EmployeeGratuityResponse> EmployeeGratuityUpdate(EmployeeGratuityDto employeeGratuityDto)
        {
            EmployeeGratuity employeeGratuity = _mapper.Map<EmployeeGratuity>(employeeGratuityDto);

            var result = await _EmployeeGratuity_DL.EmployeeGratuityUpdate(employeeGratuity);
            EmployeeGratuityResponse employeeGratuityResponse = new EmployeeGratuityResponse();
            if (result != null)
            {
                employeeGratuityResponse.IsSuccessfulEmployeeGratuity = true;
            }
            else
            {
                employeeGratuityResponse.Errors = new List<string>();
            }
            return employeeGratuityResponse;
        }

        public async Task<bool> DeleteEmployeeGratuity(Guid guidEmployeeGratuityId)
        {
            var EmployeeGratuityToDelet = await _EmployeeGratuity_DL.DeleteEmployeeGratuity(guidEmployeeGratuityId);
            return EmployeeGratuityToDelet != null;
        }
    }
}
