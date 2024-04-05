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

        public PayRollNew_BL(IMapper mapper, IPayHeadGroup_DL PayHeadGroup_DL, IPayHeadGroupMapping_DL PayHeadGroupMapping_DL)
        {
            _mapper = mapper;
            _PayHeadGroup_DL = PayHeadGroup_DL;
            _PayHeadGroupMapping_DL = PayHeadGroupMapping_DL;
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
