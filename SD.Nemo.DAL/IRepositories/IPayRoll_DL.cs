using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IPayRoll_DL
    {
        Task<PayHead> CreatePayHead(PayHead payHead);
        List<PayHead> PayHeadList();
        Task<PayHead> PayHeadById(Guid guidPayHeadId);

        Task<PayHead> PayHeadUpdate(PayHead payHead);

        Task<bool> DeletePayHead(Guid guidPayHeadId);

        //payheaddetail...............................x...................................x........................................x....................................x

        Task<PayHeadDetail> CreatePayHeadDetail(PayHeadDetail payHeadDetail);
        List<PayHeadDetail> PayHeadDetailList();
        Task<PayHeadDetail> PayHeadDetailById(Guid guidPayHeadDetailId);

        Task<PayHeadDetail> PayHeadDetailUpdate(PayHeadDetail payHeadDetail);

        Task<bool> DeletePayHeadDetail(Guid guidPayHeadDetailId);

        //payheadcalculation..............x............................x....................x......................x....................................x.................x


        //List<PayHead> PayHeadCommanList();
        Task<List<PayHeadTemplate>> GetPayHeadTemplateIdsAndNames();
        Task<List<PayHead>> PayHeadCommanList(Guid? companyBranchId = null);




        ///// PayHeadTemplate.......................x...................x...............x...................................................x............................x

        Task<PayHeadTemplate> CreatePayHeadTemplateCommon(PayHeadTemplate payHeadTemplate);

        Task<PayHeadTemplate> PayHeadTemplateCommanById(Guid PayHeadTemplateId);
        // List<PayHeadTemplate> PayHeadTemplateListCommon();
        Task<List<PayHeadTemplate>> PayHeadTemplateListCommon(Guid? companyBranchId = null);


        List<PayHeadTemplate> PayHeadTemplateList(Guid PayheadtemplateId);
        Task<PayHeadTemplate> PayHeadTemplateById(Guid guidPayHeadTemplateId);

        Task<PayHeadTemplate> PayHeadTemplateUpdate(PayHeadTemplate payHeadTemplate);

        Task<bool> DeletePayHeadTemplate(Guid guidPayHeadTemplateId);

        // PayHeadTemplateMapping
        Task<List<PayHeadTemplateMapping>> CreatePayHeadTemplateCommon(List<PayHeadTemplateMapping> payHeadTemplateMappings);
        Task<PayHeadTemplateMapping> CreatePayHeadTemplateonUpdate(PayHeadTemplateMapping payHeadTemplateMappings);

        Task<PayHeadTemplateMapping> PayHeadTemplateUpdate(PayHeadTemplateMapping payHeadTemplateMappings);

        List<PayHeadTemplateMapping> PayHeadTemplateMappingList(Guid PayheadtemplateId);
        Task<bool> DeletePayHeadTemplateMapping(Guid guidPayHeadTemplateMappingId);

        // PayHeadTemplateDetails
        Task<List<PayHeadTemplateDetail>> CreatePayHeadTemplateCommon(List<PayHeadTemplateDetail> payHeadTemplateDetailList);
        Task<PayHeadTemplateDetail> CreatePayHeadTemplateonUpdate(PayHeadTemplateDetail payHeadTemplateDetailList);


        List<PayHeadTemplateDetail> PayHeadTemplateDetailList();

        Task<PayHeadTemplateDetail> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId);

        Task<PayHeadTemplateDetail> PayHeadTemplateUpdate(PayHeadTemplateDetail payHeadTemplateDetail);
        //PayheadGroupComman..................x........................x.................................x

        //List<PayHeadGroup> PayHeadGroupCommanList();

        Task<List<PayHeadGroup>> PayHeadGroupCommanList();
        Task<PayHeadGroup> PayHeadGroupCommanListByID(Guid guidpayHeadGroupBylId);


        ///// PayHeadGroupMappingDto.......................x...................x...............x...........x

        Task<PayHeadGroupMapping> CreatePayHeadGroupMappingDto(PayHeadGroupMapping payHeadTemplateDetail);
        List<PayHeadGroupMapping> PayHeadGroupMappingList();
        Task<PayHeadGroupMapping> payHeadGroupMappingDtoById(Guid guidpayHeadGroupMappingBylId);

        Task<PayHeadGroupMapping> PayHeadGroupMappingDtoUpdate(PayHeadGroupMapping payHeadTemplateDetail);
        Task<PayHeadGroupMapping> PayHeadGroupUpdate(PayHeadGroupMapping payHeadTemplateDetail);


        Task<bool> DeletepayHeadGroupMapping(Guid guidpayHeadGroupMappingBylId);


        ///// PayHeadGroup.......................x...................x...............x...........x



        Task<PayHeadGroup> CreatePayHeadGroup(PayHeadGroup payHeadGroup);
        List<PayHeadGroup> PayHeadGroupList();
        Task<PayHeadGroup> PayHeadGroupById(Guid guidPayHeadGroupById);

        Task<PayHeadGroup> PayHeadGroupUpdate(PayHeadGroup payHeadGroup);

        Task<bool> DeletePayHeadGroup(Guid guidPayHeadGroupById);






        ///// EmployeeMonthlyPay.......................x...................x...............x...........x



        Task<EmployeeMonthlyPay> CreateEmployeeMonthlyPay(EmployeeMonthlyPay employeeMonthlyPay);
        List<EmployeeMonthlyPay> EmployeeMonthlyPayList();
        Task<EmployeeMonthlyPay> EmployeeMonthlyPayById(Guid guidEmployeeMonthlyPayId);

        Task<EmployeeMonthlyPay> EmployeeMonthlyPayUpdate(EmployeeMonthlyPay employeeMonthlyPay);

        Task<bool> DeleteEmployeeMonthlyPay(Guid guidEmployeeMonthlyPayId);





        // EmployeeEsiDetail..............x.....................x.............................x..........................x...............................x.....................x


        Task<EmployeeEsiDetail> CreateEmployeeEsiDetail(EmployeeEsiDetail employeeEsiDetail);

        List<EmployeeEsiDetail> EmployeeEsiDetailsList();

        List<EmployeeEsiDetail> EmployeeEsiDetailsById(Guid EmployeeId);

        //Task<EmployeeEsiDetail> EmployeeEsiDetailsById(Guid GuidEmployeeEsiDetailsId);

        Task<EmployeeEsiDetail> EmployeeEsiDetailUpdate(EmployeeEsiDetail employeeEsiDetail);

        Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailsId);


        //EmployeeCtc....................x...........................x................................x....................................x................................x
        
         Task<EmployeeCtc> CreateEmployeeCtcComman(EmployeeCtc employeeCtc);

        Task<List<EmployeeCtc>> GetActiveEmployeeCtcsByEmployeeIds(List<Guid> employeeIds);
        Task BulkInactiveEmployeeCtcs(List<EmployeeCtc> ctcRecords);
        Task<List<EmployeeCtc>> BulkCreateMultipleEmployeeCtc(List<EmployeeCtc> employeeCtcs);
        Task BulkCreateEmployeeCtcDetails(List<EmployeeCtcDetail> employeeCtcDetails);

        Task<List<EmployeeCtcDetail>> CreateEmployeeCtcDetailComman(List<EmployeeCtcDetail> employeeCtcDetail);

        Task<EmployeeCtc> EmployeeCtcUpdateComman(EmployeeCtc employeeCtc);
        Task<List<EmployeeCtcDetail>> EmployeeCtcDetailUpdateComman(List<EmployeeCtcDetail> employeeCtcDetail);
        Task<List<EmployeeCtcDetail>> GetBasicAndDAByEmployeeAsync(Guid employeeId);
        Task<List<EmployeeCtc>> EmployeeCtcCommanList(Guid? companyBranchId = null);

        Task<List<EmployeeCtc>> EmployeeCtcCommanAllList(Guid? companyBranchId = null);

        Task<EmployeeCtc> EmployeeCtcCommanById(Guid EmployeeCtcById);
        Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeCtcId);


        // Employee Allowed Leaves

        Task<EmployeeAllowedLeaves> CreateEmployeeAllowedLeaves(EmployeeAllowedLeaves employeeAllowedLeaves);

        List<EmployeeAllowedLeaves> EmployeeAllowedLeavesList();

        Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesById(Guid employeeAllowedLeavesId);

        Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesUpdate(EmployeeAllowedLeaves employeeAllowedLeaves);

        Task<bool> DeleteEmployeeAllowedLeaves(Guid employeeAllowedLeavesId);


        // Employee Leaves Taken

        Task<EmployeeLeavesTaken> CreateEmployeeLeavesTaken(EmployeeLeavesTaken employeeLeavesTaken);

        List<EmployeeLeavesTaken> EmployeeLeavesTakenList();

        Task<EmployeeLeavesTaken> EmployeeLeavesTakenById(Guid employeeLeavesTakenId);

        Task<EmployeeLeavesTaken> EmployeeLeavesTakenUpdate(EmployeeLeavesTaken employeeLeavesTaken);

        Task<bool> DeleteEmployeeLeavesTaken(Guid employeeLeavesTakenId);

        ////=======================================
        Task<List<EmployeeCtc>> GetEmployeesWithTDSAsync(Guid? companyBranchId = null);

        UtilityFinancialYear GetFinancialYearById(Guid financialYearId);

        List<(int Year, int Month)> GetYearMonthRange(string startingYearMonth, string endingYearMonth);


        Task<List<FixedSalaryResponseModelDto>> GetEmployeeDetailFixedSalary(Guid employeeId, int year, int month);

        //Task<UpdateEmployeeTdsDto> UpdateEmployeeTdsAsync(UpdateEmployeeTdsDto request);


        Task<bool> UpdateEmployeeTds(List<UpdateEmployeeTdsDto> dtos);
        //Task<List<UpdateEmployeeTdsDto>> UpdateEmployeeTdsAsync(List<UpdateEmployeeTdsDto> requests);

        //Task<Guid?> APIEmployeeExists(string employeeCode);
        //Task<List<EmployeeBasicShortViewDto>> GetEmployeesByBranchId(Guid branchId);
        Task<List<string>> GetExistingEmployeeCodesAsync(List<string> employeeCodes);



        //Task<Guid?> EmployeeCTCExists(Guid employeeId);



        Task<Guid?> EmployeeCTCExist(Guid employeeId);


        Task<bool> InactiveCurrentCTC(Guid employeeCtcId);


    }
}
