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
    public class CompanyTaxDeductor_BL : ICompanyTaxDeductor_BL
    {

        private readonly ICompanyTaxDeductor_DL _CompanyTaxDeductor_DL;
        private readonly IMapper _mapper;


        public CompanyTaxDeductor_BL(ICompanyTaxDeductor_DL CompanyTaxDeductor_DL, IMapper mapper)
        {
            _CompanyTaxDeductor_DL = CompanyTaxDeductor_DL;
            _mapper = mapper;
        }

        public async Task<CompanyTaxDeductorResponseDto> CreatCompanyTaxDeductor(CompanyTaxDeductorDto obj_CompanyTaxDeductorDto)
        {
            var companyTaxDeductor = _mapper.Map<CompanyTaxDeductor>(obj_CompanyTaxDeductorDto);
            var result = await _CompanyTaxDeductor_DL.CreatCompanyTaxDeductor(companyTaxDeductor);
            CompanyTaxDeductorResponseDto companyTaxDeductorResponse = new CompanyTaxDeductorResponseDto();
            if (result != null)
            {
                companyTaxDeductorResponse.IsSuccessfulCompanyTaxDeductor = true;
            }
            else
            {
                companyTaxDeductorResponse.Errors = new List<string>();
            }
            return companyTaxDeductorResponse;

        }

        public List<CompanyTaxDeductorDto> CompanyTaxDeductorList()
        {
            List<CompanyTaxDeductor> Companyfromdb = _CompanyTaxDeductor_DL.CompanyTaxDeductorList();
            List<CompanyTaxDeductorDto> companyTaxDeductorDtos = _mapper.Map<List<CompanyTaxDeductorDto>>(Companyfromdb);
            return companyTaxDeductorDtos;
        }

        public async Task<CompanyTaxDeductorDto> CompanyTaxDeductorById(Guid guidCompanyTaxDeductorId)
        {
            var companytaxDeductorrequest = await _CompanyTaxDeductor_DL.CompanyTaxDeductorById(guidCompanyTaxDeductorId);
            CompanyTaxDeductorDto companyTaxDeductorDto = _mapper.Map<CompanyTaxDeductorDto>(companytaxDeductorrequest);
            return companyTaxDeductorDto;
        }

        public async Task<CompanyTaxDeductorResponseDto> CompanyTaxDeductorUpdate(CompanyTaxDeductorDto companyTaxDeductorDto)
        {
            CompanyTaxDeductor companyTaxDeductor = _mapper.Map<CompanyTaxDeductor>(companyTaxDeductorDto);

            var result = await _CompanyTaxDeductor_DL.CompanyTaxDeductorUpdate(companyTaxDeductor);
            CompanyTaxDeductorResponseDto companyTaxDeductorResponse = new CompanyTaxDeductorResponseDto();
            if (result != null)
            {
                companyTaxDeductorResponse.IsSuccessfulCompanyTaxDeductor = true;
            }
            else
            {
                companyTaxDeductorResponse.Errors = new List<string>();
            }
            return companyTaxDeductorResponse;
        }

        public async Task<bool> DeleteTaxDeductorCompany(Guid guidCompanyTaxDeductorId)
        {
            var CompanyTaxDeductorToDelet = await _CompanyTaxDeductor_DL.DeleteTaxDeductorCompany(guidCompanyTaxDeductorId);
            return CompanyTaxDeductorToDelet != null;

       
        }


    }
}
