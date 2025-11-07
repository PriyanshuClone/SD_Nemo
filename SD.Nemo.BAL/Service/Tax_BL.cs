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
    public class Tax_BL : ITax_BL
    {

        private readonly ITax_DL _Tax_DL;
        private readonly IMapper _mapper;


        public Tax_BL(ITax_DL Tax_DL, IMapper mapper)
        {
            _Tax_DL = Tax_DL;
            _mapper = mapper;
        }
        //........................................x.............................................x......................................x........................................x........................x
        public async Task<ProfessionalTaxResponse> CreateTDSStandardDeduction(TDSStandardDeductionDto obj_ProfessionalTax)
        {
            var professionalTax = _mapper.Map<TDSStandardDeduction>(obj_ProfessionalTax);
            var result = await _Tax_DL.CreateTDSStandardDeduction(professionalTax);
            ProfessionalTaxResponse professionalTaxResponse = new ProfessionalTaxResponse();
            if (result != null)
            {
                professionalTaxResponse.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                professionalTaxResponse.Errors = new List<string>();
            }
            return professionalTaxResponse;

        }

        public List<TDSStandardDeductionDto> TDSStandardDeductionList()
        {
            List<TDSStandardDeduction> ProfessionalTaxfromdb = _Tax_DL.TDSStandardDeductionList();
            List<TDSStandardDeductionDto> professionalTaxDtos = _mapper.Map<List<TDSStandardDeductionDto>>(ProfessionalTaxfromdb);
            return professionalTaxDtos;
        }

        public async Task<TDSStandardDeductionDto> TDSStandardDeductionListById(Guid TDSStandardDeductionID)
        {
            var ProfessionalTaxrequest = await _Tax_DL.TDSStandardDeductionListById(TDSStandardDeductionID);
            TDSStandardDeductionDto professionalTaxDto = _mapper.Map<TDSStandardDeductionDto>(ProfessionalTaxrequest);
            return professionalTaxDto;
        }

        public async Task<ProfessionalTaxResponse> TDSStandardDeductionUpdate(TDSStandardDeductionDto professionalTaxDto)
        {
            TDSStandardDeduction professionalTax = _mapper.Map<TDSStandardDeduction>(professionalTaxDto);

            var result = await _Tax_DL.TDSStandardDeductionUpdate(professionalTax);
            ProfessionalTaxResponse professionalTaxResponse = new ProfessionalTaxResponse();
            if (result != null)
            {
                professionalTaxResponse.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                professionalTaxResponse.Errors = new List<string>();
            }
            return professionalTaxResponse;
        }



        //........................................x.............................................x......................................x........................................x........................x

        public async Task<ProfessionalTaxResponse> CreateProfessionalTax(ProfessionalTaxDto obj_ProfessionalTax)
        {
            var professionalTax = _mapper.Map<ProfessionalTax>(obj_ProfessionalTax);
            var result = await _Tax_DL.CreateProfessionalTax(professionalTax);
            ProfessionalTaxResponse professionalTaxResponse = new ProfessionalTaxResponse();
            if (result != null)
            {
                professionalTaxResponse.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                professionalTaxResponse.Errors = new List<string>();
            }
            return professionalTaxResponse;

        }

        public List<ProfessionalTaxDto> ProfessionalTaxList()
        {
            List<ProfessionalTax> ProfessionalTaxfromdb = _Tax_DL.ProfessionalTaxList();
            List<ProfessionalTaxDto> professionalTaxDtos = _mapper.Map<List<ProfessionalTaxDto>>(ProfessionalTaxfromdb);
            return professionalTaxDtos;
        }

        public async Task<ProfessionalTaxDto> ProfessionalTaxById(Guid guidprofessionalTaxId)
        {
            var ProfessionalTaxrequest = await _Tax_DL.ProfessionalTaxById(guidprofessionalTaxId);
            ProfessionalTaxDto professionalTaxDto = _mapper.Map<ProfessionalTaxDto>(ProfessionalTaxrequest);
            return professionalTaxDto;
        }

        public async Task<ProfessionalTaxResponse> ProfessionalTaxUpdate(ProfessionalTaxDto professionalTaxDto)
        {
            ProfessionalTax professionalTax = _mapper.Map<ProfessionalTax>(professionalTaxDto);

            var result = await _Tax_DL.ProfessionalTaxUpdate(professionalTax);
            ProfessionalTaxResponse professionalTaxResponse = new ProfessionalTaxResponse();
            if (result != null)
            {
                professionalTaxResponse.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                professionalTaxResponse.Errors = new List<string>();
            }
            return professionalTaxResponse;
        }

        public async Task<bool> DeleteProfessionalTax(Guid guidprofessionalTaxId)
        {
            var professionalTaxToDelet = await _Tax_DL.DeleteProfessionalTax(guidprofessionalTaxId);
            return professionalTaxToDelet != null;

         
        }


        /////



        public async Task<ProfessionalTaxSlabResponse> CreateProfessionalTaxSlab(ProfessionalTaxSlabDto obj_ProfessionalTaxSlabDto)
        {
            var professionalTaxSlab = _mapper.Map<ProfessionalTaxSlab>(obj_ProfessionalTaxSlabDto);
            var result = await _Tax_DL.CreateProfessionalTaxSlab(professionalTaxSlab);
            ProfessionalTaxSlabResponse professionalTaxSlabResponse = new ProfessionalTaxSlabResponse();
            if (result != null)
            {
                professionalTaxSlabResponse.IsSuccessfulProfessionalTaxSlab = true;
            }
            else
            {
                professionalTaxSlabResponse.Errors = new List<string>();
            }
            return professionalTaxSlabResponse;

        }

        public List<ProfessionalTaxSlabDto> ProfessionalTaxSlabList()
        {
            List<ProfessionalTaxSlab> ProfessionalTaxSlabfromdb = _Tax_DL.ProfessionalTaxSlabList();
            List<ProfessionalTaxSlabDto> professionalTaxSlabDtos = _mapper.Map<List<ProfessionalTaxSlabDto>>(ProfessionalTaxSlabfromdb);
            return professionalTaxSlabDtos;
        }

        public async Task<ProfessionalTaxSlabDto> ProfessionalTaxSlabById(Guid guidprofessionalTaxSlabId)
        {
            var ProfessionalTaxSlabrequest = await _Tax_DL.ProfessionalTaxSlabById(guidprofessionalTaxSlabId);
            ProfessionalTaxSlabDto professionalTaxSlabDto = _mapper.Map<ProfessionalTaxSlabDto>(ProfessionalTaxSlabrequest);
            return professionalTaxSlabDto;
        }

        public async Task<ProfessionalTaxSlabResponse> ProfessionalTaxSlabUpdate(ProfessionalTaxSlabDto professionalTaxSlabDto)
        {
            ProfessionalTaxSlab professionalTaxSlab = _mapper.Map<ProfessionalTaxSlab>(professionalTaxSlabDto);

            var result = await _Tax_DL.ProfessionalTaxSlabUpdate(professionalTaxSlab);
            ProfessionalTaxSlabResponse professionalTaxSlabResponse = new ProfessionalTaxSlabResponse();
            if (result != null)
            {
                professionalTaxSlabResponse.IsSuccessfulProfessionalTaxSlab = true;
            }
            else
            {
                professionalTaxSlabResponse.Errors = new List<string>();
            }
            return professionalTaxSlabResponse;
        }

        public async Task<bool> DeleteProfessionalTaxSlab(Guid guidprofessionalTaxSlabId)
        {
            var professionalTaxSlabToDelet = await _Tax_DL.DeleteProfessionalTaxSlab(guidprofessionalTaxSlabId);
            return professionalTaxSlabToDelet != null;


        }

    }
}
