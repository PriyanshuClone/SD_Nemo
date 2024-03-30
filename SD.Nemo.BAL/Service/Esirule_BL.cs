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
    public class Esirule_BL : IEsirule_BL
    {

        private readonly IEsirule_DL _Esirule_DL;
        private readonly IMapper _mapper;


        public Esirule_BL(IEsirule_DL Esirule_DL, IMapper mapper)
        {
            _Esirule_DL = Esirule_DL;
            _mapper = mapper;
        }

        public async Task<EsiruleResponseDto> CreateEsirule(EsiruleDto obj_EsiruleDto)
        {
            var esiruleDto = _mapper.Map<Esirule>(obj_EsiruleDto);

            var result = await _Esirule_DL.CreateEsirule(esiruleDto);

            EsiruleResponseDto esiruleResponse = new EsiruleResponseDto();

            if (result != null)
            {
                esiruleResponse.IsSuccessfulEsirule = true;
            }
            else
            {
                esiruleResponse.Errors = new List<string>();
            }
            return esiruleResponse;
        }

        public List<EsiruleFildeResponseDto> EsiruleList()
        {
            List<Esirule> Esirulefromdb = _Esirule_DL.EsiruleList();
            List<EsiruleFildeResponseDto> esiruleFildeResponseDtos = _mapper.Map<List<EsiruleFildeResponseDto>>(Esirulefromdb);
            return esiruleFildeResponseDtos;
        }

        public async Task<EsiruleFildeResponseDto> EsiruleById(Guid GuidEsiruleById)
        {
            var Esirule = await _Esirule_DL.EsiruleById(GuidEsiruleById);
            EsiruleFildeResponseDto esiruleFildeResponseDto = _mapper.Map<EsiruleFildeResponseDto>(Esirule);
            return esiruleFildeResponseDto;
        }

        public async Task<EsiruleResponseDto> EsiruleByUpdate(EsiruleDto esiruleDto)
        {
            Esirule esirule = _mapper.Map<Esirule>(esiruleDto);

            var result = await _Esirule_DL.EsiruleByUpdate(esirule);
            EsiruleResponseDto esiruleResponse = new EsiruleResponseDto();
            if (result != null)
            {
                esiruleResponse.IsSuccessfulEsirule = true;
            }
            else
            {
                esiruleResponse.Errors = new List<string>();
            }
            return esiruleResponse;
        }

        public async Task<bool> DeleteEsirule(Guid GuidEsiruleById)
        {
            var DeleteEsirule = await _Esirule_DL.DeleteEsirule(GuidEsiruleById);
            return DeleteEsirule != null;


        }

    }
}
