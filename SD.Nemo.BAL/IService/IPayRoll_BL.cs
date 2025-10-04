using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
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

        //Task<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsById(Guid EmployeeID);
        List<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsById(Guid EmployeeId);

        Task<EmployeeEsiDetailResponseDto> EmployeeEsiDetailUpdate(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail);

        Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailId);

        // EmployeeCtc

        Task<EmployeeCtcResponseDto> CreateEmployeeCtcComman(EmployeeCtcCommanDto UserForEmployeeCtcComman);

        Task<EmployeeCtcResponseDto> CreateMultipleEmployeeCtc(List<EmployeeCtcCommanDto> obj_EmployeeCtcCommanDtos);

        Task<EmployeeCtcResponseDto> EmployeeCtcUpdateComman(EmployeeCtcCommanDto UserForEmployeeCtcCommanDto);

        Task<List<EmployeeCtcFieldResponse>> EmployeeCtcCommanList(Guid? companyBranchId = null);

        Task<List<EmployeeCtcDto>> GetEmployeeCtcList(Guid? companyBranchId = null);

        Task<EmployeeCtcFieldResponse> EmployeeCtcCommanById(Guid EmployeeCtcById);
        Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeId);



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

        // PayHead.......................x............................x.............................x............................x..................................x
        Task<PayHeadResponseDto> CreatePayHead(PayHeadDto UserForPayHead);

        List<PayHeadDto> PayHeadList();

        Task<PayHeadDto> PayHeadById(Guid guidPayHeadId);

        Task<PayHeadResponseDto> PayHeadUpdate(PayHeadDto UserForPayHead);

        Task<bool> DeletePayHead(Guid guidPayHeadId);

        // PayHeadDetailDto.....................x................................x.........................x................................x......................................x
        Task<PayHeadDetailResponse> CreatePayHeadDetail(PayHeadDetailDto UserForPayHeadDetailDto);

        List<PayHeadFieldResponseList> PayHeadDetailList();

        Task<PayHeadDetailDto> PayHeadDetailById(Guid guidPayHeadDetailId);

        Task<PayHeadDetailResponse> PayHeadDetailUpdate(PayHeadDetailDto UserForPayHeadDetailDto);

        Task<bool> DeletePayHeadDetail(Guid guidPayHeadDetailId);

        /// <summary>
        ///payheadCalCutaion.........................x................................x.......................................x....................................x

        //List<PayHeadFieldResponseList> PayHeadCommanList();

        //Task<List<PayHeadFieldResponseList>> GetPayHeadDataAsync();
        Task<List<PayHeadTemplate>> GetPayHeadTemplateIdsAndNames();
        Task<List<PayHeadFieldResponseList>> PayHeadCommanList(Guid? companyBranchId = null);

        ///// payheadtemplate.................x.................x................x..........x


        Task<PayHeadTemplateResponseDto> CreatePayHeadTemplateCommon(PayHeadTemplateCommonDto UserForPayHeadTemplateCommonDto);

        //List<PayHeadTemplateCommanResponseByIdDto> PayHeadTemplateCommanById(Guid PayHeadTemplateId);


        //Task<List<PayHeadTemplateCommanResponseByIdDto>> PayHeadTemplateCommanById(Guid PayHeadTemplateId);

        Task<PayHeadTemplateCommanResponseDto> PayHeadTemplateCommanById(Guid PayHeadTemplateId);

        Task<List<PayHeadTemplateCommanResponseDto>> PayHeadTemplateListCommon(Guid? companyBranchId = null);

        List<PayHeadTemplateDto> PayHeadTemplateList(Guid PayheadtemplateId);

        Task<PayHeadTemplateDto> PayHeadTemplateById(Guid guidPayHeadTemplateId);

        List<PayHeadTemplateFeildResponseDto> PayHeadTemplateDetailList();

        Task<PayHeadTemplateFeildResponseDto> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId);

        Task<PayHeadTemplateResponseDto> PayHeadTemplateUpdate(PayHeadTemplateCommonDto UserForPayHeadTemplate);

        List<PayHeadTemplateMappingDto> PayHeadTemplateMappingList(Guid PayheadtemplateId);

        Task<bool> DeletePayHeadTemplateMapping(Guid guidPayHeadTemplatemappingId);



        Task<bool> DeletePayHeadTemplate(Guid guidPayHeadTemplateId);
        //PayheadGroupComman..................x.....................x...............................x...................x
        //List<PayHeadGroupDto> PayHeadGroupCommanList();

        Task<List<PayHeadGroupDto>> PayHeadGroupCommanList();
        Task<PayHeadGroupDto> PayHeadGroupCommanListByID(Guid guidpayHeadGroupById);

        ///// PayHeadGroupMapping..............x.......................x......................x..........x



        Task<PayHeadGroupMappingResponse> CreatePayHeadGroupMappingDto(PayHeadGroupMappingDto UserForPayHeadGroupMapping);

        List<PayHeadGroupCommanFieldResponseDto> PayHeadGroupMappingList();

        Task<PayHeadGroupCommanFieldResponseDto> payHeadGroupMappingDtoById(Guid guidpayHeadGroupMappingBylId);

        Task<PayHeadGroupMappingResponse> PayHeadGroupMappingDtoUpdate(PayHeadGroupMappingDto UserForPayHeadGroupMapping);


        Task<bool> DeletepayHeadGroupMapping(Guid guidpayHeadGroupMappingBylId);






        ///// EmployeeMonthlyPay..............x.......................x......................x..........x


        Task<EmployeeMonthlyPayResponseDto> CreateEmployeeMonthlyPay(EmployeeMonthlyPayDto UserForEmployeeMonthlyPay);

        List<EmployeeMonthlyPayDto> EmployeeMonthlyPayList();

        Task<EmployeeMonthlyPayDto> EmployeeMonthlyPayById(Guid guidEmployeeMonthlyPayId);

        Task<EmployeeMonthlyPayResponseDto> EmployeeMonthlyPayUpdate(EmployeeMonthlyPayDto UserForEmployeeMonthlyPay);

        Task<bool> DeleteEmployeeMonthlyPay(Guid guidEmployeeMonthlyPayId);




        /// PayHeadGroupDto..............x.......................x......................x..........x


        Task<PayHeadGroupResponse> CreatePayHeadGroup(PayHeadGroupDto UserForPayHeadGroupDto);

        List<PayHeadGroupDto> PayHeadGroupList();

        Task<PayHeadGroupDto> PayHeadGroupById(Guid guidPayHeadGroupById);

        Task<PayHeadGroupResponse> PayHeadGroupUpdate(PayHeadGroupCommanDto UserForPayHeadGroupDto);

        Task<bool> DeletePayHeadGroup(Guid guidPayHeadGroupById);


        Task<List<EmployeeCtc>> GetEmployeesWithTDSAsync(Guid? companyBranchId = null);

        Task<List<TDSSalaryResponseDto>> GetEmployeeSalaryByYear(Guid employeeId, Guid financialYearId);

        //Task<UpdateEmployeeTdsDto> UpdateEmployeeTdsAsync(UpdateEmployeeTdsDto request);


        Task<bool> UpdateEmployeeTdsAsync(List<UpdateEmployeeTdsDto> requestList);
        //Task<List<UpdateEmployeeTdsDto>> UpdateEmployeeTdsAsync(List<UpdateEmployeeTdsDto> requestList);

        // Task<Guid?> APIEmployeeExists(string employeeCode);
        //Task<List<EmployeeBasicShortViewDto>> GetEmployeesByBranchId(Guid branchId);
        Task<List<string>> CheckEmployeesExistenceAsync(List<string> employeeCodes);

        //Task<EmployeeCtcRequestDto> EmployeeCTCExists(Guid employeeId);


        Task<Guid?> EmployeeCTCExist(Guid employeeId);

        Task<string> InactiveCurrentCTC(Guid employeeCtcId);
        Task<List<EmployeePayHeadDto>> GetBasicAndDAByEmployeeAsync(Guid employeeId);
    }
}
