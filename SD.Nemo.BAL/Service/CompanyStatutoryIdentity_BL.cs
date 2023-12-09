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
    public class CompanyStatutoryIdentity_BL : ICompanyStatutoryIdentity_BL
    {
        private readonly ICompanyStatutoryIdentity_DL _CompanyStatutoryIdentity_DL;
        private readonly IMapper _mapper;


        public CompanyStatutoryIdentity_BL(ICompanyStatutoryIdentity_DL CompanyStatutoryIdentity_DL, IMapper mapper)
        {
            _CompanyStatutoryIdentity_DL = CompanyStatutoryIdentity_DL;
            _mapper = mapper;
        }

        public async Task<CompanyStatutoryIdentityResponseDto> CreateCompanyStatutoryIdentity(CompanyStatutoryIdentityDto obj_CompanyStatutoryIdentityDto)
        {
            var company = _mapper.Map<CompanyStatutoryIdentity>(obj_CompanyStatutoryIdentityDto);
            var result = await _CompanyStatutoryIdentity_DL.CreateCompanyStatutoryIdentity(company);
            CompanyStatutoryIdentityResponseDto companyStatutoryIdentityResponseDto = new CompanyStatutoryIdentityResponseDto();
            if (result != null)
            {
                companyStatutoryIdentityResponseDto.IsSuccessfulCompanyStatutory = true;
            }
            else
            {
                companyStatutoryIdentityResponseDto.Errors = new List<string>();
            }
            return companyStatutoryIdentityResponseDto;

        }

        public List<CompanyStatutoryIdentityDto> CompanyStatutoryList()
        {
            List<CompanyStatutoryIdentity> CompanyStatutoryfromdb = _CompanyStatutoryIdentity_DL.CompanyStatutoryList();
            List<CompanyStatutoryIdentityDto> companyStatutoryIdentityDto = _mapper.Map<List<CompanyStatutoryIdentityDto>>(CompanyStatutoryfromdb);
            return companyStatutoryIdentityDto;
        }


        public List<CompanyStatutoryIdentityDto> CompanyStatutoryListByCompanyBranchId(Guid CompanyBranchId)
        {
            List<CompanyStatutoryIdentity> CompanyStatutoryFromdb = _CompanyStatutoryIdentity_DL.CompanyStatutoryListByCompanyBranchId(CompanyBranchId);
            List<CompanyStatutoryIdentityDto> companyStatutoryIdentityDto = _mapper.Map<List<CompanyStatutoryIdentityDto>>(CompanyStatutoryFromdb);
            return companyStatutoryIdentityDto;
        }



        public async Task<CompanyStatutoryIdentityDto> CompanyStatutoryById(Guid Id)
        {
            var companyStatutoryrequest = await _CompanyStatutoryIdentity_DL.CompanyStatutoryById(Id);
            CompanyStatutoryIdentityDto companyStatutoryIdentityDto = _mapper.Map<CompanyStatutoryIdentityDto>(companyStatutoryrequest);
            return companyStatutoryIdentityDto;
        }

        public async Task<CompanyStatutoryIdentityResponseDto> CompanyStatutoryUpdate(CompanyStatutoryIdentityDto companyStatutoryIdentityDto)
        {
            CompanyStatutoryIdentity companyStatutoryIdentity = _mapper.Map<CompanyStatutoryIdentity>(companyStatutoryIdentityDto);

            var result = await _CompanyStatutoryIdentity_DL.CompanyStatutoryUpdate(companyStatutoryIdentity);
            CompanyStatutoryIdentityResponseDto companyStatutoryIdentityResponseDto = new CompanyStatutoryIdentityResponseDto();
            if (result != null)
            {
                companyStatutoryIdentityResponseDto.IsSuccessfulCompanyStatutory = true;
            }
            else
            {
                companyStatutoryIdentityResponseDto.Errors = new List<string>();
            }
            return companyStatutoryIdentityResponseDto;
        }

        public async Task<bool> DeleteCompanyStatutory(Guid Id)
        {
            var CompanyStatutoryToDelet = await _CompanyStatutoryIdentity_DL.DeleteCompanyStatutory(Id);
            return CompanyStatutoryToDelet != null;

            //   _companyservice_DL.Remove(CompanyToDelet);
            //await _companyService_DL.SaveChangesAsync();
        }
    }
}
