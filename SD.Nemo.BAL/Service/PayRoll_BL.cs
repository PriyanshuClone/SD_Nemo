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


    public class PayRoll_BL : IPayRoll_BL
    {
        public readonly IPayRoll_DL _payroll_DL;
        public readonly IMapper _mapper;

        public PayRoll_BL(IPayRoll_DL payroll_DL, IMapper mapper)
        {
            _payroll_DL = payroll_DL;
            _mapper = mapper;
        }

        //EmployeeEsiDetail

        public async Task<EmployeeEsiDetailResponseDto> CreateEmployeeEsiDetail(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail)
        {
            var tblEmployeeEsiDetail = _mapper.Map<EmployeeEsiDetail>(UserForEmployeeEsiDetail);
            var result = await _payroll_DL.CreateEmployeeEsiDetail(tblEmployeeEsiDetail);
            EmployeeEsiDetailResponseDto employeeEsiDetailResponseDto = new EmployeeEsiDetailResponseDto();
            if (result != null)
            {
                employeeEsiDetailResponseDto.IsSuccessfulEmployeeEsiDetail = true;
            }
            else
            {
                employeeEsiDetailResponseDto.Errors = new List<string>();
            }
            return employeeEsiDetailResponseDto;
        }

        public List<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsList()
        {
            List<EmployeeEsiDetail> Employeefromdb = _payroll_DL.EmployeeEsiDetailsList();
            List<EmployeeEsiDetailRequestDto> employeeEsiDetailRequestDto = _mapper.Map<List<EmployeeEsiDetailRequestDto>>(Employeefromdb);
            return employeeEsiDetailRequestDto;
        }

        public async Task<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsById(Guid GuidEmployeeEsiDetailId)
        {
            var employeerequest = await _payroll_DL.EmployeeEsiDetailsById(GuidEmployeeEsiDetailId);
            EmployeeEsiDetailRequestDto employeeEsiDetailRequestDto = _mapper.Map<EmployeeEsiDetailRequestDto>(employeerequest);
            return employeeEsiDetailRequestDto;
        }

        public async Task<EmployeeEsiDetailResponseDto> EmployeeEsiDetailUpdate(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail)
        {
            EmployeeEsiDetail tblEmployeeEsiDetail = _mapper.Map<EmployeeEsiDetail>(UserForEmployeeEsiDetail);

            var result = await _payroll_DL.EmployeeEsiDetailUpdate(tblEmployeeEsiDetail);
            EmployeeEsiDetailResponseDto employeeEsiDetailResponseDto = new EmployeeEsiDetailResponseDto();
            if (result != null)
            {
                employeeEsiDetailResponseDto.IsSuccessfulEmployeeEsiDetail = true;
            }
            else
            {
                employeeEsiDetailResponseDto.Errors = new List<string>();
            }
            return employeeEsiDetailResponseDto;
        }

        public async Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailId)
        {
            var EmployeeToDelete = await _payroll_DL.DeleteEmployeeEsiDetail(GuidEmployeeEsiDetailId);
            return EmployeeToDelete != null;
        }

        //EmployeeCtc

        public async Task<EmployeeCtcResponseDto> CreateEmployeeCtc(EmployeeCtcRequestDto UserForEmployeeCtc)
        {
            var tblEmployeeCtc = _mapper.Map<EmployeeCtc>(UserForEmployeeCtc);
            var result = await _payroll_DL.CreateEmployeeCtc(tblEmployeeCtc);
            EmployeeCtcResponseDto employeeCtcResponseDto = new EmployeeCtcResponseDto();
            if (result != null)
            {
                employeeCtcResponseDto.IsSuccessfulEmployeeCtc = true;
            }
            else
            {
                employeeCtcResponseDto.Errors = new List<string>();
            }
            return employeeCtcResponseDto;
        }

        public List<EmployeeCtcRequestDto> EmployeeCtcList()
        {
            List<EmployeeCtc> Employeefromdb = _payroll_DL.EmployeeCtcList();
            List<EmployeeCtcRequestDto> employeeCtcRequestDto = _mapper.Map<List<EmployeeCtcRequestDto>>(Employeefromdb);
            return employeeCtcRequestDto;
        }

        public async Task<EmployeeCtcRequestDto> EmployeeCtcById(Guid GuidEmployeeId)
        {
            var employeerequest = await _payroll_DL.EmployeeCtcById(GuidEmployeeId);
            EmployeeCtcRequestDto employeeCtcRequestDto = _mapper.Map<EmployeeCtcRequestDto>(employeerequest);
            return employeeCtcRequestDto;
        }

        public async Task<EmployeeCtcResponseDto> EmployeeCtcUpdate(EmployeeCtcRequestDto UserForEmployee)
        {
            EmployeeCtc tblEmployeeCtc = _mapper.Map<EmployeeCtc>(UserForEmployee);

            var result = await _payroll_DL.EmployeeCtcUpdate(tblEmployeeCtc);
            EmployeeCtcResponseDto employeeCtcResponseDto = new EmployeeCtcResponseDto();
            if (result != null)
            {
                employeeCtcResponseDto.IsSuccessfulEmployeeCtc = true;
            }
            else
            {
                employeeCtcResponseDto.Errors = new List<string>();
            }
            return employeeCtcResponseDto;
        }

        public async Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeId)
        {
            var EmployeeToDelete = await _payroll_DL.DeleteEmployeeCtc(GuidEmployeeId);
            return EmployeeToDelete != null;
        }


        // EmployeeCtcDetail

        public async Task<EmployeeCtcDetailResponseDto> CreateEmployeeCtcDetail(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail)
        {
            var tblEmployeeCtcDetail = _mapper.Map<EmployeeCtcDetail>(UserForEmployeeCtcDetail);
            var result = await _payroll_DL.CreateEmployeeCtcDetail(tblEmployeeCtcDetail);
            EmployeeCtcDetailResponseDto employeeCtcDetailResponseDto = new EmployeeCtcDetailResponseDto();
            if (result != null)
            {
                employeeCtcDetailResponseDto.IsSuccessfulEmployeeCtcDetail = true;
            }
            else
            {
                employeeCtcDetailResponseDto.Errors = new List<string>();
            }
            return employeeCtcDetailResponseDto;
        }

        public List<EmployeeCtcDetailRequestDto> EmployeeCtcDetailList()
        {
            List<EmployeeCtcDetail> Employeefromdb = _payroll_DL.EmployeeCtcDetailList();
            List<EmployeeCtcDetailRequestDto> employeeCtcDetailRequestDto = _mapper.Map<List<EmployeeCtcDetailRequestDto>>(Employeefromdb);
            return employeeCtcDetailRequestDto;
        }

        public async Task<EmployeeCtcDetailFeildResponseDto> EmployeeCtcDetailById(Guid GuidEmployeeId)
        {
            var employeerequest = await _payroll_DL.EmployeeCtcDetailById(GuidEmployeeId);
            EmployeeCtcDetailFeildResponseDto employeeCtcDetailFeildResponseDto = _mapper.Map<EmployeeCtcDetailFeildResponseDto>(employeerequest);
            return employeeCtcDetailFeildResponseDto;
        }

        public async Task<EmployeeCtcDetailResponseDto> EmployeeCtcDetailUpdate(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail)
        {
            EmployeeCtcDetail tblEmployeeCtcDetail = _mapper.Map<EmployeeCtcDetail>(UserForEmployeeCtcDetail);

            var result = await _payroll_DL.EmployeeCtcDetailUpdate(tblEmployeeCtcDetail);
            EmployeeCtcDetailResponseDto employeeCtcDetailResponseDto = new EmployeeCtcDetailResponseDto();
            if (result != null)
            {
                employeeCtcDetailResponseDto.IsSuccessfulEmployeeCtcDetail = true;
            }
            else
            {
                employeeCtcDetailResponseDto.Errors = new List<string>();
            }
            return employeeCtcDetailResponseDto;
        }


        public async Task<bool> DeleteEmployeeCtcDetail(Guid GuidEmployeeId)
        {
            var EmployeeToDelete = await _payroll_DL.DeleteEmployeeCtcDetail(GuidEmployeeId);
            return EmployeeToDelete != null;
        }

        //CtcCommon

        //public async Task<CtcCommonResponseDto> CreateEmployeeCtcCommon(CtcCommon UserForEmployeeCtcDetail)
        //{

        //    var employeeCtcDetail = _mapper.Map<EmployeeCtcDetail>(UserForEmployeeCtcDetail);
        //    var employeeCtc = _mapper.Map<EmployeeCtc>(UserForEmployeeCtcDetail);

        //    //var tblEmployeeCtcDetail1 = "CtcDetailsId:" + UserForEmployeeCtcDetail.CtcDetailsId + "EmployeeCtcId:" + UserForEmployeeCtcDetail.EmployeeCtcId + "PayHeadId:" + UserForEmployeeCtcDetail.PayHeadId + "PayHeadAmount:" + UserForEmployeeCtcDetail.PayHeadAmount + "Status:" + UserForEmployeeCtcDetail.Status;
        //    //CtcCommonResponseDto tblEmployeeCtcDetail2 = "EmployeeCtcId:" + UserForEmployeeCtcDetail.EmployeeCtcId + "PayHeadTemplateId:" + UserForEmployeeCtcDetail.PayHeadTemplateId + "EmployeeId:" + UserForEmployeeCtcDetail.EmployeeId + "EffectiveDate:" + UserForEmployeeCtcDetail.EffectiveDate + "CtcAmount:" + UserForEmployeeCtcDetail.CtcAmount + "Status:" + UserForEmployeeCtcDetail.Status;
        //    var result1 = await _payroll_DL.CreateEmployeeCtcDetail(employeeCtcDetail);
        //    var result2 = await _payroll_DL.CreateEmployeeCtc(employeeCtc);
        //    CtcCommonResponseDto ctcCommonResponseDto = new CtcCommonResponseDto();
        //    if (result1 != null || result2 != null)
        //    {

        //        ctcCommonResponseDto.IsSuccessfulEmployeeCtcDetail = true;

        //    }
        //    else
        //    {
        //        ctcCommonResponseDto.Errors = new List<string>();
        //    }
        //    return ctcCommonResponseDto;
        //}

        //public List<EmployeeCtcDetailRequestDto> EmployeeCtcDetailList()
        //{
        //    List<EmployeeCtcDetail> Employeefromdb = _payroll_DL.EmployeeCtcDetailList();
        //    List<EmployeeCtcDetailRequestDto> employeeCtcDetailRequestDto = _mapper.Map<List<EmployeeCtcDetailRequestDto>>(Employeefromdb);
        //    return employeeCtcDetailRequestDto;
        //}

        //public async Task<EmployeeCtcDetailFeildResponseDto> EmployeeCtcDetailById(Guid GuidEmployeeId)
        //{
        //    var employeerequest = await _payroll_DL.EmployeeCtcDetailById(GuidEmployeeId);
        //    EmployeeCtcDetailFeildResponseDto employeeCtcDetailFeildResponseDto = _mapper.Map<EmployeeCtcDetailFeildResponseDto>(employeerequest);
        //    return employeeCtcDetailFeildResponseDto;
        //}

        //public async Task<EmployeeCtcDetailResponseDto> EmployeeCtcDetailUpdate(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail)
        //{
        //    EmployeeCtcDetail tblEmployeeCtcDetail = _mapper.Map<EmployeeCtcDetail>(UserForEmployeeCtcDetail);

        //    var result = await _payroll_DL.EmployeeCtcDetailUpdate(tblEmployeeCtcDetail);
        //    EmployeeCtcDetailResponseDto employeeCtcDetailResponseDto = new EmployeeCtcDetailResponseDto();
        //    if (result != null)
        //    {
        //        employeeCtcDetailResponseDto.IsSuccessfulEmployeeCtcDetail = true;
        //    }
        //    else
        //    {
        //        employeeCtcDetailResponseDto.Errors = new List<string>();
        //    }
        //    return employeeCtcDetailResponseDto;
        //}

        //public async Task<bool> DeleteEmployeeCtcDetail(Guid GuidEmployeeId)
        //{
        //    var EmployeeToDelete = await _payroll_DL.DeleteEmployeeCtcDetail(GuidEmployeeId);
        //    return EmployeeToDelete != null;
        //}


        // EmployeeAllowedLeaves


        public async Task<EmployeeAllowedLeavesResponseDto> CreateEmployeeAllowedLeaves(EmployeeAllowedLeavesRequestDto employeeAllowedLeaves)
        {
            var tblEmployeeAllowedLeaves = _mapper.Map<EmployeeAllowedLeaves>(employeeAllowedLeaves);
            var result = await _payroll_DL.CreateEmployeeAllowedLeaves(tblEmployeeAllowedLeaves);
            EmployeeAllowedLeavesResponseDto employeeAllowedLeavesResponseDto = new EmployeeAllowedLeavesResponseDto();
            if (result != null)
            {
                employeeAllowedLeavesResponseDto.IsSuccessfulEmployeeAllowedLeaves = true;
            }
            else
            {
                employeeAllowedLeavesResponseDto.Errors = new List<string>();
            }
            return employeeAllowedLeavesResponseDto;
        }

        public List<EmployeeAllowedLeavesRequestDto> EmployeeAllowedLeavesList()
        {
            List<EmployeeAllowedLeaves> EmployeeAllowedLeavesfromdb = _payroll_DL.EmployeeAllowedLeavesList();
            List<EmployeeAllowedLeavesRequestDto> employeeAllowedLeavesRequestDto = _mapper.Map<List<EmployeeAllowedLeavesRequestDto>>(EmployeeAllowedLeavesfromdb);
            return employeeAllowedLeavesRequestDto;
        }

        public async Task<EmployeeAllowedLeavesRequestDto> EmployeeAllowedLeavesById(Guid employeeAllowedLeavesId)
        {
            var employeeAllowedLeavesrequest = await _payroll_DL.EmployeeAllowedLeavesById(employeeAllowedLeavesId);
            EmployeeAllowedLeavesRequestDto employeeAllowedLeavesRequestDto = _mapper.Map<EmployeeAllowedLeavesRequestDto>(employeeAllowedLeavesrequest);
            return employeeAllowedLeavesRequestDto;
        }

        public async Task<EmployeeAllowedLeavesResponseDto> EmployeeAllowedLeavesUpdate(EmployeeAllowedLeavesRequestDto employeeAllowedLeaves)
        {
            EmployeeAllowedLeaves tblEmployeeAllowedLeaves = _mapper.Map<EmployeeAllowedLeaves>(employeeAllowedLeaves);

            var result = await _payroll_DL.EmployeeAllowedLeavesUpdate(tblEmployeeAllowedLeaves);
            EmployeeAllowedLeavesResponseDto employeeAllowedLeavesResponseDto = new EmployeeAllowedLeavesResponseDto();
            if (result != null)
            {
                employeeAllowedLeavesResponseDto.IsSuccessfulEmployeeAllowedLeaves = true;
            }
            else
            {
                employeeAllowedLeavesResponseDto.Errors = new List<string>();
            }
            return employeeAllowedLeavesResponseDto;
        }

        public async Task<bool> DeleteEmployeeAllowedLeaves(Guid employeeAllowedLeavesId)
        {
            var employeeAllowedLeavesToDelete = await _payroll_DL.DeleteEmployeeAllowedLeaves(employeeAllowedLeavesId);
            return employeeAllowedLeavesToDelete != null;
        }


        // EmployeeLeavesTaken


        public async Task<EmployeeLeavesTakenResponseDto> CreateEmployeeLeavesTaken(EmployeeLeavesTakenRequestDto employeeLeavesTaken)
        {
            var tblEmployeeLeavesTaken = _mapper.Map<EmployeeLeavesTaken>(employeeLeavesTaken);
            var result = await _payroll_DL.CreateEmployeeLeavesTaken(tblEmployeeLeavesTaken);
            EmployeeLeavesTakenResponseDto employeeLeavesTakenResponseDto = new EmployeeLeavesTakenResponseDto();
            if (result != null)
            {
                employeeLeavesTakenResponseDto.IsSuccessfulEmployeeLeavesTaken = true;
            }
            else
            {
                employeeLeavesTakenResponseDto.Errors = new List<string>();
            }
            return employeeLeavesTakenResponseDto;
        }

        public List<EmployeeLeavesTakenRequestDto> EmployeeLeavesTakenList()
        {
            List<EmployeeLeavesTaken> employeeLeavesTakenfromdb = _payroll_DL.EmployeeLeavesTakenList();
            List<EmployeeLeavesTakenRequestDto> employeeLeavesTakenRequestDto = _mapper.Map<List<EmployeeLeavesTakenRequestDto>>(employeeLeavesTakenfromdb);
            return employeeLeavesTakenRequestDto;
        }

        public async Task<EmployeeLeavesTakenRequestDto> EmployeeLeavesTakenById(Guid employeeLeavesTakenId)
        {
            var EmployeeLeavesTakenrequest = await _payroll_DL.EmployeeLeavesTakenById(employeeLeavesTakenId);
            EmployeeLeavesTakenRequestDto employeeLeavesTakenRequestDto = _mapper.Map<EmployeeLeavesTakenRequestDto>(EmployeeLeavesTakenrequest);
            return employeeLeavesTakenRequestDto;
        }

        public async Task<EmployeeLeavesTakenResponseDto> EmployeeLeavesTakenUpdate(EmployeeLeavesTakenRequestDto employeeLeavesTaken)
        {
            EmployeeLeavesTaken tblEmployeeLeavesTaken = _mapper.Map<EmployeeLeavesTaken>(employeeLeavesTaken);

            var result = await _payroll_DL.EmployeeLeavesTakenUpdate(tblEmployeeLeavesTaken);
            EmployeeLeavesTakenResponseDto employeeLeavesTakenResponseDto = new EmployeeLeavesTakenResponseDto();
            if (result != null)
            {
                employeeLeavesTakenResponseDto.IsSuccessfulEmployeeLeavesTaken = true;
            }
            else
            {
                employeeLeavesTakenResponseDto.Errors = new List<string>();
            }
            return employeeLeavesTakenResponseDto;
        }

        public async Task<bool> DeleteEmployeeLeavesTaken(Guid employeeLeavesTakenId)
        {
            var employeeLeavesTakenToDelete = await _payroll_DL.DeleteEmployeeLeavesTaken(employeeLeavesTakenId);
            return employeeLeavesTakenToDelete != null;
        }

    }
}
