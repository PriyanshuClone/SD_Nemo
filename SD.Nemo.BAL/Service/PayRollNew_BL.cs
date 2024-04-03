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
    public class PayRollNew_BL : IPayRollNew_BL
    {
        private readonly IPayHeadTemplate_DL _PayHeadTemplate_DL;
        private readonly IPayHeadTemplateDetail_DL _PayHeadTemplateDetail_DL;
        private readonly IMapper _mapper;


        public PayRollNew_BL(IMapper mapper, IPayHeadTemplate_DL PayHeadTemplate_DL, IPayHeadTemplateDetail_DL PayHeadTemplateDetail_DL)
        {
            _mapper = mapper;
            _PayHeadTemplate_DL = PayHeadTemplate_DL;
            _PayHeadTemplateDetail_DL = PayHeadTemplateDetail_DL;
        }

        public async Task<PayHeadResponseDto> CreatePayRollComman(PayHeadCommonDto obj_PayHeadCommanDto)
        {
            var payHeadTemplate = _mapper.Map<PayHeadTemplate>(obj_PayHeadCommanDto);
            var payHeadTemplateDetail = _mapper.Map<PayHeadTemplateDetail>(obj_PayHeadCommanDto);


            var resultsPayHeadTemplate = await _PayHeadTemplate_DL.CreatePayRollComman(payHeadTemplate);
            payHeadTemplateDetail.PayHeadTemplateId= resultsPayHeadTemplate.PayHeadTemplateId;
            var resultesPayHeadTemplateDetail = await _PayHeadTemplateDetail_DL.CreatePayRollComman(payHeadTemplateDetail);


            PayHeadResponseDto payHeadResponse = new PayHeadResponseDto();
            if (resultsPayHeadTemplate != null || resultesPayHeadTemplateDetail != null)
            {
                payHeadResponse.IsSuccessfulPayHead = true;
            }
            else
            {
                payHeadResponse.Errors = new List<string>();
            }
            return payHeadResponse;

        }


    }
}
