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
    public class PayRoll_BL : IPayRoll_BL
    {

        private readonly IPayRoll_DL _PayRoll_DL;
        private readonly IMapper _mapper;


        public PayRoll_BL(IPayRoll_DL PayRoll_DL, IMapper mapper)
        {
            _PayRoll_DL = PayRoll_DL;
            _mapper = mapper;
        }

        public async Task<PayHeadResponseDto> CreatePayHead(PayHeadDto obj_payHeadDto)
        {
            var payHead = _mapper.Map<PayHead>(obj_payHeadDto);
            var result = await _PayRoll_DL.CreatePayHead(payHead);
            PayHeadResponseDto payHeadResponse = new PayHeadResponseDto();
            if (result != null)
            {
                payHeadResponse.IsSuccessfulPayHead = true;
            }
            else
            {
                payHeadResponse.Errors = new List<string>();
            }
            return payHeadResponse;

        }

        public List<PayHeadDto> PayHeadList()
        {
            List<PayHead> PayHeadfromdb = _PayRoll_DL.PayHeadList();
            List<PayHeadDto> payHeadDtos = _mapper.Map<List<PayHeadDto>>(PayHeadfromdb);
            return payHeadDtos;
        }

        public async Task<PayHeadDto> PayHeadById(Guid guidPayHeadId)
        {
            var payheadrequest = await _PayRoll_DL.PayHeadById(guidPayHeadId);
            PayHeadDto payHeadDto = _mapper.Map<PayHeadDto>(payheadrequest);
            return payHeadDto;
        }

        public async Task<PayHeadResponseDto> PayHeadUpdate(PayHeadDto payHeadDto)
        {
            PayHead payHead = _mapper.Map<PayHead>(payHeadDto);

            var result = await _PayRoll_DL.PayHeadUpdate(payHead);
            PayHeadResponseDto payHeadResponse = new PayHeadResponseDto();
            if (result != null)
            {
                payHeadResponse.IsSuccessfulPayHead = true;
            }
            else
            {
                payHeadResponse.Errors = new List<string>();
            }
            return payHeadResponse;
        }

        public async Task<bool> DeletePayHead(Guid guidPayHeadId)
        {
            var PayHeadToDelet = await _PayRoll_DL.DeletePayHead(guidPayHeadId);
            return PayHeadToDelet != null;

        }




    }
}
