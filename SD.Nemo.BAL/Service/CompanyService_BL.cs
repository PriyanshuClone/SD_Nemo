using AutoMapper;
using Microsoft.Extensions.Logging;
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
        private readonly ICompanyGroup_DL _CompanyGroup_DL;

        private readonly IMapper _mapper;
        private readonly ILogger<CompanyService_BL> _logger;


        public CompanyService_BL(ICompanyService_DL companyService_DL, ICompanyGroup_DL CompanyGroup_DL, IMapper mapper, ILogger<CompanyService_BL> logger)
        {
            _companyService_DL = companyService_DL;
            _CompanyGroup_DL = CompanyGroup_DL;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CompanyResponseDto> CreatCompanyRegitration(CompanyWithGroupRegitrationDto obj_CompanyRequestDto)
        {
            _logger.LogInformation("CreateCompany called in Bal method ..{CompanyRequestDto}", obj_CompanyRequestDto);
            CompanyResponseDto companyResponseDto = new CompanyResponseDto();
            try
            {
                var companyGroup = _mapper.Map<CompanyGroup>(obj_CompanyRequestDto);

                var company = _mapper.Map<Company>(obj_CompanyRequestDto);


                var companyrequest = await _companyService_DL.CompanyById(obj_CompanyRequestDto.CompanyId);
                if (companyrequest != null && obj_CompanyRequestDto.CompanyId == companyrequest.CompanyId)
                {
                    var UpdateComppanyGroup = await _CompanyGroup_DL.CompanyGroupUpdate(companyGroup);
                    company.CompanyGroupId = UpdateComppanyGroup.Id;

                    var UpdateCompany = await _companyService_DL.CompanyUpdate(company);

                }

                _logger.LogInformation("Calling DAL to create company group.");
                var resultComppanyGroup = await _CompanyGroup_DL.CreateCompanyGroupRegistration(companyGroup, obj_CompanyRequestDto.Schema);

                    company.CompanyGroupId = resultComppanyGroup.Id;
                    _logger.LogInformation("called  CreateCompany method in DAl...");
                 var result = await _companyService_DL.CreateCompanyRegistration(company, obj_CompanyRequestDto.Schema);

                

                
                if (result != null && resultComppanyGroup != null)
                {
                    _logger.LogInformation("Company created successfully. Result: {@Result}", result);
                    companyResponseDto.IsSuccessfulCompanyCreate = true;
                }
                else
                {
                    _logger.LogWarning("Company creation failed. Result: null");
                }


            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while creating company: {ExceptionMessage}", ex.Message);
                companyResponseDto.IsSuccessfulCompanyCreate = false;
                companyResponseDto.Errors = new string[] { ex.Message.ToString() };
                // companyResponseDto.Errors.app(new[] { ex.Message.ToString() } );
            }

            _logger.LogInformation("Response from CreateCompany BAL method: {@CompanyResponseDto}", companyResponseDto);
            return companyResponseDto;
        }


        public async Task<CompanyResponseDto> CreateCompany(CompanyRequestDto obj_CompanyRequestDto)
        {
            _logger.LogInformation("CreateCompany called in Bal method ..{CompanyRequestDto}", obj_CompanyRequestDto);
            CompanyResponseDto companyResponseDto = new CompanyResponseDto();
            try
            {
                var company = _mapper.Map<Company>(obj_CompanyRequestDto);


                _logger.LogInformation("called  CreateCompany method in DAl...");
                var result = await _companyService_DL.CreateCompany(company);

                if (result != null)
                {
                    _logger.LogInformation("Company created successfully. Result: {@Result}", result);
                    companyResponseDto.IsSuccessfulCompanyCreate = true;
                }
                else
                {
                    _logger.LogWarning("Company creation failed. Result: null");
                }


            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while creating company: {ExceptionMessage}", ex.Message);
                companyResponseDto.IsSuccessfulCompanyCreate = false;
                companyResponseDto.Errors = new string[] { ex.Message.ToString() };
               // companyResponseDto.Errors.app(new[] { ex.Message.ToString() } );
            }

            _logger.LogInformation("Response from CreateCompany BAL method: {@CompanyResponseDto}", companyResponseDto);
            return companyResponseDto;
        }

        public List<CompanyResponseFiledDto> CompanyList()
        {
            _logger.LogInformation("CompanyList in BAL start here ..");

            _logger.LogInformation("called  _companyService_DL.CompanyList...");
            List<Company> Companyfromdb = _companyService_DL.CompanyList();
            List<CompanyResponseFiledDto> companyResponseFiledDtos = _mapper.Map<List<CompanyResponseFiledDto>>(Companyfromdb);
            _logger.LogInformation("CompanyList in BAL end here with response{companyResponseFiledDtos}..", companyResponseFiledDtos);
            return companyResponseFiledDtos;
        }

        public async Task<CompanyResponseFiledDto> CompanyById(Guid guidCompanyId)
        {
            _logger.LogInformation("CompanyById in BAl start here {guidCompanyId}", guidCompanyId);

            _logger.LogInformation($"_companyService_DL.CompanyById start here..");
            var companyrequest = await _companyService_DL.CompanyById(guidCompanyId);
            CompanyResponseFiledDto companyResponseFiledDto = _mapper.Map<CompanyResponseFiledDto>(companyrequest);

            _logger.LogInformation("CompanyById in BAl end here with response {companyResponseFiledDto}", companyResponseFiledDto);
            return companyResponseFiledDto;
        }

        public async Task<CompanyResponseDto> CompanyUpdate(CompanyRequestDto companyRequestDto)
        {
            _logger.LogInformation("CompanyUpdate in BL start here with request{companyRequestDto}", companyRequestDto);
            //_companyService_DL.CompanyUpdate = EntityState.Modified;
            Company company = _mapper.Map<Company>(companyRequestDto);

            _logger.LogInformation("called  _companyService_DL.CompanyUpdate ..");
            var result = await _companyService_DL.CompanyUpdate(company);
            CompanyResponseDto companyResponseDto = new CompanyResponseDto();
            if (result != null)
            {
                companyResponseDto.IsSuccessfulCompanyCreate = true;
            }
            else
            {
                _logger.LogError("Failed to fetch data {result}", result);
                companyResponseDto.Errors = new List<string>();
            }
            _logger.LogInformation("CompanyUpdate in BL end here with response {companyRequestDto}", companyRequestDto);
            return companyResponseDto;
        }

        public async Task<bool> DeleteCompany(Guid guidCompanyId)
        {
            _logger.LogInformation("DeleteCompany in BAL start here with id{guidCompanyId}", guidCompanyId);
            var CompanyToDelet = await _companyService_DL.DeleteCompany(guidCompanyId);

            _logger.LogInformation("DeleteCompany in BAL end here with response{CompanyToDelet}", CompanyToDelet);
            return CompanyToDelet != null;

            //   _companyservice_DL.Remove(CompanyToDelet);
            //await _companyService_DL.SaveChangesAsync();
        }

        public async Task<bool> CheckCompanyNameExists(string companyName)
        {
            _logger.LogInformation("CheckCompanyNameExists in BAL start here with companyName: {CompanyName}", companyName);
            var result = await _companyService_DL.CheckCompanyNameExists(companyName);
            _logger.LogInformation("CheckCompanyNameExists in BAL end here with result: {Result}", result);
            return result;
        }




    }
}
