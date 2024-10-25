using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class CompanyService_BL : ICompanyService_BL
    {

        private readonly ICompanyService_DL _companyService_DL;
        private readonly IMapper _mapper;


        public CompanyService_BL(ICompanyService_DL companyService_DL, IMapper mapper)
        {
            _companyService_DL = companyService_DL;
            _mapper = mapper;
        }

        public async Task<CompanyResponseDto> CreateCompany(CompanyRequestDto obj_CompanyRequestDto)
        {
            CompanyResponseDto companyResponseDto = new CompanyResponseDto();
            try
            {
                var company = _mapper.Map<Company>(obj_CompanyRequestDto);
                var result = await _companyService_DL.CreateCompany(company);
           
                if (result != null)
                {
                    companyResponseDto.IsSuccessfulCompanyCreate = true;
                }
              
               
            }
            catch (Exception ex)
            {
                companyResponseDto.IsSuccessfulCompanyCreate = false;
                companyResponseDto.Errors = new string[] { ex.Message.ToString() };
               // companyResponseDto.Errors.app(new[] { ex.Message.ToString() } );
            }
            return companyResponseDto;
        }

        public List<CompanyResponseFiledDto> CompanyList()
        {
            List<Company> Companyfromdb = _companyService_DL.CompanyList();
            List<CompanyResponseFiledDto> companyResponseFiledDtos = _mapper.Map<List<CompanyResponseFiledDto>>(Companyfromdb);
            return companyResponseFiledDtos;
        }

        public async Task<CompanyResponseFiledDto> CompanyById(Guid guidCompanyId)
        {
            var companyrequest = await _companyService_DL.CompanyById(guidCompanyId);
            CompanyResponseFiledDto companyResponseFiledDto = _mapper.Map<CompanyResponseFiledDto>(companyrequest);
            return companyResponseFiledDto;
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
