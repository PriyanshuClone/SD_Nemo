using AutoMapper;
using SD.Nemo.BAL.DtoModels;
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
    public class GratuityRule_BL
    {

        private readonly IGratuityRule_DL _GratuityRule_DL;
        private readonly IMapper _mapper;


        public GratuityRule_BL(IGratuityRule_DL GratuityRule_DL, IMapper mapper)
        {
            _GratuityRule_DL = GratuityRule_DL;
            _mapper = mapper;
        }

        public async Task<GratuityRuleResponse> CreateGratuityRule(GratuityRuleDto obj_GratuityRuleDto)
        {
            var gratuityRule = _mapper.Map<GratuityRule>(obj_GratuityRuleDto);
            var result = await _GratuityRule_DL.CreateGratuityRule(gratuityRule);
            GratuityRuleResponse gratuityRuleResponse = new GratuityRuleResponse();
            if (result != null)
            {
                gratuityRuleResponse.IsSuccessfulGratuityRule = true;
            }
            else
            {
                gratuityRuleResponse.Errors = new List<string>();
            }
            return gratuityRuleResponse;

        }

        public List<GratuityRuleDto> GratuityRuleList()
        {
            List<GratuityRule> GratuityRulefromdb = _GratuityRule_DL.GratuityRuleList();
            List<GratuityRuleDto> gratuityRuleDtos = _mapper.Map<List<GratuityRuleDto>>(GratuityRulefromdb);
            return gratuityRuleDtos;
        }

        public async Task<GratuityRuleDto> GratuityRuleById(Guid guidCompanyId)
        {
            var GratuityRulerequest = await _GratuityRule_DL.GratuityRuleById(guidCompanyId);
            GratuityRuleDto gratuityRuleDto = _mapper.Map<GratuityRuleDto>(GratuityRulerequest);
            return gratuityRuleDto;
        }

        public async Task<GratuityRuleResponse> GratuityRuleUpdate(GratuityRuleDto gratuityRuleDto)
        {
            GratuityRule gratuityRule = _mapper.Map<GratuityRule>(gratuityRuleDto);

            var result = await _GratuityRule_DL.GratuityRuleUpdate(gratuityRule);
            GratuityRuleResponse gratuityRuleResponse = new GratuityRuleResponse();
            if (result != null)
            {
                gratuityRuleResponse.IsSuccessfulGratuityRule = true;
            }
            else
            {
                gratuityRuleResponse.Errors = new List<string>();
            }
            return gratuityRuleResponse;
        }

        public async Task<bool> DeleteGratuityRule(Guid guidCompanyId)
        {
            var GratuityRuleToDelet = await _GratuityRule_DL.DeleteGratuityRule(guidCompanyId);
            return GratuityRuleToDelet != null;

          
        }

    }
}
