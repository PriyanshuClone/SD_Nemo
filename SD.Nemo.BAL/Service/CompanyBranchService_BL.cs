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
    public class CompanyBranchService_BL : ICompanyBranchService_BL
    {
        private readonly ICompanyBranchService_DL _CompanyBranchService_DL;
        private readonly IMapper _mapper;


        public CompanyBranchService_BL(ICompanyBranchService_DL CompanyBranchService_DL, IMapper mapper)
        {
            _CompanyBranchService_DL = CompanyBranchService_DL;
            _mapper = mapper;
        }

        /// <summary>
        /// this is creat branch
        /// </summary>
        /// <param name="obj_CompanyBrachRequestDto"></param>
        /// <returns></returns>
        public async Task<CompanyBranchResponseDto> CreateCompanyBranch(CompanyBrachRequestDto obj_CompanyBrachRequestDto)
        {
            var tblCompanyBranch = _mapper.Map<CompanyBranch>(obj_CompanyBrachRequestDto);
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
            List<CompanyBranch> CompanyBranchfromdb = _CompanyBranchService_DL.CompanyBranchList();
            List<CompanyBrachRequestDto> companyBrachRequestDto = _mapper.Map<List<CompanyBrachRequestDto>>(CompanyBranchfromdb);
            return companyBrachRequestDto;
        }



        public List<CompanyBrachFildResponseDto> CompanyBranchListByCompanyGuid(Guid CompanyId)
        {
            List<CompanyBranch> CompanyBranchFromdb = _CompanyBranchService_DL.CompanyBranchListByCompanyGuid(CompanyId);
            List<CompanyBrachFildResponseDto> companyBrachFildResponseDtos = _mapper.Map<List<CompanyBrachFildResponseDto>>(CompanyBranchFromdb);
            return companyBrachFildResponseDtos;
        }



        public async Task<CompanyBrachRequestDto> CompanyBranchById(Guid GuidCompanyBranchId)
        {
            var companyBrachRequest = await _CompanyBranchService_DL.CompanyBranchById(GuidCompanyBranchId);
            CompanyBrachRequestDto companyBrachRequestDto = _mapper.Map<CompanyBrachRequestDto>(companyBrachRequest);
            return companyBrachRequestDto;
        }



        public async Task<CompanyBranchResponseDto> CompanyBranchUpdate(CompanyBrachRequestDto companyBrachRequestDto)
        {

            CompanyBranch tblCompanyBranch = _mapper.Map<CompanyBranch>(companyBrachRequestDto);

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
            var tblCompanyBranchContactDetail = _mapper.Map<CompanyBranchContactDetail>(obj_CompanyBranchContactRequestDetailDto);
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
            List<CompanyBranchContactDetail> CompanyBranchDetailfromdb = _CompanyBranchService_DL.CompanyBranchContactDetailList();
            List<CompanyBranchContactRequestDetailDto> companyBranchContactRequestDetailDto = _mapper.Map<List<CompanyBranchContactRequestDetailDto>>(CompanyBranchDetailfromdb);
            return companyBranchContactRequestDetailDto;
        }



        public List<CompanyBranchContactRequestDetailDto> CompanyContactListByCompanyBranch(Guid CompanyBranchId)
        {
            List<CompanyBranchContactDetail> CompanyBranchFromdb = _CompanyBranchService_DL.CompanyContactListByCompanyBranch(CompanyBranchId);
            List<CompanyBranchContactRequestDetailDto> companyBranchContactRequestDetailDto = _mapper.Map<List<CompanyBranchContactRequestDetailDto>>(CompanyBranchFromdb);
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

            CompanyBranchContactDetail tblCompanyBranchContactDetail = _mapper.Map<CompanyBranchContactDetail>(companyBranchContactRequestDetailDto);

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


        //BranchAddress..........................x.............................x...............................x...................................x


        public async Task<CompanyBranchResponseDto> CreateCompanyBranchAddress(BranchAddressDetailDto obj_CompanyBrachRequestDto)
        {
            var tblCompanyBranch = _mapper.Map<BranchAddressDetail>(obj_CompanyBrachRequestDto);
            var result = await _CompanyBranchService_DL.CreateCompanyBranchAddress(tblCompanyBranch);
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


        public List<BranchAddressDetailDto> CompanyBranchAddressList()
        {
            List<BranchAddressDetail> CompanyBranchfromdb = _CompanyBranchService_DL.CompanyBranchAddressList();
            List<BranchAddressDetailDto> companyBrachRequestDto = _mapper.Map<List<BranchAddressDetailDto>>(CompanyBranchfromdb);
            return companyBrachRequestDto;
        }



        public List<BranchAddressDetailFieldDto> CompanyBranchAddressListByBranchid(Guid BranchId)
        {
            List<BranchAddressDetail> CompanyBranchFromdb = _CompanyBranchService_DL.CompanyBranchAddressListByBranchid(BranchId);
            List<BranchAddressDetailFieldDto> branchAddressDetailFieldDtos = _mapper.Map<List<BranchAddressDetailFieldDto>>(CompanyBranchFromdb);
            return branchAddressDetailFieldDtos;
        }



        public async Task<BranchAddressDetailDto> CompanyBranchAddressById(Guid GuidBranchAddressId)
        {
            var companyBrachRequest = await _CompanyBranchService_DL.CompanyBranchAddressById(GuidBranchAddressId);
            BranchAddressDetailDto companyBrachRequestDto = _mapper.Map<BranchAddressDetailDto>(companyBrachRequest);
            return companyBrachRequestDto;
        }



        public async Task<CompanyBranchResponseDto> CompanyBranchAddressUpdate(BranchAddressDetailDto companyBrachRequestDto)
        {

            BranchAddressDetail tblCompanyBranch = _mapper.Map<BranchAddressDetail>(companyBrachRequestDto);

            var result = await _CompanyBranchService_DL.CompanyBranchAddressUpdate(tblCompanyBranch);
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


        public async Task<bool> DeleteCompanyBranchAddress(Guid GuidBranchAddressId)
        {
            var CompanyBranchToDelet = await _CompanyBranchService_DL.DeleteCompanyBranchAddress(GuidBranchAddressId);
            return CompanyBranchToDelet != null;


        }



    }
}
