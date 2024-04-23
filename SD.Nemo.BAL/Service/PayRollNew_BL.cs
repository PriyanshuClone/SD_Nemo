using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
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

        private readonly IPayHeadGroup_DL _PayHeadGroup_DL;
        private readonly IPayHeadGroupMapping_DL _PayHeadGroupMapping_DL;
        private readonly IMapper _mapper;
        private readonly IPayHead_DL _PayHead_DL;
        private readonly IPayHeadDetail_DL _PayHeadDetail_DL;
        private readonly IPayHeadCalculation_DL _PayHeadCalculation_DL;

        public PayRollNew_BL(IMapper mapper, IPayHeadGroup_DL PayHeadGroup_DL, IPayHeadGroupMapping_DL PayHeadGroupMapping_DL, IPayHead_DL payHead_DL, IPayHeadDetail_DL payHeadDetail_DL, IPayHeadCalculation_DL payHeadCalculation_DL)
        {
            _mapper = mapper;
            _PayHeadGroup_DL = PayHeadGroup_DL;
            _PayHeadGroupMapping_DL = PayHeadGroupMapping_DL;
            _PayHead_DL = payHead_DL;
            _PayHeadDetail_DL = payHeadDetail_DL;
            _PayHeadCalculation_DL = payHeadCalculation_DL;
        }


        ///CreatePayHeadAndDetailCommon..................x...................................x..........................................x.....................................x


        public async Task<PayHeadResponseDto> CreatePayHeadAndDetailCommon(PayHeadCommonDto obj_PayHeadCommonDto)
        {
            var payHead = _mapper.Map<PayHead>(obj_PayHeadCommonDto);
            var payHeadDetail = _mapper.Map<PayHeadDetail>(obj_PayHeadCommonDto);
            var payHeadCalculation = _mapper.Map<PayHeadCalculation>(obj_PayHeadCommonDto);



            var resultpayHead = await _PayHead_DL.CreatePayHeadAndDetailCommon(payHead);
            payHeadDetail.PayHeadId = resultpayHead.PayHeadId;
            var resultspayHeadDetail = await _PayHeadDetail_DL.CreatePayHeadAndDetailCommon(payHeadDetail);
            payHeadCalculation.PayHeadId = resultpayHead.PayHeadId;
            payHeadCalculation.PayHeadDetailId = resultspayHeadDetail.PayHeadDetailId;
            var resultspayHeadCalCulation = await _PayHeadCalculation_DL.CreatePayHeadAndDetailCommon(payHeadCalculation);



            PayHeadResponseDto payHeadResponseDto = new PayHeadResponseDto();
            if (resultpayHead != null || resultspayHeadDetail != null || resultspayHeadCalCulation != null)
            {
                payHeadResponseDto.IsSuccessfulPayHead = true;
            }
            else
            {
                payHeadResponseDto.Errors = new List<string>();
            }
            return payHeadResponseDto;

        }

        ///payheadcommanuodate...................x.........................................x...........................................x.................................x


        public async Task<PayHeadResponseDto> PayHeadCommanUpdate(PayHeadCommonDto payHeadCommonDto)
        {
            //PayHead payHead = _mapper.Map<PayHead>(payHeadDto);
            PayHead payHead = _mapper.Map<PayHead>(payHeadCommonDto);
            PayHeadDetail payHeadDetail = _mapper.Map<PayHeadDetail>(payHeadCommonDto);
            PayHeadCalculation payHeadCalculation = _mapper.Map<PayHeadCalculation>(payHeadCommonDto);

            //var result = await _PayRoll_DL.PayHeadCommanUpdate(payHead);
            var resultpayHead = await _PayHead_DL.PayHeadCommanUpdate(payHead);
            payHeadDetail.PayHeadId = resultpayHead.PayHeadId;
            var resultspayHeadDetail = await _PayHeadDetail_DL.PayHeadCommanUpdate(payHeadDetail);
            payHeadCalculation.PayHeadId = resultpayHead.PayHeadId;
            payHeadCalculation.PayHeadDetailId = resultspayHeadDetail.PayHeadDetailId;
            var resultspayHeadCalCulation = await _PayHeadCalculation_DL.PayHeadCommanUpdate(payHeadCalculation);



            PayHeadResponseDto payHeadResponse = new PayHeadResponseDto();
            if (resultpayHead != null || resultspayHeadDetail != null|| resultspayHeadCalCulation != null)
            {
                payHeadResponse.IsSuccessfulPayHead = true;
            }
            else
            {
                payHeadResponse.Errors = new List<string>();
            }
            return payHeadResponse;
        }




        public async Task<PayHeadFieldResponseList> PayHeadCommanByCalculationId(Guid guidPayHeadCalCulationId)
        {
            var payheadrequest = await _PayHeadCalculation_DL.PayHeadCommanByCalculationId(guidPayHeadCalCulationId);
            PayHeadFieldResponseList payHeadFieldResponse = _mapper.Map<PayHeadFieldResponseList>(payheadrequest);
            return payHeadFieldResponse;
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
