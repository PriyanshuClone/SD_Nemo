using AutoMapper;
using Microsoft.Extensions.Logging;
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
    public class CompanyTaxDeductor_BL : ICompanyTaxDeductor_BL
    {

        private readonly ICompanyTaxDeductor_DL _CompanyTaxDeductor_DL;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyTaxDeductor_BL> _logger;


        public CompanyTaxDeductor_BL(ICompanyTaxDeductor_DL CompanyTaxDeductor_DL, IMapper mapper , ILogger<CompanyTaxDeductor_BL> logger)
        {
            _CompanyTaxDeductor_DL = CompanyTaxDeductor_DL;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CompanyTaxDeductorResponseDto> CreatCompanyTaxDeductor(CompanyTaxDeductorDto obj_CompanyTaxDeductorDto)
        {
            _logger.LogInformation("CreatCompanyTaxDeductor in   BAL start here with Request{CompanyTaxDeductorDto}", obj_CompanyTaxDeductorDto);
            var companyTaxDeductor = _mapper.Map<CompanyTaxDeductor>(obj_CompanyTaxDeductorDto);
            var result = await _CompanyTaxDeductor_DL.CreatCompanyTaxDeductor(companyTaxDeductor);
            CompanyTaxDeductorResponseDto companyTaxDeductorResponse = new CompanyTaxDeductorResponseDto();
            if (result != null)
            {
                companyTaxDeductorResponse.IsSuccessfulCompanyTaxDeductor = true;
            }
            else
            {
                _logger.LogError("failed to create data {companyTaxDeductorResponse.Errors}", companyTaxDeductorResponse.Errors);
                companyTaxDeductorResponse.Errors = new List<string>();
            }

            _logger.LogInformation("CreatCompanyTaxDeductor in   BAL end here with REsponse{companyTaxDeductorResponse}", companyTaxDeductorResponse);
            return companyTaxDeductorResponse;

        }

        public List<CompanyTaxDeductorDto> CompanyTaxDeductorList(Guid BranchId)
        {
            _logger.LogInformation("CompanyTaxDeductorList in BAl start here.. ");
            List<CompanyTaxDeductor> Companyfromdb = _CompanyTaxDeductor_DL.CompanyTaxDeductorList(BranchId);
            List<CompanyTaxDeductorDto> companyTaxDeductorDtos = _mapper.Map<List<CompanyTaxDeductorDto>>(Companyfromdb);
            
            _logger.LogInformation("CompanyTaxDeductorList in BAl end here with response{companyTaxDeductorDtos}.. ", companyTaxDeductorDtos);

            return companyTaxDeductorDtos;
        }

        public async Task<CompanyTaxDeductorDto> CompanyTaxDeductorById(Guid guidCompanyTaxDeductorId)
        {
            _logger.LogInformation("CompanyTaxDeductorById in BAL start here with {guidCompanyTaxDeductorId}", guidCompanyTaxDeductorId);
            var companytaxDeductorrequest = await _CompanyTaxDeductor_DL.CompanyTaxDeductorById(guidCompanyTaxDeductorId);
            CompanyTaxDeductorDto companyTaxDeductorDto = _mapper.Map<CompanyTaxDeductorDto>(companytaxDeductorrequest);

            _logger.LogInformation("CompanyTaxDeductorById in BAL end here with {companyTaxDeductorDto}", companyTaxDeductorDto);

            return companyTaxDeductorDto;
        }

        public async Task<CompanyTaxDeductorResponseDto> CompanyTaxDeductorUpdate(CompanyTaxDeductorDto companyTaxDeductorDto)
        {

            _logger.LogInformation("CompanyTaxDeductorUpdate in BAl start here.. with Request{CompanyTaxDeductorDto} ", companyTaxDeductorDto);
            CompanyTaxDeductor companyTaxDeductor = _mapper.Map<CompanyTaxDeductor>(companyTaxDeductorDto);

            var result = await _CompanyTaxDeductor_DL.CompanyTaxDeductorUpdate(companyTaxDeductor);
            CompanyTaxDeductorResponseDto companyTaxDeductorResponse = new CompanyTaxDeductorResponseDto();
            if (result != null)
            {
                companyTaxDeductorResponse.IsSuccessfulCompanyTaxDeductor = true;
            }
            else
            {
                _logger.LogError("failed to update data {companyTaxDeductorResponse}", companyTaxDeductorResponse.Errors);
                companyTaxDeductorResponse.Errors = new List<string>();
            }

            _logger.LogInformation("CompanyTaxDeductorUpdate in BAl end here.. with Request{companyTaxDeductorResponse} ", companyTaxDeductorResponse);

            return companyTaxDeductorResponse;
        }

        public async Task<bool> DeleteTaxDeductorCompany(Guid guidCompanyTaxDeductorId)
        {
            _logger.LogInformation("DeleteTaxDeductorCompany in BAl start here{guidCompanyTaxDeductorId}", guidCompanyTaxDeductorId);
            var CompanyTaxDeductorToDelet = await _CompanyTaxDeductor_DL.DeleteTaxDeductorCompany(guidCompanyTaxDeductorId);

            _logger.LogInformation("DeleteTaxDeductorCompany in BAl end here{CompanyTaxDeductorToDelet}", CompanyTaxDeductorToDelet);

            return CompanyTaxDeductorToDelet != null;

       
        }


    }
}
