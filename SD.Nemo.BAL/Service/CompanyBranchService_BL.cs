using AutoMapper;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<CompanyBranchService_BL> _logger;

        public CompanyBranchService_BL(ICompanyBranchService_DL CompanyBranchService_DL, IMapper mapper , ILogger<CompanyBranchService_BL> logger)
        {
            _CompanyBranchService_DL = CompanyBranchService_DL;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// this is creat branch
        /// </summary>
        /// <param name="obj_CompanyBrachRequestDto"></param>
        /// <returns></returns>
        public async Task<CompanyBranchResponseDto> CreateCompanyBranch(CompanyBrachRequestDto obj_CompanyBrachRequestDto)
        {
            _logger.LogInformation("CreateCompanyBranch  in Bl start here with Request{CompanyBrachRequestDto}", obj_CompanyBrachRequestDto);
            var tblCompanyBranch = _mapper.Map<CompanyBranch>(obj_CompanyBrachRequestDto);

            _logger.LogInformation("_CompanyBranchService_DL.CreateCompanyBranch start here..");
            var result = await _CompanyBranchService_DL.CreateCompanyBranch(tblCompanyBranch);

            CompanyBranchResponseDto CompanyBranchResponseDto = new CompanyBranchResponseDto();
            if (result != null)
            {
                CompanyBranchResponseDto.IsSuccessfulCompanyBranchCreate = true;
            }
            else
            {
                _logger.LogError("CreateCompanyBranch failed with errors: {Errors}", CompanyBranchResponseDto.Errors);
                CompanyBranchResponseDto.Errors = new List<string>();
            }

            _logger.LogInformation("CreateCompanyBranch  in Bl start here with Response{CompanyBranchResponseDto}", CompanyBranchResponseDto);

            return CompanyBranchResponseDto;

        }


        public List<CompanyBrachRequestDto> CompanyBranchList()
        {
            _logger.LogInformation("CompanyBranchList in  BAl start here..");


            _logger.LogInformation("_CompanyBranchService_DL.CompanyBranchList start here..");
            List<CompanyBranch> CompanyBranchfromdb = _CompanyBranchService_DL.CompanyBranchList();
            List<CompanyBrachRequestDto> companyBrachRequestDto = _mapper.Map<List<CompanyBrachRequestDto>>(CompanyBranchfromdb);

            _logger.LogInformation("CompanyBranchList in  BAl end here with response{companyBrachRequestDto}..", companyBrachRequestDto);

            return companyBrachRequestDto;
        }



        public List<CompanyBrachFildResponseDto> CompanyBranchListByCompanyGuid(Guid CompanyId)
        {
            _logger.LogInformation("CompanyBranchListByCompanyGuid In BAl start here ..");

            _logger.LogInformation("CompanyBranchListByCompanyGuid In DAl start here ..");
            List<CompanyBranch> CompanyBranchFromdb = _CompanyBranchService_DL.CompanyBranchListByCompanyGuid(CompanyId);
            List<CompanyBrachFildResponseDto> companyBrachFildResponseDtos = _mapper.Map<List<CompanyBrachFildResponseDto>>(CompanyBranchFromdb);

            _logger.LogInformation("CompanyBranchListByCompanyGuid In BAl end  here with response{companyBrachFildResponseDtos} ..", companyBrachFildResponseDtos);

            return companyBrachFildResponseDtos;
        }



        public async Task<CompanyBrachRequestDto> CompanyBranchById(Guid GuidCompanyBranchId)
        {
            _logger.LogInformation(" CompanyBranchById in BAL with {GuidCompanyBranchId}", GuidCompanyBranchId);

            _logger.LogInformation(" _CompanyBranchService_DL.CompanyBranchById start here..");
            var companyBrachRequest = await _CompanyBranchService_DL.CompanyBranchById(GuidCompanyBranchId);
            CompanyBrachRequestDto companyBrachRequestDto = _mapper.Map<CompanyBrachRequestDto>(companyBrachRequest);

            _logger.LogInformation(" CompanyBranchById in BAl with Response {companyBrachRequestDto}", companyBrachRequestDto);
            return companyBrachRequestDto;
        }



        public async Task<CompanyBranchResponseDto> CompanyBranchUpdate(CompanyBrachRequestDto companyBrachRequestDto)
        {

            _logger.LogInformation("CompanyBranchUpdate in BL with Request{companyBrachRequestDto}", companyBrachRequestDto);
            CompanyBranch tblCompanyBranch = _mapper.Map<CompanyBranch>(companyBrachRequestDto);


            _logger.LogInformation("_CompanyBranchService_DL.CompanyBranchUpdate start here...");
            var result = await _CompanyBranchService_DL.CompanyBranchUpdate(tblCompanyBranch);

            CompanyBranchResponseDto companyBranchResponseDto = new CompanyBranchResponseDto();
            if (result != null)
            {
                companyBranchResponseDto.IsSuccessfulCompanyBranchCreate = true;
            }
            else
            {
                _logger.LogError("failed to fetch data{companyBranchResponseDto.Errors}", companyBranchResponseDto.Errors);
                companyBranchResponseDto.Errors = new List<string>();
            }
            _logger.LogInformation("CompanyBranchUpdate in BL with Response{companyBrachRequestDto}", companyBrachRequestDto);
            return companyBranchResponseDto;
        }


        public async Task<bool> DeleteCompanyBranch(Guid GuidCompanyBranchId)
        {
            _logger.LogInformation(" DeleteCompanyBranch in BL with {GuidCompanyBranchId}", GuidCompanyBranchId);
            var CompanyBranchToDelet = await _CompanyBranchService_DL.DeleteCompanyBranch(GuidCompanyBranchId);
            _logger.LogInformation(" DeleteCompanyBranch in BL with  Response {CompanyBranchToDelet}", CompanyBranchToDelet);
            return CompanyBranchToDelet != null;


        }





        // company branch deatail






        public async Task<CompanyBranchContactDetailResponseDto> CreateCompanyBranchContactDetail(CompanyBranchContactRequestDetailDto obj_CompanyBranchContactRequestDetailDto)
        {
            _logger.LogInformation("CreateCompanyBranchContactDetail in BAl with request{CompanyBranchContactDetailResponseDto}", obj_CompanyBranchContactRequestDetailDto);
            var tblCompanyBranchContactDetail = _mapper.Map<CompanyBranchContactDetail>(obj_CompanyBranchContactRequestDetailDto);


            var result = await _CompanyBranchService_DL.CreateCompanyBranchContactDetail(tblCompanyBranchContactDetail);
            CompanyBranchContactDetailResponseDto CompanyBranchContactDetailResponseDto = new CompanyBranchContactDetailResponseDto();
            if (result != null)
            {
                CompanyBranchContactDetailResponseDto.IsSuccessfulCompanyBranchDetailCreate = true;
            }
            else
            {
                _logger.LogError("failed to create data{Errors}", CompanyBranchContactDetailResponseDto.Errors);
                CompanyBranchContactDetailResponseDto.Errors = new List<string>();
            }
            _logger.LogInformation("CreateCompanyBranchContactDetail in BAl with Response{CompanyBranchContactDetailResponseDto}", CompanyBranchContactDetailResponseDto);

            return CompanyBranchContactDetailResponseDto;

        }


        public List<CompanyBranchContactRequestDetailDto> CompanyBranchContactDetailList()
        {
            _logger.LogInformation("CompanyBranchContactDetailList in BAL  start here..");
            List<CompanyBranchContactDetail> CompanyBranchDetailfromdb = _CompanyBranchService_DL.CompanyBranchContactDetailList();
            List<CompanyBranchContactRequestDetailDto> companyBranchContactRequestDetailDto = _mapper.Map<List<CompanyBranchContactRequestDetailDto>>(CompanyBranchDetailfromdb);

            _logger.LogInformation("CompanyBranchContactDetailList in BAL  end here.. with Response{companyBranchContactRequestDetailDto}", companyBranchContactRequestDetailDto);
            return companyBranchContactRequestDetailDto;
        }



        public List<CompanyBranchContactRequestDetailDto> CompanyContactListByCompanyBranch(Guid CompanyBranchId)
        {
            _logger.LogInformation("CompanyContactListByCompanyBranch in BAL  start here..{CompanyBranchId}", CompanyBranchId);
            List<CompanyBranchContactDetail> CompanyBranchFromdb = _CompanyBranchService_DL.CompanyContactListByCompanyBranch(CompanyBranchId);
            List<CompanyBranchContactRequestDetailDto> companyBranchContactRequestDetailDto = _mapper.Map<List<CompanyBranchContactRequestDetailDto>>(CompanyBranchFromdb);

            _logger.LogInformation("CompanyContactListByCompanyBranch in BAL  start here..{companyBranchContactRequestDetailDto}", companyBranchContactRequestDetailDto);

            return companyBranchContactRequestDetailDto;
        }



        public async Task<CompanyBranchContactRequestDetailDto> CompanyBranchContactDetailById(Guid GuidCompanyBranchContactDetailsId)
        {
            _logger.LogInformation("CompanyBranchContactDetailById in BAL start here..");
            var companyBranchContactRequestDetail = await _CompanyBranchService_DL.CompanyBranchContactDetailById(GuidCompanyBranchContactDetailsId);
            CompanyBranchContactRequestDetailDto companyBranchContactRequestDetailDto = _mapper.Map<CompanyBranchContactRequestDetailDto>(companyBranchContactRequestDetail);


            _logger.LogInformation("CompanyBranchContactDetailById in BAL end  here with response{companyBranchContactRequestDetailDto}..", companyBranchContactRequestDetailDto);
            return companyBranchContactRequestDetailDto;
        }



        public async Task<CompanyBranchContactDetailResponseDto> CompanyBranchContactDetailUpdate(CompanyBranchContactRequestDetailDto companyBranchContactRequestDetailDto)
        {

            _logger.LogInformation("CompanyBranchContactDetailUpdate in controller start here ...with Request{CompanyBranchContactRequestDetailDto}", companyBranchContactRequestDetailDto);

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

            _logger.LogInformation("CompanyBranchContactDetailUpdate in controller end here ...with Response{companyBranchContactDetailResponseDto}", companyBranchContactDetailResponseDto);
            return companyBranchContactDetailResponseDto;
        }


        public async Task<bool> DeleteCompanyBranchContactDetail(Guid GuidCompanyBranchContactDetailsId)
        {
            _logger.LogInformation("DeleteCompanyBranchContactDetail in BAL start here ");
            var CompanyBranchConatactToDelet = await _CompanyBranchService_DL.DeleteCompanyBranchContactDetail(GuidCompanyBranchContactDetailsId);

            _logger.LogInformation("DeleteCompanyBranchContactDetail in BAL end here .. ");
            return CompanyBranchConatactToDelet != null;


        }


        //BranchAddress..........................x.............................x...............................x...................................x


        public async Task<CompanyBranchResponseDto> CreateCompanyBranchAddress(BranchAddressDetailDto obj_CompanyBrachRequestDto)
        {
            _logger.LogInformation("CreateCompanyBranchAddress in BAL with Request{obj_CompanyBrachRequestDto}", obj_CompanyBrachRequestDto);
            var tblCompanyBranch = _mapper.Map<BranchAddressDetail>(obj_CompanyBrachRequestDto);
            var result = await _CompanyBranchService_DL.CreateCompanyBranchAddress(tblCompanyBranch);
            CompanyBranchResponseDto CompanyBranchResponseDto = new CompanyBranchResponseDto();
            if (result != null)
            {
                CompanyBranchResponseDto.IsSuccessfulCompanyBranchCreate = true;
            }
            else
            {
                _logger.LogError("failed to create data{Errors}", CompanyBranchResponseDto.Errors);
                CompanyBranchResponseDto.Errors = new List<string>();
            }

            _logger.LogInformation("CreateCompanyBranchAddress in BAL with Response{CompanyBranchResponseDto}", CompanyBranchResponseDto);

            return CompanyBranchResponseDto;

        }


        public List<BranchAddressDetailDto> CompanyBranchAddressList()
        {
            _logger.LogInformation("CompanyBranchAddressList in BL start here.");
            List<BranchAddressDetail> CompanyBranchfromdb = _CompanyBranchService_DL.CompanyBranchAddressList();
            List<BranchAddressDetailDto> companyBrachRequestDto = _mapper.Map<List<BranchAddressDetailDto>>(CompanyBranchfromdb);

            _logger.LogInformation("CompanyBranchAddressList in BL end here with response.{companyBrachRequestDto}", companyBrachRequestDto);

            return companyBrachRequestDto;
        }



        public List<BranchAddressDetailFieldDto> CompanyBranchAddressListByBranchid(Guid BranchId)
        {
            _logger.LogInformation("CompanyBranchAddressListByBranchid in BL start here.");
            List<BranchAddressDetail> CompanyBranchFromdb = _CompanyBranchService_DL.CompanyBranchAddressListByBranchid(BranchId);
            List<BranchAddressDetailFieldDto> branchAddressDetailFieldDtos = _mapper.Map<List<BranchAddressDetailFieldDto>>(CompanyBranchFromdb);

            _logger.LogInformation("CompanyBranchAddressListByBranchid in BL end  here. with Response{branchAddressDetailFieldDtos}", branchAddressDetailFieldDtos);

            return branchAddressDetailFieldDtos;
        }



        public async Task<BranchAddressDetailDto> CompanyBranchAddressById(Guid GuidBranchAddressId)
        {
            _logger.LogInformation("CompanyBranchAddressById in BL start here.");

            var companyBrachRequest = await _CompanyBranchService_DL.CompanyBranchAddressById(GuidBranchAddressId);
            BranchAddressDetailDto companyBrachRequestDto = _mapper.Map<BranchAddressDetailDto>(companyBrachRequest);

            _logger.LogInformation("CompanyBranchAddressById in BL end here with response{companyBrachRequestDto}.", companyBrachRequestDto);

            return companyBrachRequestDto;
        }



        public async Task<CompanyBranchResponseDto> CompanyBranchAddressUpdate(BranchAddressDetailDto companyBrachRequestDto)
        {

            _logger.LogInformation("CompanyBranchAddressUpdate in BL start here with Request{BranchAddressDetailDto}.", companyBrachRequestDto);
            BranchAddressDetail tblCompanyBranch = _mapper.Map<BranchAddressDetail>(companyBrachRequestDto);

            var result = await _CompanyBranchService_DL.CompanyBranchAddressUpdate(tblCompanyBranch);
            CompanyBranchResponseDto companyBranchResponseDto = new CompanyBranchResponseDto();
            if (result != null)
            {
                companyBranchResponseDto.IsSuccessfulCompanyBranchCreate = true;
            }
            else
            {
                _logger.LogError("failed to data {companyBranchResponseDto}", companyBranchResponseDto.Errors);
                companyBranchResponseDto.Errors = new List<string>();
            }

            _logger.LogInformation("CompanyBranchAddressUpdate in BL end here with Response{companyBranchResponseDto}.", companyBranchResponseDto);

            return companyBranchResponseDto;
        }


        public async Task<bool> DeleteCompanyBranchAddress(Guid GuidBranchAddressId)
        {
            _logger.LogInformation("DeleteCompanyBranchAddress in Bl start here..");
            var CompanyBranchToDelet = await _CompanyBranchService_DL.DeleteCompanyBranchAddress(GuidBranchAddressId);

            _logger.LogInformation("DeleteCompanyBranchAddress in Bl start here..{CompanyBranchToDelet}", CompanyBranchToDelet);
            return CompanyBranchToDelet != null;


        }



    }
}
