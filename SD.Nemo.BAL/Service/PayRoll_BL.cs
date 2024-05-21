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


        //payheaddetail.........................x............................................x.....................................................x.............................x

        public async Task<PayHeadDetailResponse> CreatePayHeadDetail(PayHeadDetailDto obj_PayHeadDetailDto)
        {
            var payHeadDetail = _mapper.Map<PayHeadDetail>(obj_PayHeadDetailDto);
            var result = await _PayRoll_DL.CreatePayHeadDetail(payHeadDetail);
            PayHeadDetailResponse payHeadDetailResponse = new PayHeadDetailResponse();
            if (result != null)
            {
                payHeadDetailResponse.IsSuccessfulPayHeadDetail = true;
            }
            else
            {
                payHeadDetailResponse.Errors = new List<string>();
            }
            return payHeadDetailResponse;

        }

        public List<PayHeadFieldResponseList> PayHeadDetailList()
        {
            List<PayHeadDetail> PayHeadfromdb = _PayRoll_DL.PayHeadDetailList();
            List<PayHeadFieldResponseList> payHeadFieldResponseLists = _mapper.Map<List<PayHeadFieldResponseList>>(PayHeadfromdb);
            return payHeadFieldResponseLists;
        }

        public async Task<PayHeadDetailDto> PayHeadDetailById(Guid guidPayHeadDetailId)
        {
            var payheadrequest = await _PayRoll_DL.PayHeadDetailById(guidPayHeadDetailId);
            PayHeadDetailDto payHeadDetailDto = _mapper.Map<PayHeadDetailDto>(payheadrequest);
            return payHeadDetailDto;
        }

        public async Task<PayHeadDetailResponse> PayHeadDetailUpdate(PayHeadDetailDto payHeadDetailDto)
        {
            PayHeadDetail payHeadDetail = _mapper.Map<PayHeadDetail>(payHeadDetailDto);

            var result = await _PayRoll_DL.PayHeadDetailUpdate(payHeadDetail);
            PayHeadDetailResponse payHeadDetailResponse = new PayHeadDetailResponse();
            if (result != null)
            {
                payHeadDetailResponse.IsSuccessfulPayHeadDetail = true;
            }
            else
            {
                payHeadDetailResponse.Errors = new List<string>();
            }
            return payHeadDetailResponse;
        }

        public async Task<bool> DeletePayHeadDetail(Guid guidPayHeadDetailId)
        {
            var payHeadDetailDto = await _PayRoll_DL.DeletePayHeadDetail(guidPayHeadDetailId);
            return payHeadDetailDto != null;

        }

        //PayheadCalCulation.....................x.................x..............................x.......................x.............................x
        

        public List<PayHeadFieldResponseList> PayHeadCalculationList()
        {
           List<PayHeadCalculation> PayHeadfromdb = _PayRoll_DL.PayHeadCalculationList();
           List<PayHeadFieldResponseList> payHeadFieldResponseLists = _mapper.Map<List<PayHeadFieldResponseList>>(PayHeadfromdb);
           return payHeadFieldResponseLists;
        }



        ///// payheadtemplate...............x........................x.............x........x..


        public async Task<PayHeadTemplateResponseDto> CreatePayHeadTemplateCommon(PayHeadTemplateCommonDto obj_PayHeadCommanDto)
        {
            var payHeadTemplate = _mapper.Map<PayHeadTemplate>(obj_PayHeadCommanDto.payHeadTemplateDto);
            var payHeadTemplateDetailList = _mapper.Map<List<PayHeadTemplateDetail>>(obj_PayHeadCommanDto.payHeadTemplateDetailsDto);


            var resultsPayHeadTemplate = await _PayRoll_DL.CreatePayHeadTemplateCommon(payHeadTemplate);
            
            foreach(var data in payHeadTemplateDetailList)
            {
                data.PayHeadTemplateId = resultsPayHeadTemplate.PayHeadTemplateId;
            }
            var resultesPayHeadTemplateDetailList = await _PayRoll_DL.CreatePayHeadTemplateDetailCommon(payHeadTemplateDetailList);


            PayHeadTemplateResponseDto payHeadTemplateResponse = new PayHeadTemplateResponseDto();
            if (resultsPayHeadTemplate != null || resultesPayHeadTemplateDetailList != null)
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

        public List<PayHeadTemplateFeildResponseDto> PayHeadTemplateListCommon()
        {
            List<PayHeadTemplateDetail> PayHeadTemplateDetailfromdb = _PayRoll_DL.PayHeadTemplateListCommon();
            List<PayHeadTemplateFeildResponseDto> payHeadTemplateFeildResponseDtos = _mapper.Map<List<PayHeadTemplateFeildResponseDto>>(PayHeadTemplateDetailfromdb);
            return payHeadTemplateFeildResponseDtos;
        }

        public async Task<PayHeadTemplateDto> PayHeadTemplateById(Guid guidPayHeadTemplateId)
        {
            var payheadrequest = await _PayRoll_DL.PayHeadTemplateById(guidPayHeadTemplateId);
            PayHeadTemplateDto payHeadTemplateDto = _mapper.Map<PayHeadTemplateDto>(payheadrequest);
            return payHeadTemplateDto;
        }

        
        public async Task<PayHeadTemplateFeildResponseDto> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId)
        {
            var payheadDetailrequest = await _PayRoll_DL.PayHeadTemplateDetailById(guidPayHeadTemplateDetailId);
            PayHeadTemplateFeildResponseDto payHeadTemplateFeild = _mapper.Map<PayHeadTemplateFeildResponseDto>(payheadDetailrequest);
            return payHeadTemplateFeild;
        }




        public async Task<PayHeadTemplateResponseDto> PayHeadTemplateUpdate(PayHeadTemplateCommonDto payHeadTemplateCommon)
        {
            var payHeadTemplate = _mapper.Map<PayHeadTemplate>(payHeadTemplateCommon.payHeadTemplateDto);
            var payHeadTemplateDetailList = _mapper.Map<List<PayHeadTemplateDetail>>(payHeadTemplateCommon.payHeadTemplateDetailsDto);

            var resultsPayHeadTemplate = await _PayRoll_DL.PayHeadTemplateUpdate(payHeadTemplate);
            foreach (var data in payHeadTemplateDetailList)
            {
                data.PayHeadTemplateId = resultsPayHeadTemplate.PayHeadTemplateId;
            }

            var resultesPayHeadTemplateDetailList = await _PayRoll_DL.PayHeadTemplateUpdate(payHeadTemplateDetailList);


            PayHeadTemplateResponseDto payHeadTemplateResponse = new PayHeadTemplateResponseDto();
            if (resultsPayHeadTemplate != null || resultesPayHeadTemplateDetailList != null)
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




        /////PayHeadGroupMapping...............................x....................x.....................x....................x



        public async Task<PayHeadGroupMappingResponse> CreatePayHeadGroupMappingDto(PayHeadGroupMappingDto obj_payHeadGroupMapping)
        {
            var payHeadGroupMapping = _mapper.Map<PayHeadGroupMapping>(obj_payHeadGroupMapping);
            var result = await _PayRoll_DL.CreatePayHeadGroupMappingDto(payHeadGroupMapping);
            PayHeadGroupMappingResponse payHeadGroupMapping1 = new PayHeadGroupMappingResponse();
            if (result != null)
            {
                payHeadGroupMapping1.IsSuccessfulPayHeadGroupMapping = true;
            }
            else
            {
                payHeadGroupMapping1.Errors = new List<string>();
            }
            return payHeadGroupMapping1;

        }

        public List<PayHeadGroupCommanFieldResponseDto> PayHeadGroupMappingList()
        {
            List<PayHeadGroupMapping> PayHeadGroupMappingfromdb = _PayRoll_DL.PayHeadGroupMappingList();
            List<PayHeadGroupCommanFieldResponseDto> payHeadGroupCommanFieldResponseDtos = _mapper.Map<List<PayHeadGroupCommanFieldResponseDto>>(PayHeadGroupMappingfromdb);
            return payHeadGroupCommanFieldResponseDtos;
        }

        public async Task<PayHeadGroupMappingDto> payHeadGroupMappingDtoById(Guid guidpayHeadGroupMappingBylId)
        {
            var payHeadGroupMappingDto = await _PayRoll_DL.payHeadGroupMappingDtoById(guidpayHeadGroupMappingBylId);
            PayHeadGroupMappingDto payHeadGroupMapping = _mapper.Map<PayHeadGroupMappingDto>(payHeadGroupMappingDto);
            return payHeadGroupMapping;
        }

        public async Task<PayHeadGroupMappingResponse> PayHeadGroupMappingDtoUpdate(PayHeadGroupMappingDto payHeadGroupMapping)
        {
            PayHeadGroupMapping payHeadGroupMapping1 = _mapper.Map<PayHeadGroupMapping>(payHeadGroupMapping);

            var result = await _PayRoll_DL.PayHeadGroupMappingDtoUpdate(payHeadGroupMapping1);
            PayHeadGroupMappingResponse payHeadGroupMapping2 = new PayHeadGroupMappingResponse();
            if (result != null)
            {
                payHeadGroupMapping2.IsSuccessfulPayHeadGroupMapping = true;
            }
            else
            {
                payHeadGroupMapping2.Errors = new List<string>();
            }
            return payHeadGroupMapping2;
        }

        public async Task<bool> DeletepayHeadGroupMapping(Guid guidpayHeadGroupMappingBylId)
        {
            var payHeadGroupMappingToDelet = await _PayRoll_DL.DeletepayHeadGroupMapping(guidpayHeadGroupMappingBylId);
            return payHeadGroupMappingToDelet != null;

        }





        //EmployeeMonthlyPay...............................x....................x.....................x....................x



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




        //PayHeadGroupDto...............................x....................x.....................x....................x



        public async Task<PayHeadGroupResponse> CreatePayHeadGroup(PayHeadGroupDto obj_PayHeadGroupDto)
        {
            var payHeadGroup = _mapper.Map<PayHeadGroup>(obj_PayHeadGroupDto);
            var result = await _PayRoll_DL.CreatePayHeadGroup(payHeadGroup);
            PayHeadGroupResponse payHeadGroupResponse = new PayHeadGroupResponse();
            if (result != null)
            {
                payHeadGroupResponse.IsSuccessfulPayHeadGroup = true;
            }
            else
            {
                payHeadGroupResponse.Errors = new List<string>();
            }
            return payHeadGroupResponse;

        }

        public List<PayHeadGroupDto> PayHeadGroupList()
        {
            List<PayHeadGroup> PayHeadGroupfromdb = _PayRoll_DL.PayHeadGroupList();
            List<PayHeadGroupDto> payHeadGroupDtos = _mapper.Map<List<PayHeadGroupDto>>(PayHeadGroupfromdb);
            return payHeadGroupDtos;
        }

        public async Task<PayHeadGroupDto> PayHeadGroupById(Guid guidPayHeadGroupById)
        {
            var payHeadGroupDto = await _PayRoll_DL.PayHeadGroupById(guidPayHeadGroupById);
            PayHeadGroupDto payHeadGroupDto1 = _mapper.Map<PayHeadGroupDto>(payHeadGroupDto);
            return payHeadGroupDto1;
        }

        public async Task<PayHeadGroupResponse> PayHeadGroupUpdate(PayHeadGroupDto payHeadGroupDto)
        {
            PayHeadGroup payHeadGroup = _mapper.Map<PayHeadGroup>(payHeadGroupDto);

            var result = await _PayRoll_DL.PayHeadGroupUpdate(payHeadGroup);
            PayHeadGroupResponse payHeadGroupResponse = new PayHeadGroupResponse();
            if (result != null)
            {
                payHeadGroupResponse.IsSuccessfulPayHeadGroup = true;
            }
            else
            {
                payHeadGroupResponse.Errors = new List<string>();
            }
            return payHeadGroupResponse;
        }

        public async Task<bool> DeletePayHeadGroup(Guid guidPayHeadGroupById)
        {
            var PayHeadGroupDtoToDelet = await _PayRoll_DL.DeletePayHeadGroup(guidPayHeadGroupById);
            return PayHeadGroupDtoToDelet != null;

        }

        //EmployeeEsiDetail.................x.........................x.......................x........................x........................x...............................x................x

        public async Task<EmployeeEsiDetailResponseDto> CreateEmployeeEsiDetail(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail)
        {
            var tblEmployeeEsiDetail = _mapper.Map<EmployeeEsiDetail>(UserForEmployeeEsiDetail);
            var result = await _PayRoll_DL.CreateEmployeeEsiDetail(tblEmployeeEsiDetail);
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
            List<EmployeeEsiDetail> Employeefromdb = _PayRoll_DL.EmployeeEsiDetailsList();
            List<EmployeeEsiDetailRequestDto> employeeEsiDetailRequestDto = _mapper.Map<List<EmployeeEsiDetailRequestDto>>(Employeefromdb);
            return employeeEsiDetailRequestDto;
        }

        public async Task<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsById(Guid GuidEmployeeEsiDetailId)
        {
            var employeerequest = await _PayRoll_DL.EmployeeEsiDetailsById(GuidEmployeeEsiDetailId);
            EmployeeEsiDetailRequestDto employeeEsiDetailRequestDto = _mapper.Map<EmployeeEsiDetailRequestDto>(employeerequest);
            return employeeEsiDetailRequestDto;
        }

        public async Task<EmployeeEsiDetailResponseDto> EmployeeEsiDetailUpdate(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail)
        {
            EmployeeEsiDetail tblEmployeeEsiDetail = _mapper.Map<EmployeeEsiDetail>(UserForEmployeeEsiDetail);

            var result = await _PayRoll_DL.EmployeeEsiDetailUpdate(tblEmployeeEsiDetail);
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
            var EmployeeToDelete = await _PayRoll_DL.DeleteEmployeeEsiDetail(GuidEmployeeEsiDetailId);
            return EmployeeToDelete != null;
        }

        //EmployeeCtc

        
        public async Task<EmployeeCtcResponseDto> CreateEmployeeCtcComman(EmployeeCtcCommanDto obj_EmployeeCtcCommanDto)
        {
            var employeeCtc = _mapper.Map<EmployeeCtc>(obj_EmployeeCtcCommanDto.employeeCtcRequestDto);
            var employeeCtcDetailList = _mapper.Map<List<EmployeeCtcDetail>>(obj_EmployeeCtcCommanDto.employeeCtcDetailRequestDtos);


            var resultsEmployeeCtc = await _PayRoll_DL.CreateEmployeeCtcComman(employeeCtc);

            foreach (var data in employeeCtcDetailList)
            {
                data.EmployeeCtcId = resultsEmployeeCtc.EmployeeCtcId;
            }
            var resultesEmployeeCtcDetailList = await _PayRoll_DL.CreateEmployeeCtcComman(employeeCtcDetailList);


            EmployeeCtcResponseDto employeeCtcResponseDto = new EmployeeCtcResponseDto();
            if (resultsEmployeeCtc != null || resultesEmployeeCtcDetailList != null)
            {
                employeeCtcResponseDto.IsSuccessfulEmployeeCtc = true;
            }
            else
            {
                employeeCtcResponseDto.Errors = new List<string>();
            }
            return employeeCtcResponseDto;

        }





        public async Task<EmployeeCtcResponseDto> CreateEmployeeCtc(EmployeeCtcRequestDto UserForEmployeeCtc)
        {
            var tblEmployeeCtc = _mapper.Map<EmployeeCtc>(UserForEmployeeCtc);
            var result = await _PayRoll_DL.CreateEmployeeCtc(tblEmployeeCtc);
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

        public List<EmployeeCtcFieldResponse> EmployeeCtcList()
        {
            List<EmployeeCtc> Employeefromdb = _PayRoll_DL.EmployeeCtcList();
            List<EmployeeCtcFieldResponse> employeeCtcFieldResponses = _mapper.Map<List<EmployeeCtcFieldResponse>>(Employeefromdb);
            return employeeCtcFieldResponses;
        }

        public async Task<EmployeeCtcRequestDto> EmployeeCtcById(Guid GuidEmployeeId)
        {
            var employeerequest = await _PayRoll_DL.EmployeeCtcById(GuidEmployeeId);
            EmployeeCtcRequestDto employeeCtcRequestDto = _mapper.Map<EmployeeCtcRequestDto>(employeerequest);
            return employeeCtcRequestDto;
        }

        public async Task<EmployeeCtcResponseDto> EmployeeCtcUpdate(EmployeeCtcRequestDto UserForEmployee)
        {
            EmployeeCtc tblEmployeeCtc = _mapper.Map<EmployeeCtc>(UserForEmployee);

            var result = await _PayRoll_DL.EmployeeCtcUpdate(tblEmployeeCtc);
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
            var EmployeeToDelete = await _PayRoll_DL.DeleteEmployeeCtc(GuidEmployeeId);
            return EmployeeToDelete != null;
        }


        // EmployeeCtcDetail

        public async Task<EmployeeCtcDetailResponseDto> CreateEmployeeCtcDetail(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail)
        {
            var tblEmployeeCtcDetail = _mapper.Map<EmployeeCtcDetail>(UserForEmployeeCtcDetail);
            var result = await _PayRoll_DL.CreateEmployeeCtcDetail(tblEmployeeCtcDetail);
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
            List<EmployeeCtcDetail> Employeefromdb = _PayRoll_DL.EmployeeCtcDetailList();
            List<EmployeeCtcDetailRequestDto> employeeCtcDetailRequestDto = _mapper.Map<List<EmployeeCtcDetailRequestDto>>(Employeefromdb);
            return employeeCtcDetailRequestDto;
        }

        public async Task<EmployeeCtcDetailRequestDto> EmployeeCtcDetailById(Guid GuidEmployeeId)
        {
            var employeerequest = await _PayRoll_DL.EmployeeCtcDetailById(GuidEmployeeId);
            EmployeeCtcDetailRequestDto employeeCtcDetailRequestDto = _mapper.Map<EmployeeCtcDetailRequestDto>(employeerequest);
            return employeeCtcDetailRequestDto;
        }

        public async Task<EmployeeCtcDetailResponseDto> EmployeeCtcDetailUpdate(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail)
        {
            EmployeeCtcDetail tblEmployeeCtcDetail = _mapper.Map<EmployeeCtcDetail>(UserForEmployeeCtcDetail);

            var result = await _PayRoll_DL.EmployeeCtcDetailUpdate(tblEmployeeCtcDetail);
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
            var EmployeeToDelete = await _PayRoll_DL.DeleteEmployeeCtcDetail(GuidEmployeeId);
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
            var result = await _PayRoll_DL.CreateEmployeeAllowedLeaves(tblEmployeeAllowedLeaves);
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
            List<EmployeeAllowedLeaves> EmployeeAllowedLeavesfromdb = _PayRoll_DL.EmployeeAllowedLeavesList();
            List<EmployeeAllowedLeavesRequestDto> employeeAllowedLeavesRequestDto = _mapper.Map<List<EmployeeAllowedLeavesRequestDto>>(EmployeeAllowedLeavesfromdb);
            return employeeAllowedLeavesRequestDto;
        }

        public async Task<EmployeeAllowedLeavesRequestDto> EmployeeAllowedLeavesById(Guid employeeAllowedLeavesId)
        {
            var employeeAllowedLeavesrequest = await _PayRoll_DL.EmployeeAllowedLeavesById(employeeAllowedLeavesId);
            EmployeeAllowedLeavesRequestDto employeeAllowedLeavesRequestDto = _mapper.Map<EmployeeAllowedLeavesRequestDto>(employeeAllowedLeavesrequest);
            return employeeAllowedLeavesRequestDto;
        }

        public async Task<EmployeeAllowedLeavesResponseDto> EmployeeAllowedLeavesUpdate(EmployeeAllowedLeavesRequestDto employeeAllowedLeaves)
        {
            EmployeeAllowedLeaves tblEmployeeAllowedLeaves = _mapper.Map<EmployeeAllowedLeaves>(employeeAllowedLeaves);

            var result = await _PayRoll_DL.EmployeeAllowedLeavesUpdate(tblEmployeeAllowedLeaves);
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
            var employeeAllowedLeavesToDelete = await _PayRoll_DL.DeleteEmployeeAllowedLeaves(employeeAllowedLeavesId);
            return employeeAllowedLeavesToDelete != null;
        }


        // EmployeeLeavesTaken


        public async Task<EmployeeLeavesTakenResponseDto> CreateEmployeeLeavesTaken(EmployeeLeavesTakenRequestDto employeeLeavesTaken)
        {
            var tblEmployeeLeavesTaken = _mapper.Map<EmployeeLeavesTaken>(employeeLeavesTaken);
            var result = await _PayRoll_DL.CreateEmployeeLeavesTaken(tblEmployeeLeavesTaken);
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
            List<EmployeeLeavesTaken> employeeLeavesTakenfromdb = _PayRoll_DL.EmployeeLeavesTakenList();
            List<EmployeeLeavesTakenRequestDto> employeeLeavesTakenRequestDto = _mapper.Map<List<EmployeeLeavesTakenRequestDto>>(employeeLeavesTakenfromdb);
            return employeeLeavesTakenRequestDto;
        }

        public async Task<EmployeeLeavesTakenRequestDto> EmployeeLeavesTakenById(Guid employeeLeavesTakenId)
        {
            var EmployeeLeavesTakenrequest = await _PayRoll_DL.EmployeeLeavesTakenById(employeeLeavesTakenId);
            EmployeeLeavesTakenRequestDto employeeLeavesTakenRequestDto = _mapper.Map<EmployeeLeavesTakenRequestDto>(EmployeeLeavesTakenrequest);
            return employeeLeavesTakenRequestDto;
        }

        public async Task<EmployeeLeavesTakenResponseDto> EmployeeLeavesTakenUpdate(EmployeeLeavesTakenRequestDto employeeLeavesTaken)
        {
            EmployeeLeavesTaken tblEmployeeLeavesTaken = _mapper.Map<EmployeeLeavesTaken>(employeeLeavesTaken);

            var result = await _PayRoll_DL.EmployeeLeavesTakenUpdate(tblEmployeeLeavesTaken);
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
            var employeeLeavesTakenToDelete = await _PayRoll_DL.DeleteEmployeeLeavesTaken(employeeLeavesTakenId);
            return employeeLeavesTakenToDelete != null;
        }

    }
}
