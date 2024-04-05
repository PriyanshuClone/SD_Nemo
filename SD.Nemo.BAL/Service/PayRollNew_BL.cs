using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class PayRollNew_BL : IPayRollNew_BL
    {

        private readonly IPayHead_DL _PayHead_DL;
        
        private readonly IPayHeadTemplate_DL _PayHeadTemplate_DL;
        private readonly IPayHeadTemplateDetail_DL _PayHeadTemplateDetail_DL;
        private readonly IPayHeadGroup_DL _PayHeadGroup_DL;
        private readonly IPayHeadGroupMapping_DL _PayHeadGroupMapping_DL;
        private readonly IMapper _mapper;


        public PayRollNew_BL(IMapper mapper, IPayHead_DL PayHead_DL, IPayHeadTemplate_DL PayHeadTemplate_DL, IPayHeadTemplateDetail_DL PayHeadTemplateDetail_DL, IPayHeadGroup_DL PayHeadGroup_DL, IPayHeadGroupMapping_DL PayHeadGroupMapping_DL )
        {
            _PayHead_DL = PayHead_DL; 
            _mapper = mapper;
            _PayHeadTemplate_DL = PayHeadTemplate_DL;
            _PayHeadTemplateDetail_DL = PayHeadTemplateDetail_DL;
            _PayHeadGroup_DL = PayHeadGroup_DL;
            _PayHeadGroupMapping_DL = PayHeadGroupMapping_DL;
        }

        public async Task<PayHeadResponseDto> CreatePayRollComman(PayHeadCommonDto obj_PayHeadCommanDto)
        {
            var payHead = _mapper.Map<PayHead>(obj_PayHeadCommanDto);
            var payHeadTemplate = _mapper.Map<PayHeadTemplate>(obj_PayHeadCommanDto);
            var payHeadTemplateDetail = _mapper.Map<PayHeadTemplateDetail>(obj_PayHeadCommanDto);


            var resultPayHead = await _PayHead_DL.CreatePayRollComman(payHead);
            payHeadTemplateDetail.PayHeadId = resultPayHead.PayHeadId;
            var resultsPayHeadTemplate = await _PayHeadTemplate_DL.CreatePayRollComman(payHeadTemplate);
            payHeadTemplateDetail.PayHeadTemplateId= resultsPayHeadTemplate.PayHeadTemplateId;
            var resultesPayHeadTemplateDetail = await _PayHeadTemplateDetail_DL.CreatePayRollComman(payHeadTemplateDetail);


            PayHeadResponseDto payHeadResponse = new PayHeadResponseDto();
            if (resultPayHead != null || resultsPayHeadTemplate != null || resultesPayHeadTemplateDetail != null)
            {
                payHeadResponse.IsSuccessfulPayHead = true;
            }
            else
            {
                payHeadResponse.Errors = new List<string>();
            }
            return payHeadResponse;

        }



        ///payheadgroupcomman..................x...................................x..........................................x.....................................x


        public async Task<PayHeadGroupResponse> CreatePayheadGroupComman(PayHeadGroupCommanDto obj_PayHeadGroupCommanDto)
        {
            var payHeadGroup = _mapper.Map<PayHeadGroup>(obj_PayHeadGroupCommanDto);
            var payHeadGroupMapping = _mapper.Map<PayHeadGroupMapping>(obj_PayHeadGroupCommanDto);


            var resultpayHeadGroup = await _PayHeadGroup_DL.CreatePayheadGroupComman(payHeadGroup);
            payHeadGroupMapping.PayHeadGroupId = resultpayHeadGroup.PayHeadGroupId;
            var resultspayHeadGroupMapping = await _PayHeadGroupMapping_DL.CreatePayheadGroupComman(payHeadGroupMapping);


            PayHeadGroupResponse payHeadGroupResponse = new PayHeadGroupResponse();
            if (resultpayHeadGroup != null || resultspayHeadGroupMapping != null )
            {
                payHeadGroupResponse.IsSuccessfulPayHeadGroup = true;
            }
            else
            {
                payHeadGroupResponse.Errors = new List<string>();
            }
            return payHeadGroupResponse;

        }




    }
}
