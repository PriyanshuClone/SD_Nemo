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
    public class CompanyBranchService_BL : ICompanyBranchService_BL
    {
        private readonly ICompanyBranchService_DL _CompanyBranchService_DL;
        private readonly IMapper _mapper;


        public CompanyBranchService_BL(ICompanyBranchService_DL CompanyBranchService_DL, IMapper mapper)
        {
            _CompanyBranchService_DL = CompanyBranchService_DL;
            _mapper = mapper;
        }

        public async Task<CompanyBranchResponseDto> CreateCompanyBranch(CompanyBrachRequestDto obj_CompanyBrachRequestDto)
        {
            var tblCompanyBranch = _mapper.Map<TblCompanyBranch>(obj_CompanyBrachRequestDto);
            var result = await _CompanyBranchService_DL.CreateCompanyBranch(tblCompanyBranch);
            CompanyBranchResponseDto CompanyBranchResponseDto = new CompanyBranchResponseDto();
            if (result != null)
            {
                CompanyBranchResponseDto.IsSuccessfulCompanyBranchCreate = true;
            }
            else
            {
                CompanyBranchResponseDto.Errors = new List<string>();
            }
            return CompanyBranchResponseDto;

        }


        public List<CompanyBrachRequestDto> CompanyBranchList()
        {
            List<TblCompanyBranch> CompanyBranchfromdb = _CompanyBranchService_DL.CompanyBranchList();
            List<CompanyBrachRequestDto> companyBrachRequestDto = _mapper.Map<List<CompanyBrachRequestDto>>(CompanyBranchfromdb);
            return companyBrachRequestDto;
        }


        public async Task<CompanyBrachRequestDto> CompanyBranchById(Guid GuidCompanyBranchId)
        {
            var companyBrachRequest = await _CompanyBranchService_DL.CompanyBranchById(GuidCompanyBranchId);
            CompanyBrachRequestDto companyBrachRequestDto = _mapper.Map<CompanyBrachRequestDto>(companyBrachRequest);
            return companyBrachRequestDto;
        }



        public async Task<CompanyBranchResponseDto> CompanyBranchUpdate(CompanyBrachRequestDto companyBrachRequestDto)
        {

            TblCompanyBranch tblCompanyBranch = _mapper.Map<TblCompanyBranch>(companyBrachRequestDto);

            var result = await _CompanyBranchService_DL.CompanyBranchUpdate(tblCompanyBranch);
            CompanyBranchResponseDto companyBranchResponseDto = new CompanyBranchResponseDto();
            if (result != null)
            {
                companyBranchResponseDto.IsSuccessfulCompanyBranchCreate = true;
            }
            else
            {
                companyBranchResponseDto.Errors = new List<string>();
            }
            return companyBranchResponseDto;
        }


        public async Task<bool> DeleteCompanyBranch(Guid GuidCompanyBranchId)
        {
            var CompanyBranchToDelet = await _CompanyBranchService_DL.DeleteCompanyBranch(GuidCompanyBranchId);
            return CompanyBranchToDelet != null;


        }





        // company branch deatail






        public async Task<CompanyBranchContactDetailResponseDto> CreateCompanyBranchContactDetail(CompanyBranchContactRequestDetailDto obj_CompanyBranchContactRequestDetailDto)
        {
            var tblCompanyBranchContactDetail = _mapper.Map<TblCompanyBranchContactDetail>(obj_CompanyBranchContactRequestDetailDto);
            var result = await _CompanyBranchService_DL.CreateCompanyBranchContactDetail(tblCompanyBranchContactDetail);
            CompanyBranchContactDetailResponseDto CompanyBranchContactDetailResponseDto = new CompanyBranchContactDetailResponseDto();
            if (result != null)
            {
                CompanyBranchContactDetailResponseDto.IsSuccessfulCompanyBranchDetailCreate = true;
            }
            else
            {
                CompanyBranchContactDetailResponseDto.Errors = new List<string>();
            }
            return CompanyBranchContactDetailResponseDto;

        }


        public List<CompanyBranchContactRequestDetailDto> CompanyBranchContactDetailList()
        {
            List<TblCompanyBranchContactDetail> CompanyBranchDetailfromdb = _CompanyBranchService_DL.CompanyBranchContactDetailList();
            List<CompanyBranchContactRequestDetailDto> companyBranchContactRequestDetailDto = _mapper.Map<List<CompanyBranchContactRequestDetailDto>>(CompanyBranchDetailfromdb);
            return companyBranchContactRequestDetailDto;
        }


        public async Task<CompanyBranchContactRequestDetailDto> CompanyBranchContactDetailById(Guid GuidCompanyBranchContactDetailsId)
        {
            var companyBranchContactRequestDetail = await _CompanyBranchService_DL.CompanyBranchContactDetailById(GuidCompanyBranchContactDetailsId);
            CompanyBranchContactRequestDetailDto companyBranchContactRequestDetailDto = _mapper.Map<CompanyBranchContactRequestDetailDto>(companyBranchContactRequestDetail);
            return companyBranchContactRequestDetailDto;
        }



        public async Task<CompanyBranchContactDetailResponseDto> CompanyBranchContactDetailUpdate(CompanyBranchContactRequestDetailDto companyBranchContactRequestDetailDto)
        {

            TblCompanyBranchContactDetail tblCompanyBranchContactDetail = _mapper.Map<TblCompanyBranchContactDetail>(companyBranchContactRequestDetailDto);

            var result = await _CompanyBranchService_DL.CompanyBranchContactDetailUpdate(tblCompanyBranchContactDetail);
            CompanyBranchContactDetailResponseDto companyBranchContactDetailResponseDto = new CompanyBranchContactDetailResponseDto();
            if (result != null)
            {
                companyBranchContactDetailResponseDto.IsSuccessfulCompanyBranchDetailCreate = true;
            }
            else
            {
                companyBranchContactDetailResponseDto.Errors = new List<string>();
            }
            return companyBranchContactDetailResponseDto;
        }


        public async Task<bool> DeleteCompanyBranchContactDetail(Guid GuidCompanyBranchContactDetailsId)
        {
            var CompanyBranchConatactToDelet = await _CompanyBranchService_DL.DeleteCompanyBranchContactDetail(GuidCompanyBranchContactDetailsId);
            return CompanyBranchConatactToDelet != null;


        }



    }
}
