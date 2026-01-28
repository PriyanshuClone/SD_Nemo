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

        Task<List<Audit_PayHeadTemplate>> GetAudit_PayHeadTemplateAsync();
        Task<List<Audit_PayHeadTemplate>> GetAudit_PayHeadTemplatebyidAsync(Guid id);
        Task<List<Audit_PayHeadTemplateDetail>> GetAudit_PayHeadTemplateDetailAsync();

        Task<List<Audit_PayHeadTemplateDetail>> GetAudit_PayHeadTemplatedetailsbyidAsync(Guid PayHeadTemplateDetailsId);
        ///// PayHeadTemplate.......................x...................x...............x...................................................x............................x

        Task<PayHeadTemplate> CreatePayHeadTemplateCommon(PayHeadTemplate payHeadTemplate);

        Task<PayHeadTemplate> PayHeadTemplateCommanById(Guid PayHeadTemplateId);
        // List<PayHeadTemplate> PayHeadTemplateListCommon();
        Task<List<PayHeadTemplate>> PayHeadTemplateListCommon(Guid? companyBranchId = null);


        List<PayHeadTemplate> PayHeadTemplateList(Guid? PayheadtemplateId = null);
        Task<PayHeadTemplate> PayHeadTemplateById(Guid guidPayHeadTemplateId);

        Task<PayHeadTemplate> PayHeadTemplateUpdate(PayHeadTemplate payHeadTemplate);

        Task<bool> DeletePayHeadTemplate(Guid guidPayHeadTemplateId);

        // PayHeadTemplateMapping
        Task<List<PayHeadTemplateMapping>> CreatePayHeadTemplateCommon(List<PayHeadTemplateMapping> payHeadTemplateMappings);
        Task<PayHeadTemplateMapping> CreatePayHeadTemplateonUpdate(PayHeadTemplateMapping payHeadTemplateMappings);
        Task<List<PayHeadTemplateMapping>> CreatePayHeadTemplateMappingsBatchAsync(List<PayHeadTemplateMapping> payHeadTemplateMappings);

        Task<PayHeadTemplateMapping> PayHeadTemplateUpdate(PayHeadTemplateMapping payHeadTemplateMappings);

        List<PayHeadTemplateMapping> PayHeadTemplateMappingList(Guid PayheadtemplateId);
        Task<bool> DeletePayHeadTemplateMapping(Guid guidPayHeadTemplateMappingId);

        // PayHeadTemplateDetails
        Task<List<PayHeadTemplateDetail>> CreatePayHeadTemplateCommon(List<PayHeadTemplateDetail> payHeadTemplateDetailList);
        Task<PayHeadTemplateDetail> CreatePayHeadTemplateonUpdate(PayHeadTemplateDetail payHeadTemplateDetailList);
        Task<List<PayHeadTemplateDetail>> CreatePayHeadTemplateDetailsBatchAsync(List<PayHeadTemplateDetail> payHeadTemplateDetailList);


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

        Task<List<Audit_EmployeeEsiDetail>> GetAudit_EmployeeEsiDetailAsync();

        //Task<EmployeeEsiDetail> EmployeeEsiDetailsById(Guid GuidEmployeeEsiDetailsId);

        Task<List<Audit_EmployeeEsiDetail>> GetAudit_EmployeeEsiIdAsync(Guid id);
        Task<EmployeeEsiDetail> EmployeeEsiDetailUpdate(EmployeeEsiDetail employeeEsiDetail);

        Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailsId);


        //EmployeeCtc....................x...........................x................................x....................................x................................x
        
         Task<EmployeeCtc> CreateEmployeeCtcComman(EmployeeCtc employeeCtc);

        Task<List<EmployeeCtc>> GetOldEmployeeCtcAsync(DateTime cutoffDate);
        Task AddHistoryRecordsAsync(List<Hist_Employeectc> historyData);

        void RemoveOldCtcs(List<EmployeeCtc> oldContacts);

        Task SaveChangesAsync();

        Task<List<Hist_Employeectc>> GetAllHist_ctcdata();


        Task<List<Hist_Employeectc>> GetAllHist_EmployeeCtcData();
        Task<List<EmployeeCtcDetail>> GetOldEmployeeCtcdetailAsync(DateTime cutoffDate);
        Task AddHistoryRecordsAsync(List<Hist_EmployeeCtcDetail> historyData);
        void RemoveOldCtcdetails(List<EmployeeCtcDetail> oldContacts);

        Task<List<Hist_EmployeeCtcDetail>> GetAllHist_ctcdetails();

        Task<List<Hist_EmployeeCtcDetail>> GetAllHist_EmployeeCtcDetail();
        Task<List<Salary>> GetOldEmployeeSalaryAsync(DateTime cutoffDate);
        Task AddHistoryRecordsAsync(List<Hist_Salary> historyData);
        void RemoveOldSalary(List<Salary> oldContacts);
        Task<List<Hist_Salary>> GetAllHist_Salary();

        Task<List<Hist_Salary>> GetAllHist_EmployeeSalary();
        Task<List<SalaryDetail>> GetOldEmployeeSalarydetailAsync(DateTime cutoffDate);
        Task AddHistoryRecordsAsync(List<Hist_Salarydetails> historyData);
        void RemoveOldSalarydetails(List<SalaryDetail> oldContacts);

        Task<List<Hist_Salarydetails>> GetAllHist_Salarydetails();
        Task<List<Hist_Salarydetails>> GetAllEmployeeHist_Salarydetails();
        Task<List<EmployeeCtc>> GetActiveEmployeeCtcsByEmployeeIds(List<Guid> employeeIds);
        Task BulkInactiveEmployeeCtcs(List<EmployeeCtc> ctcRecords);
        Task<List<EmployeeCtc>> BulkCreateMultipleEmployeeCtc(List<EmployeeCtc> employeeCtcs);
        Task BulkCreateEmployeeCtcDetails(List<EmployeeCtcDetail> employeeCtcDetails);

        Task<List<EmployeeCtcDetail>> CreateEmployeeCtcDetailComman(List<EmployeeCtcDetail> employeeCtcDetail);

        Task<List<Audit_EmployeeCTC>> GetAuditemployeectcsAsync();

        Task<List<Audit_EmployeeCTC>> GetAudit_Audit_EmployeeCtcIdAsync(Guid id);
        Task<List<Audit_EmployeeCtcDetail>> GetAudit_EmployeeCtcDetails();
        Task<List<Audit_EmployeeCtcDetail>> GetAudit_Audit_EmployeeCtcDetailIdAsync(Guid id);
        Task<EmployeeCtc> EmployeeCtcUpdateComman(EmployeeCtc employeeCtc);
        Task<List<EmployeeCtcDetail>> EmployeeCtcDetailUpdateComman(List<EmployeeCtcDetail> employeeCtcDetail);
        Task<List<EmployeeCtcDetail>> GetBasicAndDAByEmployeeAsync(Guid employeeId);
        Task<List<EmployeeCtc>> EmployeeCtcCommanList(Guid? companyBranchId = null);

        Task<List<EmployeeCtc>> EmployeeCtcCommanAllList(Guid? companyBranchId = null);

        Task<EmployeeCtc> EmployeeCtcCommanById(Guid EmployeeCtcById);
        Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeCtcId);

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

        Task<EmployeePfDetail> GetEmployeePfDetailByEmployeeId(Guid employeeId);


    }
}
