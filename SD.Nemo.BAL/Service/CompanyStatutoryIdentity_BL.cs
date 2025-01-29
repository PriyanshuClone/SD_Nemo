using AutoMapper;
using Microsoft.Extensions.Logging;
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
    public class CompanyStatutoryIdentity_BL : ICompanyStatutoryIdentity_BL
    {
        private readonly ICompanyStatutoryIdentity_DL _CompanyStatutoryIdentity_DL;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyStatutoryIdentity_BL> _logger;


        public CompanyStatutoryIdentity_BL(ICompanyStatutoryIdentity_DL CompanyStatutoryIdentity_DL, IMapper mapper , ILogger<CompanyStatutoryIdentity_BL> logger)
        {
            _CompanyStatutoryIdentity_DL = CompanyStatutoryIdentity_DL;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CompanyStatutoryIdentityResponseDto> CreateCompanyStatutoryIdentity(CompanyStatutoryIdentityDto obj_CompanyStatutoryIdentityDto)
        {
            _logger.LogInformation(" CreateCompanyStatutoryIdentity in BAl start here with Request{CompanyStatutoryIdentityDto}" , obj_CompanyStatutoryIdentityDto);
            var company = _mapper.Map<CompanyStatutoryIdentity>(obj_CompanyStatutoryIdentityDto);
            var result = await _CompanyStatutoryIdentity_DL.CreateCompanyStatutoryIdentity(company);
            CompanyStatutoryIdentityResponseDto companyStatutoryIdentityResponseDto = new CompanyStatutoryIdentityResponseDto();
            if (result != null)
            {
                companyStatutoryIdentityResponseDto.IsSuccessfulCompanyStatutory = true;
            }
            else
            {
                _logger.LogError("failed to create data { companyStatutoryIdentityResponseDto.Errors}", companyStatutoryIdentityResponseDto.Errors);
                companyStatutoryIdentityResponseDto.Errors = new List<string>();
            }
            _logger.LogInformation(" CreateCompanyStatutoryIdentity in BAl end here with Response{companyStatutoryIdentityResponseDto}", companyStatutoryIdentityResponseDto);

            return companyStatutoryIdentityResponseDto;

        }

        public List<CompanyStatutoryIdentityDto> CompanyStatutoryList()
        {
            _logger.LogInformation("CompanyStatutoryList in BAl start here..");
            List<CompanyStatutoryIdentity> CompanyStatutoryfromdb = _CompanyStatutoryIdentity_DL.CompanyStatutoryList();
            List<CompanyStatutoryIdentityDto> companyStatutoryIdentityDto = _mapper.Map<List<CompanyStatutoryIdentityDto>>(CompanyStatutoryfromdb);
          
            _logger.LogInformation(" CompanyStatutoryList in BAl end here with Response{companyStatutoryIdentityDto}..", companyStatutoryIdentityDto);
            return companyStatutoryIdentityDto;
        }


        public List<CompanyStatutoryIdentityDto> CompanyStatutoryListByCompanyBranchId(Guid CompanyBranchId)
        {
            _logger.LogInformation("CompanyStatutoryListByCompanyBranchId in BAL start here  with Request{CompanyBranchId}.." , CompanyBranchId);
            List<CompanyStatutoryIdentity> CompanyStatutoryFromdb = _CompanyStatutoryIdentity_DL.CompanyStatutoryListByCompanyBranchId(CompanyBranchId);
            List<CompanyStatutoryIdentityDto> companyStatutoryIdentityDto = _mapper.Map<List<CompanyStatutoryIdentityDto>>(CompanyStatutoryFromdb);
            
            _logger.LogInformation("CompanyStatutoryListByCompanyBranchId in BAL end here  with Response{companyStatutoryIdentityDto} .." , companyStatutoryIdentityDto);

            return companyStatutoryIdentityDto;
        }



        public async Task<CompanyStatutoryIdentityDto> CompanyStatutoryById(Guid Id)
        {
            _logger.LogInformation("CompanyStatutoryById in BAl start here..{Id}", Id);
            var companyStatutoryrequest = await _CompanyStatutoryIdentity_DL.CompanyStatutoryById(Id);
            CompanyStatutoryIdentityDto companyStatutoryIdentityDto = _mapper.Map<CompanyStatutoryIdentityDto>(companyStatutoryrequest);
            
            _logger.LogInformation("CompanyStatutoryById in BAl end here..{companyStatutoryIdentityDto}", companyStatutoryIdentityDto);

            return companyStatutoryIdentityDto;
        }

        public async Task<CompanyStatutoryIdentityResponseDto> CompanyStatutoryUpdate(CompanyStatutoryIdentityDto companyStatutoryIdentityDto)
        {
            _logger.LogInformation("CompanyStatutoryUpdate in BAL start here ..{CompanyStatutoryIdentityDto}", companyStatutoryIdentityDto);
            CompanyStatutoryIdentity companyStatutoryIdentity = _mapper.Map<CompanyStatutoryIdentity>(companyStatutoryIdentityDto);

            var result = await _CompanyStatutoryIdentity_DL.CompanyStatutoryUpdate(companyStatutoryIdentity);
            CompanyStatutoryIdentityResponseDto companyStatutoryIdentityResponseDto = new CompanyStatutoryIdentityResponseDto();
            if (result != null)
            {
                companyStatutoryIdentityResponseDto.IsSuccessfulCompanyStatutory = true;
            }
            else
            {
                _logger.LogError("failed to update data {companyStatutoryIdentityResponseDto}" , companyStatutoryIdentityResponseDto.Errors);
                companyStatutoryIdentityResponseDto.Errors = new List<string>();
            }
            _logger.LogInformation("CompanyStatutoryUpdate in BAL end here ..{companyStatutoryIdentityResponseDto}", companyStatutoryIdentityResponseDto);

            return companyStatutoryIdentityResponseDto;
        }

        public async Task<bool> DeleteCompanyStatutory(Guid Id)
        {

            _logger.LogInformation("DeleteCompanyStatutory in BAL start here..");
            var CompanyStatutoryToDelet = await _CompanyStatutoryIdentity_DL.DeleteCompanyStatutory(Id);
            _logger.LogInformation("DeleteCompanyStatutory in BAL end  here with Response{CompanyStatutoryToDelet}..", CompanyStatutoryToDelet);

            return CompanyStatutoryToDelet != null;

            //   _companyservice_DL.Remove(CompanyToDelet);
            //await _companyService_DL.SaveChangesAsync();
        }
    }
}
