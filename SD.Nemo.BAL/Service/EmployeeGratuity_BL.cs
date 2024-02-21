using AutoMapper;
using SD.Nemo.BAL.DtoModels;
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
    public class EmployeeGratuity_BL
    {
        private readonly IEmployeeGratuity_DL _EmployeeGratuity_DL;
        private readonly IMapper _mapper;


        public EmployeeGratuity_BL(IEmployeeGratuity_DL EmployeeGratuity_DL, IMapper mapper)
        {
            _EmployeeGratuity_DL = EmployeeGratuity_DL;
            _mapper = mapper;
        }

        public async Task<EmployeeGratuityResponse> CreateCompany(EmployeeGratuityDto obj_EmployeeGratuityDto)
        {
            var employeeGratuity = _mapper.Map<EmployeeGratuity>(obj_EmployeeGratuityDto);
            var result = await _EmployeeGratuity_DL.CreateCompany(employeeGratuity);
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

        public List<CompanyRequestDto> CompanyList()
        {
            List<Company> Companyfromdb = _companyService_DL.CompanyList();
            List<CompanyRequestDto> companyRequestDtos = _mapper.Map<List<CompanyRequestDto>>(Companyfromdb);
            return companyRequestDtos;
        }

        public async Task<CompanyRequestDto> CompanyById(Guid guidCompanyId)
        {
            var companyrequest = await _companyService_DL.CompanyById(guidCompanyId);
            CompanyRequestDto companyRequestDto = _mapper.Map<CompanyRequestDto>(companyrequest);
            return companyRequestDto;
        }

        public async Task<CompanyResponseDto> CompanyUpdate(CompanyRequestDto companyRequestDto)
        {
            //_companyService_DL.CompanyUpdate = EntityState.Modified;
            Company company = _mapper.Map<Company>(companyRequestDto);

            var result = await _companyService_DL.CompanyUpdate(company);
            CompanyResponseDto companyResponseDto = new CompanyResponseDto();
            if (result != null)
            {
                companyResponseDto.IsSuccessfulCompanyCreate = true;
            }
            else
            {
                companyResponseDto.Errors = new List<string>();
            }
            return companyResponseDto;
        }

        public async Task<bool> DeleteCompany(Guid guidCompanyId)
        {
            var CompanyToDelet = await _companyService_DL.DeleteCompany(guidCompanyId);
            return CompanyToDelet != null;

            //   _companyservice_DL.Remove(CompanyToDelet);
            //await _companyService_DL.SaveChangesAsync();
        }
    }
}
