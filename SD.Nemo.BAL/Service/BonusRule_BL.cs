using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class BonusRule_BL : IBonusRule_BL
    {


        private readonly IBonusRule_DL _BonusRule_DL;
        private readonly IMapper _mapper;


        public BonusRule_BL(IBonusRule_DL BonusRule_DL, IMapper mapper)
        {
            _BonusRule_DL = BonusRule_DL;
            _mapper = mapper;
        }

        public async Task<BonusRuleResponse> CreateBonusRule(BonusRuleDto obj_BonusRuleDto)
        {
            var bonusRule = _mapper.Map<BonusRule>(obj_BonusRuleDto);
            var result = await _BonusRule_DL.CreateBonusRule(bonusRule);
            BonusRuleResponse bonusRuleResponse = new BonusRuleResponse();
            if (result != null)
            {
                bonusRuleResponse.IsSuccessfulBonusRule = true;
            }
            else
            {
                bonusRuleResponse.Errors = new List<string>();
            }
            return bonusRuleResponse;

        }

        public List<BonusRuleDto> BonusRuleList()
        {
            List<BonusRule> BonusRulefromdb = _BonusRule_DL.BonusRuleList();
            List<BonusRuleDto> bonusRuleDtos = _mapper.Map<List<BonusRuleDto>>(BonusRulefromdb);
            return bonusRuleDtos;
        }

        public async Task<BonusRuleDto> BonusRuleById(Guid guidBonusRuleId)
        {
            var bonusRuleDto = await _BonusRule_DL.BonusRuleById(guidBonusRuleId);
            BonusRuleDto bonusRuleDto1 = _mapper.Map<BonusRuleDto>(bonusRuleDto);
            return bonusRuleDto1;
        }

        public async Task<BonusRuleResponse> BonusRuleUpdate(BonusRuleDto bonusRuleDto)
        {
            BonusRule bonusRule = _mapper.Map<BonusRule>(bonusRuleDto);

            var result = await _BonusRule_DL.BonusRuleUpdate(bonusRule);
            BonusRuleResponse bonusRuleResponse = new BonusRuleResponse();
            if (result != null)
            {
                bonusRuleResponse.IsSuccessfulBonusRule = true;
            }
            else
            {
                bonusRuleResponse.Errors = new List<string>();
            }
            return bonusRuleResponse;
        }

        public async Task<bool> DeleteBonusRule(Guid guidBonusRuleId)
        {
            var BonusRuleToDelet = await _BonusRule_DL.DeleteBonusRule(guidBonusRuleId);
            return BonusRuleToDelet != null;
        }

    }
}
