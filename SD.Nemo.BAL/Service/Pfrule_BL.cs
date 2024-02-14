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
    public class Pfrule_BL : IPfrule_BL
    {

        private readonly IPfrule_DL _Pfrule_DL;
        private readonly IMapper _mapper;


        public Pfrule_BL(IPfrule_DL Pfrule_DL, IMapper mapper)
        {
            _Pfrule_DL = Pfrule_DL;
            _mapper = mapper;
        }

        public async Task<PfruleResponse> CreatePfrule(PfruleDto obj_PfruleDto)
        {
            var pfrule = _mapper.Map<Pfrule>(obj_PfruleDto);
            var result = await _Pfrule_DL.CreatePfrule(pfrule);
            PfruleResponse pfruleResponse = new PfruleResponse();
            if (result != null)
            {
                pfruleResponse.IsSuccessfulPfruleResponse = true;
            }
            else
            {
                pfruleResponse.Errors = new List<string>();
            }
            return pfruleResponse;
        }

        public List<PfruleFieldResponseDto> PfruleList()
        {
            List<Pfrule> pfruleDtosfromdb = _Pfrule_DL.PfruleList();
            List<PfruleFieldResponseDto> pfruleFieldResponseDtos = _mapper.Map<List<PfruleFieldResponseDto>>(pfruleDtosfromdb);
            return pfruleFieldResponseDtos;
        }

        public async Task<PfruleFieldResponseDto> PfruleById(Guid GuidPfrule)
        {
            var pfrule = await _Pfrule_DL.PfruleById(GuidPfrule);
            PfruleFieldResponseDto pfruleFieldResponseDto = _mapper.Map<PfruleFieldResponseDto>(pfrule);
            return pfruleFieldResponseDto;
        }

        public async Task<PfruleResponse> PfruleByUpdate(PfruleDto pfruleDto)
        {
            Pfrule pfrule = _mapper.Map<Pfrule>(pfruleDto);

            var result = await _Pfrule_DL.PfruleByUpdate(pfrule);
            PfruleResponse pfruleResponse = new PfruleResponse();
            if (result != null)
            {
                pfruleResponse.IsSuccessfulPfruleResponse = true;
            }
            else
            {
                pfruleResponse.Errors = new List<string>();
            }
            return pfruleResponse;
        }

        public async Task<bool> DeletePfrule(Guid GuidPfrule)
        {
            var DeletepfruleResponse = await _Pfrule_DL.DeletePfrule(GuidPfrule);
            return DeletepfruleResponse != null;


        }

    }
}
