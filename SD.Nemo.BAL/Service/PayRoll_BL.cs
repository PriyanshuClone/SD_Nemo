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


        ///// payheadtemplate...............x........................x.............x........x..



        public async Task<PayHeadTemplateResponseDto> CreatePayHeadTemplate(PayHeadTemplateDto obj_PayHeadTemplateDto)
        {
            var payHeadTemplate = _mapper.Map<PayHeadTemplate>(obj_PayHeadTemplateDto);
            var result = await _PayRoll_DL.CreatePayHeadTemplate(payHeadTemplate);
            PayHeadTemplateResponseDto payHeadTemplateResponse = new PayHeadTemplateResponseDto();
            if (result != null)
            {
                payHeadTemplateResponse.IsSuccessPayHeadTemplate = true;
            }
            else
            {
                payHeadTemplateResponse.Errors = new List<string>();
            }
            return payHeadTemplateResponse;

        }

        public List<PayHeadTemplateDto> PayHeadTemplateList()
        {
            List<PayHeadTemplate> PayHeadfromdb = _PayRoll_DL.PayHeadTemplateList();
            List<PayHeadTemplateDto> payHeadTemplateDtos = _mapper.Map<List<PayHeadTemplateDto>>(PayHeadfromdb);
            return payHeadTemplateDtos;
        }

        public async Task<PayHeadTemplateDto> PayHeadTemplateById(Guid guidPayHeadTemplateId)
        {
            var payheadrequest = await _PayRoll_DL.PayHeadTemplateById(guidPayHeadTemplateId);
            PayHeadTemplateDto payHeadTemplateDto = _mapper.Map<PayHeadTemplateDto>(payheadrequest);
            return payHeadTemplateDto;
        }

        public async Task<PayHeadTemplateResponseDto> PayHeadTemplateUpdate(PayHeadTemplateDto payHeadTemplateDto)
        {
            PayHeadTemplate payHeadTemplate = _mapper.Map<PayHeadTemplate>(payHeadTemplateDto);

            var result = await _PayRoll_DL.PayHeadTemplateUpdate(payHeadTemplate);
            PayHeadTemplateResponseDto payHeadTemplateResponse = new PayHeadTemplateResponseDto();
            if (result != null)
            {
                payHeadTemplateResponse.IsSuccessPayHeadTemplate = true;
            }
            else
            {
                payHeadTemplateResponse.Errors = new List<string>();
            }
            return payHeadTemplateResponse;
        }

        public async Task<bool> DeletePayHeadTemplate(Guid guidPayHeadTemplateId)
        {
            var PayHeadTemplateToDelet = await _PayRoll_DL.DeletePayHeadTemplate(guidPayHeadTemplateId);
            return PayHeadTemplateToDelet != null;

        }




        /////PayHeadTemplateDetail...............................x....................x.....................x....................x



        public async Task<PayHeadTemplateDetailResponseDto> CreatePayHeadTemplateDetail(PayHeadTemplateDetailDto obj_PayHeadTemplateDetailDto)
        {
            var payHeadTemplateDetail = _mapper.Map<PayHeadTemplateDetail>(obj_PayHeadTemplateDetailDto);
            var result = await _PayRoll_DL.CreatePayHeadTemplateDetail(payHeadTemplateDetail);
            PayHeadTemplateDetailResponseDto payHeadTemplateDetailResponseDto = new PayHeadTemplateDetailResponseDto();
            if (result != null)
            {
                payHeadTemplateDetailResponseDto.IsSuccessPayHeadTemplateDetail = true;
            }
            else
            {
                payHeadTemplateDetailResponseDto.Errors = new List<string>();
            }
            return payHeadTemplateDetailResponseDto;

        }

        public List<PayHeadTemplateDetailDto> PayHeadTemplateDetailList()
        {
            List<PayHeadTemplateDetail> PayHeadDetailfromdb = _PayRoll_DL.PayHeadTemplateDetailList();
            List<PayHeadTemplateDetailDto> payHeadTemplateDetailDtos = _mapper.Map<List<PayHeadTemplateDetailDto>>(PayHeadDetailfromdb);
            return payHeadTemplateDetailDtos;
        }

        public async Task<PayHeadTemplateDetailDto> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId)
        {
            var payheadTemplateDetailrequest = await _PayRoll_DL.PayHeadTemplateDetailById(guidPayHeadTemplateDetailId);
            PayHeadTemplateDetailDto payHeadTemplateDetail = _mapper.Map<PayHeadTemplateDetailDto>(payheadTemplateDetailrequest);
            return payHeadTemplateDetail;
        }

        public async Task<PayHeadTemplateDetailResponseDto> PayHeadTemplateDetailUpdate(PayHeadTemplateDetailDto payHeadTemplateDetailDto)
        {
            PayHeadTemplateDetail payHeadTemplateDetail = _mapper.Map<PayHeadTemplateDetail>(payHeadTemplateDetailDto);

            var result = await _PayRoll_DL.PayHeadTemplateDetailUpdate(payHeadTemplateDetail);
            PayHeadTemplateDetailResponseDto payheadTemplateDetailResponseDto = new PayHeadTemplateDetailResponseDto();
            if (result != null)
            {
                payheadTemplateDetailResponseDto.IsSuccessPayHeadTemplateDetail = true;
            }
            else
            {
                payheadTemplateDetailResponseDto.Errors = new List<string>();
            }
            return payheadTemplateDetailResponseDto;
        }

        public async Task<bool> DeletePayHeadTemplateDetail(Guid guidPayHeadTemplateDetailId)
        {
            var PayHeadTemplateDetailToDelet = await _PayRoll_DL.DeletePayHeadTemplateDetail(guidPayHeadTemplateDetailId);
            return PayHeadTemplateDetailToDelet != null;

        }





        /////EmployeeMonthlyPay...............................x....................x.....................x....................x



        public async Task<EmployeeMonthlyPayResponseDto> CreateEmployeeMonthlyPay(EmployeeMonthlyPayDto obj_employeeMonthlyPayDto)
        {
            var employeeMonthlyPay = _mapper.Map<EmployeeMonthlyPay>(obj_employeeMonthlyPayDto);
            var result = await _PayRoll_DL.CreateEmployeeMonthlyPay(employeeMonthlyPay);
            EmployeeMonthlyPayResponseDto employeeMonthlyPayResponse = new EmployeeMonthlyPayResponseDto();
            if (result != null)
            {
                employeeMonthlyPayResponse.IsSuccessfulEmployeeMonthlyPay = true;
            }
            else
            {
                employeeMonthlyPayResponse.Errors = new List<string>();
            }
            return employeeMonthlyPayResponse;

        }

        public List<EmployeeMonthlyPayDto> EmployeeMonthlyPayList()
        {
            List<EmployeeMonthlyPay> EmployeeMonthlyPayfromdb = _PayRoll_DL.EmployeeMonthlyPayList();
            List<EmployeeMonthlyPayDto> employeeMonthlyPayDtos = _mapper.Map<List<EmployeeMonthlyPayDto>>(EmployeeMonthlyPayfromdb);
            return employeeMonthlyPayDtos;
        }

        public async Task<EmployeeMonthlyPayDto> EmployeeMonthlyPayById(Guid guidEmployeeMonthlyPayId)
        {
            var EmployeeMonthlyPayrequest = await _PayRoll_DL.EmployeeMonthlyPayById(guidEmployeeMonthlyPayId);
            EmployeeMonthlyPayDto employeeMonthlyPayDto = _mapper.Map<EmployeeMonthlyPayDto>(EmployeeMonthlyPayrequest);
            return employeeMonthlyPayDto;
        }

        public async Task<EmployeeMonthlyPayResponseDto> EmployeeMonthlyPayUpdate(EmployeeMonthlyPayDto employeeMonthlyPayDto)
        {
            EmployeeMonthlyPay employeeMonthlyPay = _mapper.Map<EmployeeMonthlyPay>(employeeMonthlyPayDto);

            var result = await _PayRoll_DL.EmployeeMonthlyPayUpdate(employeeMonthlyPay);
            EmployeeMonthlyPayResponseDto employeeMonthlyPayResponse = new EmployeeMonthlyPayResponseDto();
            if (result != null)
            {
                employeeMonthlyPayResponse.IsSuccessfulEmployeeMonthlyPay = true;
            }
            else
            {
                employeeMonthlyPayResponse.Errors = new List<string>();
            }
            return employeeMonthlyPayResponse;
        }

        public async Task<bool> DeleteEmployeeMonthlyPay(Guid guidEmployeeMonthlyPayId)
        {
            var EmployeeMonthlyPayToDelet = await _PayRoll_DL.DeleteEmployeeMonthlyPay(guidEmployeeMonthlyPayId);
            return EmployeeMonthlyPayToDelet != null;

        }




        ///  /////EmployeeMonthlyPay...............................x....................x.....................x....................x



        public async Task<PayHeadDeductionResponse> CreatePayHeadDeduction(PayHeadDeductionDto obj_PayHeadDeductionDto)
        {
            var payHeadDeduction = _mapper.Map<PayHeadDeduction>(obj_PayHeadDeductionDto);
            var result = await _PayRoll_DL.CreatePayHeadDeduction(payHeadDeduction);
            PayHeadDeductionResponse payHeadDeductionResponse = new PayHeadDeductionResponse();
            if (result != null)
            {
                payHeadDeductionResponse.IsSuccessfulPayHeadDeduction = true;
            }
            else
            {
                payHeadDeductionResponse.Errors = new List<string>();
            }
            return payHeadDeductionResponse;

        }

        public List<PayHeadDeductionDto> PayHeadDeductionList()
        {
            List<PayHeadDeduction> payHeadDeductionfromdb = _PayRoll_DL.PayHeadDeductionList();
            List<PayHeadDeductionDto> payHeadDeductionDtos = _mapper.Map<List<PayHeadDeductionDto>>(payHeadDeductionfromdb);
            return payHeadDeductionDtos;
        }

        public async Task<PayHeadDeductionDto> PayHeadDeductionById(Guid guidPayHeadDeductionId)
        {
            var PayHeadDeductionrequest = await _PayRoll_DL.PayHeadDeductionById(guidPayHeadDeductionId);
            PayHeadDeductionDto payHeadDeductionDto = _mapper.Map<PayHeadDeductionDto>(PayHeadDeductionrequest);
            return payHeadDeductionDto;
        }

        public async Task<PayHeadDeductionResponse> PayHeadDeductionUpdate(PayHeadDeductionDto payHeadDeductionDto)
        {
            PayHeadDeduction payHeadDeduction = _mapper.Map<PayHeadDeduction>(payHeadDeductionDto);

            var result = await _PayRoll_DL.PayHeadDeductionUpdate(payHeadDeduction);
            PayHeadDeductionResponse payHeadDeductionResponse = new PayHeadDeductionResponse();
            if (result != null)
            {
                payHeadDeductionResponse.IsSuccessfulPayHeadDeduction = true;
            }
            else
            {
                payHeadDeductionResponse.Errors = new List<string>();
            }
            return payHeadDeductionResponse;
        }

        public async Task<bool> DeletePayHeadDeduction(Guid guidPayHeadDeductionId)
        {
            var payHeadDeductionToDelet = await _PayRoll_DL.DeletePayHeadDeduction(guidPayHeadDeductionId);
            return payHeadDeductionToDelet != null;

        }


    }
}
