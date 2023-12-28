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
    public class UtilityFinancialYear_BL : IUtilityFinancialYear_BL
    {
        private readonly IUtilityFinancialYear_DL _UtilityFinancialYear_DL;
        private readonly IMapper _mapper;


        public UtilityFinancialYear_BL(IUtilityFinancialYear_DL UtilityFinancialYear_DL, IMapper mapper)
        {
            _UtilityFinancialYear_DL = UtilityFinancialYear_DL;
            _mapper = mapper;
        }

        public async Task<UtilityFinancialYearResponse> CreateUtilityFinancialYear(UtilityFinancialYearDto obj_UtilityFinancialYearDto)
        {
            var utilityFinancialYear = _mapper.Map<UtilityFinancialYear>(obj_UtilityFinancialYearDto);
            var result = await _UtilityFinancialYear_DL.CreateUtilityFinancialYear(utilityFinancialYear);
            UtilityFinancialYearResponse utilityFinancialYearResponse = new UtilityFinancialYearResponse();
            if (result != null)
            {
                utilityFinancialYearResponse.IsSuccessfulUtilityFinancialYear = true;
            }
            else
            {
                utilityFinancialYearResponse.Errors = new List<string>();
            }
            return utilityFinancialYearResponse;

        }

        public List<UtilityFinancialYearDto> UtilityFinancialYearList()
        {
            List<UtilityFinancialYear> UtilityFinancialYearfromdb = _UtilityFinancialYear_DL.UtilityFinancialYearList();
            List<UtilityFinancialYearDto> utilityFinancialYearDtos = _mapper.Map<List<UtilityFinancialYearDto>>(UtilityFinancialYearfromdb);
            return utilityFinancialYearDtos;
        }

        public async Task<UtilityFinancialYearDto> UtilityFinancialYearById(Guid guidUtilityFinancialYearId)
        {
            var UtilityFinancialYearDtorequest = await _UtilityFinancialYear_DL.UtilityFinancialYearById(guidUtilityFinancialYearId);
            UtilityFinancialYearDto utilityFinancialYearDto = _mapper.Map<UtilityFinancialYearDto>(UtilityFinancialYearDtorequest);
            return utilityFinancialYearDto;
        }

        public async Task<UtilityFinancialYearResponse> UtilityFinancialYearUpdate(UtilityFinancialYearDto utilityFinancialYearDto)
        {
            UtilityFinancialYear utilityFinancialYear = _mapper.Map<UtilityFinancialYear>(utilityFinancialYearDto);

            var result = await _UtilityFinancialYear_DL.UtilityFinancialYearUpdate(utilityFinancialYear);
            UtilityFinancialYearResponse utilityFinancialYearResponse = new UtilityFinancialYearResponse();
            if (result != null)
            {
                utilityFinancialYearResponse.IsSuccessfulUtilityFinancialYear = true;
            }
            else
            {
                utilityFinancialYearResponse.Errors = new List<string>();
            }
            return utilityFinancialYearResponse;
        }

        public async Task<bool> DeleteUtilityFinancialYear(Guid guidUtilityFinancialYearId)
        {
            var deleteUtilityFinancialYear = await _UtilityFinancialYear_DL.DeleteUtilityFinancialYear(guidUtilityFinancialYearId);
            return deleteUtilityFinancialYear != null;

        }
    }
}
