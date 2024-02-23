using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IPayRoll_BL
    {
        // EmployeeEsiDetails

        Task<EmployeeEsiDetailResponseDto> CreateEmployeeEsiDetail(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail);

        List<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsList();

        Task<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsById(Guid GuidEmployeeEsiDetailId);

        Task<EmployeeEsiDetailResponseDto> EmployeeEsiDetailUpdate(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail);

        Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailId);

        // EmployeeCtc
        Task<EmployeeCtcResponseDto> CreateEmployeeCtc(EmployeeCtcRequestDto UserForEmployeeCtc);

        List<EmployeeCtcRequestDto> EmployeeCtcList();

        Task<EmployeeCtcRequestDto> EmployeeCtcById(Guid GuidEmployeeId);

        Task<EmployeeCtcResponseDto> EmployeeCtcUpdate(EmployeeCtcRequestDto UserForEmployeeCtc);

        Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeId);

        // EmployeeCtcDetail

        Task<EmployeeCtcDetailResponseDto> CreateEmployeeCtcDetail(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail);

        List<EmployeeCtcDetailRequestDto> EmployeeCtcDetailList();

        Task<EmployeeCtcDetailFeildResponseDto> EmployeeCtcDetailById(Guid GuidEmployeeId);

        Task<EmployeeCtcDetailResponseDto> EmployeeCtcDetailUpdate(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail);

        Task<bool> DeleteEmployeeCtcDetail(Guid GuidEmployeeId);

        // CtcCommon

        //Task<CtcCommonResponseDto> CreateEmployeeCtcCommon(CtcCommon UserForEmployeeCtcDetail);

        // EmployeeAllowedLeaves

        Task<EmployeeAllowedLeavesResponseDto> CreateEmployeeAllowedLeaves(EmployeeAllowedLeavesRequestDto employeeAllowedLeaves);

        List<EmployeeAllowedLeavesRequestDto> EmployeeAllowedLeavesList();

        Task<EmployeeAllowedLeavesRequestDto> EmployeeAllowedLeavesById(Guid employeeAllowedLeavesId);

        Task<EmployeeAllowedLeavesResponseDto> EmployeeAllowedLeavesUpdate(EmployeeAllowedLeavesRequestDto employeeAllowedLeaves);

        Task<bool> DeleteEmployeeAllowedLeaves(Guid employeeAllowedLeavesId);

        // EmployeeLeavesTaken

        Task<EmployeeLeavesTakenResponseDto> CreateEmployeeLeavesTaken(EmployeeLeavesTakenRequestDto employeeLeavesTaken);

        List<EmployeeLeavesTakenRequestDto> EmployeeLeavesTakenList();

        Task<EmployeeLeavesTakenRequestDto> EmployeeLeavesTakenById(Guid employeeLeavesTakenId);

        Task<EmployeeLeavesTakenResponseDto> EmployeeLeavesTakenUpdate(EmployeeLeavesTakenRequestDto employeeLeavesTaken);

        Task<bool> DeleteEmployeeLeavesTaken(Guid employeeLeavesTakenId);

        // PayHead
        Task<PayHeadResponseDto> CreatePayHead(PayHeadDto UserForPayHead);

        List<PayHeadDto> PayHeadList();

        Task<PayHeadDto> PayHeadById(Guid guidPayHeadId);

        Task<PayHeadResponseDto> PayHeadUpdate(PayHeadDto UserForPayHead);

        Task<bool> DeletePayHead(Guid guidPayHeadId);



        ///// payheadtemplate.................x.................x................x..........x


        Task<PayHeadTemplateResponseDto> CreatePayHeadTemplate(PayHeadTemplateDto UserForPayHeadTemplate);

        List<PayHeadTemplateDto> PayHeadTemplateList();

        Task<PayHeadTemplateDto> PayHeadTemplateById(Guid guidPayHeadTemplateId);

        Task<PayHeadTemplateResponseDto> PayHeadTemplateUpdate(PayHeadTemplateDto UserForPayHeadTemplate);

        Task<bool> DeletePayHeadTemplate(Guid guidPayHeadTemplateId);



        ///// PayHeadTemplateDetail..............x.......................x......................x..........x


        Task<PayHeadTemplateDetailResponseDto> CreatePayHeadTemplateDetail(PayHeadTemplateDetailDto UserForPayHeadTemplateDetail);

        List<PayHeadTemplateDetailDto> PayHeadTemplateDetailList();

        Task<PayHeadTemplateDetailDto> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId);

        Task<PayHeadTemplateDetailResponseDto> PayHeadTemplateDetailUpdate(PayHeadTemplateDetailDto UserForPayHeadTemplateDetail);

        Task<bool> DeletePayHeadTemplateDetail(Guid guidPayHeadTemplateDetailId);






        ///// EmployeeMonthlyPay..............x.......................x......................x..........x


        Task<EmployeeMonthlyPayResponseDto> CreateEmployeeMonthlyPay(EmployeeMonthlyPayDto UserForEmployeeMonthlyPay);

        List<EmployeeMonthlyPayDto> EmployeeMonthlyPayList();

        Task<EmployeeMonthlyPayDto> EmployeeMonthlyPayById(Guid guidEmployeeMonthlyPayId);

        Task<EmployeeMonthlyPayResponseDto> EmployeeMonthlyPayUpdate(EmployeeMonthlyPayDto UserForEmployeeMonthlyPay);

        Task<bool> DeleteEmployeeMonthlyPay(Guid guidEmployeeMonthlyPayId);




        ///// PayHeadDeduction..............x.......................x......................x..........x


        //Task<PayHeadDeductionResponse> CreatePayHeadDeduction(PayHeadDeductionDto UserForPayHeadDeductionDto);

        //List<PayHeadDeductionDto> PayHeadDeductionList();

        //Task<PayHeadDeductionDto> PayHeadDeductionById(Guid guidPayHeadDeductionId);

        //Task<PayHeadDeductionResponse> PayHeadDeductionUpdate(PayHeadDeductionDto UserForPayHeadDeductionDto);

        //Task<bool> DeletePayHeadDeduction(Guid guidPayHeadDeductionId);


    }
}
