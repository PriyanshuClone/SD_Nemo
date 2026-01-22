using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SD.Nemo.DAL.Repositories.AttendenceSource_DL;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IAttendenceSource_DL
    {
        Task AddAttendenceAsync(AttendenceSource attendence);
        Task<AttendenceSource> GetByNameAsync(string name); //unique name 
        Task<IEnumerable<AttendenceSource>> GetAttendencesAsync();
        Task<AttendenceSource> GetAttendenceByIdAsync(Guid id);
        Task UpdateAttendenceAsync(AttendenceSource attendence);
        Task<List<Audit_AttendenceSource>> GetAudit_AttendenceSourcesAsync();
        Task<Audit_AttendenceSource?> GetAudit_AttendenceSourceByIdAsync(Guid SourceID);
        Task DeleteAttendenceAsync(Guid id);

        Task<List<EmployeeAttendanceSource>> GetAllEmployeeAttendanceSourcesAsync();
        Task<List<EmployeeAttendanceSource>> GetEmployeeAttendanceSourcesByEmployeeIdAsync(Guid employeeId);
        Task<EmployeeAttendanceSource> GetEmployeeAttendanceSourceByEmployeeIdAndSourceIdAsync(Guid employeeId, Guid sourceId);
        Task<EmployeeAttendanceSource?> GetEmployeeAttendanceSourceByIdAsync(Guid id);
        Task<EmployeeAttendanceSource> CreateOrUpdateEmployeeAttendanceSourceAsync(EmployeeAttendanceSource employeeAttendanceSource);

        //EmployeeMovement DAl interface---
        Task CreateMovementAsync(EmployeeMovement movement);
        Task<List<EmployeeMovement>> GetOldEmployeeMovementAsync(DateTime cutoffDate);

        /// <summary>
        /// Gets the latest check-in movement time for an employee on a specific date
        /// </summary>
        /// <param name="employeeId">Employee ID</param>
        /// <param name="date">Date to get movements for</param>
        /// <returns>Latest check-in movement for the specified date, or null if not found</returns>
        Task<EmployeeMovement?> GetLatestCheckInByDateAsync(Guid employeeId, DateTime date);

        /// <summary>
        /// Gets the latest check-out movement time for an employee on a specific date
        /// </summary>
        /// <param name="employeeId">Employee ID</param>
        /// <param name="date">Date to get movements for</param>
        /// <returns>Latest check-out movement for the specified date, or null if not found</returns>
        Task<EmployeeMovement?> GetLatestCheckOutByDateAsync(Guid employeeId, DateTime date);
        Task AddHistoryRecordsAsync(List<Hist_Employeemovement> historyData);
        void RemoveOldmovement(List<EmployeeMovement> oldContacts);
        Task SaveChangesAsync();

        Task<bool> IsOvertimeAllowedAsync(Guid employeeId);

        Task<EmployeeAttendanceSource?> GetAttendanceSourceAsync(Guid employeeId, Guid sourceId);
        Task InsertMovementAsync(EmployeeMovement movement);

        // Optimized bulk upload methods
        Task<List<EmployeeAttendanceSource>> GetAttendanceSourcesByEmployeeAndSourceIdsAsync(List<(Guid EmployeeId, Guid SourceID)> employeeSourcePairs);
        Task<List<EmployeeBasicDetail>> GetEmployeesByIdsAsync(List<Guid> employeeIds);
        Task BulkInsertMovementsAsync(List<EmployeeMovement> movements);


        Task<OvertimeDailyDetail?> UpsertOvertimeAfterCheckoutAsync(Guid employeeId, Guid shiftId, Guid branchOtSettingId, DateTime checkoutTime);
        Task<List<EmployeeMovement>> GetMovementsByEmployeeIdAsync(Guid employeeId);
        Task<List<EmployeeMovement>> GetAllMovementsAsync(Guid? companyBranchId = null);

        Task<List<Guid>> GetManagedEmployeeIdsAsync(Guid managerId);
        Task<List<EmployeeMovement>> EmployeeMovementsByDateRangeAsync(List<Guid> employeeIds, DateTime startDate, DateTime endDate);

        Task<List<EmployeeMovement>> GetEmployeeMovementsByEmployeeIdAsync(Guid employeeId, DateTime startDate, DateTime endDate);

        Task<EmployeeAttendencepolicy> GetPolicy(Guid employeeId, int month, int year);
        Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(Guid shiftId, DateTime date);
        Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(Guid shiftId, DateTime fromDate, DateTime toDate);
        //Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(List<Guid> shiftIds, DateTime date);
        Task<int> GetEmployeesCountInShiftAsync(Guid shiftId, DateTime date);
        Task<List<AttendanceDtos>> EvaluateMonthlyAttendanceByEmployee(Guid employeeId, int month, int year);
        Task<AttendencePolicy> CreatePolicyAsync(AttendencePolicy policy);
        Task<List<AttendencePolicy>> GetAllPoliciesAsync();
        Task<AttendencePolicy?> GetPolicyByIdAsync(Guid id);
        Task<AttendencePolicy?> UpdatePolicyAsync(AttendencePolicy policy);
        Task DeactivateAllPoliciesAsync();

        //Employee Daily Summary
        Task<List<EmployeeMovement>> EmployeeDailySummary(Guid? companyBranchId = null);

        //Get manager by id
        Task<List<EmployeeMovement>> GetEmployeeMovementsByManagerIdAsync(Guid managerId);
        //Task<List<EmployeeBasicDetail>> GetEmployeeMovementsByManagerIdAsync(Guid managerId);

        //Holiday Master
        Task AddholidayMaster(HolidayMaster master);
        Task<List<HolidayMaster>> BulkCreateHolidayMaster(List<HolidayMaster> masters);
        Task<HolidayMaster> GetAllmasterbyid(Guid id);
        Task<IEnumerable<HolidayMaster>> GetAlHolidayMAsterAsync(Guid? companyBranchId = null);
        Task UpdateHolidayMasterAsync(HolidayMaster master);
        Task DeleteholidayMaster(Guid id);

        //Regularization Type Master
        Task AddRegularizationTypeMaster(RegularizationTypeMaster master);

        Task UpdateRegularizationTypeMaster(RegularizationTypeMaster master);

        Task<RegularizationTypeMaster> GetARegularizationTypeMasterid(Guid id);
        Task<List<RegularizationTypeMaster>> GetRegularizationTypeMaster();

        //// Regularization attendence
        Task AddRegularizationRequest(AttendanceRegularizationRequest Request);
        Task<IEnumerable<AttendanceRegularizationRequest>> GetAllRegularizationRequest();
        Task<IEnumerable<AttendanceRegularizationRequest>> GetRegularizationRequestByEmployeeId(Guid employeeId);
        Task<IEnumerable<AttendanceRegularizationRequest>> GetRegularizationRequestByManagerId(Guid managerId);
        Task<AttendanceRegularizationRequest> GetRegularizationRequestByIdAsync(Guid requestId);
        Task UpdateRegularizationRequestAsync(AttendanceRegularizationRequest request);
        Task UpdateEmployeeAttendanceFromRegularizationAsync(AttendanceRegularizationRequest request);

        // Leave Master
        Task AddLeaveMasterAsync(LeaveTypeMaster leave);
        Task<List<LeaveTypeMaster>> GetAllLeaveMasterAsync();

        Task<LeaveTypeMaster> GetAllLeaveMasterbyid(Guid id);
        Task UpdateLeaveMasterAsync(LeaveTypeMaster master);

        //manager Approvel Screen


        //Employee Dashbaord
        Task<List<AttendanceRegularizationRequest>> GetAlllEmployeeDashboard();

        //leaveapply

        Task<EmployeeBasicDetail> GetEmployeeByIdAsync(Guid employeeId);

        Task<EmployeeleaveDetail> GetEmployeeLeaveDetailsAsync(Guid employeeId, Guid leaveTypeId, Guid financialYearId);
        Task AddLeaveApplyAsync(LeaveApply apply);
        Task<IDbContextTransaction> BeginTransactionAsync();

        Task<List<LeaveApply>> GetRejectedLeavesByEmployeeIdAsync(Guid employeeId);

        Task<int> GetTotalLeavesAppliedThisMonthAsync(Guid employeeId, Guid leaveTypeMasterId, int month, int year);

        Task<List<LeaveTypeMaster>> GetAllLeaveTypesAsync();


        Task<List<LeaveApply>> GetAllLeaveApplications();
        Task<LeaveApply> GetLeaveApplicationById(Guid LeaveApplyId);
        Task<EmployeeleaveDetail> AddLeaveDetailsAsync(EmployeeleaveDetail entity);
        Task<List<EmployeeleaveDetail>> AddLeaveDetailsBulkAsync(List<EmployeeleaveDetail> entities);
        Task<List<LeaveApply>> GetEmployeeLeaveDetails(Guid employeeId, Guid? leaveYearId = null);


        Task<List<EmployeeBasicDetail>> GetAllEmployeesAsync();
        Task UpdateEmployeeLeaveDetailsAsync(EmployeeleaveDetail leaveDetail);

        Task AddEmployeeLeaveDetailsAsync(EmployeeleaveDetail leaveDetail);

        Task<Guid?> GetLeaveTypeIdByNameAsync(string leaveTypeName);


        //\leaveapply
        Task<List<EmployeeMovement>> GetAllMovementsAsyncc();

        Task Addleavedetails(EmployeeleaveDetail leavedetail);

        Task<(List<EmployeeleaveDetail> Data, int TotalCount)> GetAllLeavedetailsPaged(int pageNumber, int pageSize);
        Task<List<EmployeeleaveDetail>> GetAllLeavedetails();

        Task<List<EmployeeleaveDetail>> GetAllLeavedetailsbyEmployeeid(Guid Employeeid);
        Task<List<EmployeeleaveDetail>> GetAllLeavedetailsbyEmployeeLeaveDetailId(Guid EmployeeleaveDetailID);

        Task<EmployeeleaveDetail> GetLeaveDetailByIdAsync(Guid id);
        Task UpdateLeaveDetailsAsync(EmployeeleaveDetail leaveDetail);

        Task<EmployeeleaveDetail?> GetEmployeeLeaveDetailByIdAsync(Guid employeeId, Guid leaveTypeId);

        Task<bool> UpdateLeaveRequestStatusAsync(Guid id, string newStatus);
        Task<List<LeaveApply>> GetleaveRequestsByManagerIdAsync(Guid managerId);

        Task<List<LeaveApply>> GetAllLeaveAction();

        Task<List<CompanyBranch>> GetAllBranchesAsync();
        Task<CompanyBranch> GetBranchByIdAsync(Guid branchId);

        Task<List<DailyAttendanceDto>> GetEmployeeAttendanceSummaryAsync(Guid employeeId, string month, string year);
        Task<Dictionary<Guid, List<DailyAttendanceDto>>> GetTeamAttendanceSummaryAsync(Guid managerId, string month, string year);

        Task<string> SaveEmployeeMonthlyAttendanceAsync(Guid employeeId, string month, string year , Guid? BranchOTSettingID);

        Task<string> SaveAllEmployeesMonthlyAttendanceParallelAsync(string month, string year);

        Task<List<EmployeeAttendance>> GetEmployeeMonthlyAttendanceListAsync(Guid employeeId, string month, string year);
        Task<List<Guid>> GetTeamMemberIdsAsync(Guid managerId);

        Task<List<EmployeeAttendance>> GetAttendanceByMonthYearAsync(string month, string year);

        /// <summary>
        /// Gets distinct month and year combinations from EmployeeAttendances table
        /// </summary>
        /// <returns>List of distinct month and year combinations</returns>
        Task<List<MonthYearDTO>> GetEmployeeAttendanceDistinctMonthYearAsync();

        /// <summary>
        /// Gets distinct month and year combinations from employeeAttendanceDailyDetails table for a specific employee
        /// </summary>
        /// <param name="employeeId">Employee ID to filter by</param>
        /// <returns>List of distinct month and year combinations</returns>
        Task<List<MonthYearDTO>> GetEmployeeDailyAttendanceDistinctMonthYearAsync(Guid employeeId);


        Task<bool> UpdateEmployeeLeaveCountsAsync(Guid employeeId, Guid leaveTypeId, DateTime startDate, DateTime endDate);

        ///register hr on board------

        Task<HrRegisterEmployeeDto> RegisterByHr(HrRegisterEmployeeDto model);

        Task<List<HrRegisterEmployeeDto>> RegisterByHrBulk(List<HrRegisterEmployeeDto> models);

        Task<List<HrRegisterEmployeeDto>> GetEmployeesAsync();

        ///end--

        Task<Guid> SaveBasicDetailTempAsync(EmployeeBasicdetaildto basicDetailDto, string submittedBy);

        Task<Guid> SaveEmployeeDetailsTempAsync(EmployeeCombinedDetailDto employeeDetailDto, string submittedBy);

        Task<bool> UpdateBasicDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBasicdetaildto basicDetailDto, string modifiedBy);
        Task<bool> UpdatepersonalDetailTempByEmployeeIdAsync(Guid employeeId, EmployeePersonalDetailsDto personalDetailDto, string modifiedBy);
        Task<bool> UpdatecontactDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeContactDetailsDto contactDetailDto, string modifiedBy);
        Task<bool> UpdateAddressDetailTempByEmployeeIdAsync(Guid employeeId, AddressDetailRequestsDto addressDetailDto, string modifiedBy);
        Task<string> UpdateFamilyDetailTempByEmployeeIdAsync(Guid employeeId, List<EmployeeFamilyDetailsDto> familyDetailDto, string modifiedBy);
        Task<string> UpdateFamilycontactDetailTempByEmployeeIdAsync(Guid employeeId, List<EmployeeContactDetaalFamilyDto> contactfamilydto, string modifiedBy);
        Task<string> UpdateEmployeeIdentificationProofsDtoTempByEmployeeIdAsync(Guid employeeId, List<EmployeeIdentificationProofsDto> IdentificationProofs, string modifiedBy);

            Task<List<EmployeeBasicdetaildto>> GetEmployeeBasicDetailsByIdAsync(Guid employeeId);
        Task<Guid> SaveBankDetailTempAsync(EmployeeBankDetaelDto bankDetailDto, string submittedBy);

        Task<bool> UpdateBankDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBankDetaelDto bankDetailDto, string submittedBy);
        Task<List<EmployeeBankDetaelDto>> GetEmployeebankDetailsByIdAsync(Guid employeeId);


        Task<Guid> SaveStatutoriesTempAsync(EmployeeStatutoriesIdentityNoDto StatutoriesDto, string submittedBy);

        Task<bool> UpdateStatutoriesTempByEmployeeIdAsync(Guid employeeId, EmployeeStatutoriesIdentityNoDto statutoriesDetailDto, string submittedBy);
        Task<List<EmployeeStatutoriesIdentityNoDto>> GetEmployeeStatutoriesByIdAsync(Guid employeeId);

        Task<Guid> SaveemployeefamilydetailsTempAsync(EmployeeFamilyDetailsDto familyDto, string submittedBy);

        Task<bool> UpdatefamilyTempByEmployeeIdAsync(Guid employeeId, EmployeeFamilyDetailsDto familyDetailDto, string submittedBy);

        Task<Guid> SaveemployeenomineedetailsTempAsync(EmployeeNomineesDto nomineeDto, string submittedBy);

        Task<List<EmployeeNomineesDto>> GetEmployeeNomineesByIdAsync(Guid employeeId);
        Task<List<EmployeeFamilyDetailsDto>> GetEmployeeFamilyDetailsByIdAsync(Guid employeeId);

        Task<Guid> SavePfPreviousEmployeeDetailsTempAsync(PfPreviousEmployeeDetailsDto previousDto, string submittedBy);

        Task<bool> UpdatepfpreviousTempByEmployeeIdAsync(Guid employeeId, PfPreviousEmployeeDetailsDto previousDto, string submittedBy);
        Task<List<PfPreviousEmployeeDetailsDto>> GetPfPreviousEmployeeDetailsByIdAsync(Guid employeeId);
        Task<List<EmployeeMedicalDetailDto>> GetEmployeeMedicalDetailsByIdAsync(Guid employeeId);
        Task<List<DeclarationAndAgreementDto>> GetDeclarationAndAgreementByIdAsync(Guid employeeId);

        Task<List<EmployeeCombinedDetailDto>> GetEmployeeTempDetailsByIdAsync(Guid employeeId);


        //medical
        Task<Guid> SaveEmployeeMedicalDetailsTempAsync(EmployeeMedicalDetailDto previousDto, string submittedBy);
        Task<bool> UpdateEmployeeMedicalDetailsByEmployeeIdAsync(Guid employeeId, EmployeeMedicalDetailDto medicaldto, string submittedBy);

        //declaration
        Task<Guid> SaveEmployeeDecelarationTempAsync(DeclarationAndAgreementDto Dto, string submittedBy);

        Task<bool> UpdateEmployeeDecelarationByEmployeeIdAsync(Guid employeeId, DeclarationAndAgreementDto declarationDto, string submittedBy);
        //education
        Task<Guid> SaveeducationDetailTempAsync(EmployeeEducationDetailsDto educationDetailDto, string submittedBy);

        Task<bool> UpdateEducationDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeEducationDetailsDto educationDetailDto, string modifiedBy);     
        Task<List<EmployeeEducationDetailsDto>> GetEmployeeEducationDetailsByIdAsync(Guid employeeId);

        ///

        Task ApproveEmployeeFamilyContacts(Guid employeeFamilyId, string approvedBy);

        Task ApproveEmployeeDataAsync(Guid employeeId, string approvedBy);

        Task ApproveEmployeepersonalDataAsync(ApproveEmployeeRequestDto request, string approvedBy);

        Task ApproveEmployeeDataAsync(ApproveEmployeeRequestDto request, string approvedBy);

        Task<DashboardSummaryDto> GetDashboardSummaryDistinctAsync();

        Task<List<object>> GetEmployeesByStatusAsync(string status);

        Task<object> GetEmployeeRecordsAsync(string status, Guid employeeId);
        Task<List<string>> GetExistingEmailsAsync(List<string> emails);
        Task BulkInsertEmployeesAsync(List<Employee> employees);

        Task UpdateOnboardingStatusFromTempBatchByEmailAsync(string email);

        Task<OnboardingStatusSummary> UpdateOnboardingStatusFromTempBatchesAsync(Guid employeeId);

        Task<OnboardingStatusSummary> UpdateAllOnboardingStatusesFromTempBatchesAsync();

        Task<List<EmployeeFormStatus>> GetEmployeeFormStatusesAsync(Guid employeeId);

        Task<HRReview> SaveHRReviewAsync(Guid employeeId, string status, string remark = null);

        Task<HRReview> GetHRReviewAsync(Guid employeeId);
        Task<List<SD.Nemo.DAL.Models.HRReviewListDto>> GetHRReview(string status);

        Task<DashboardSummaryDto> GetDashboardSummaryFromOnBoardStatusesAsync();
        Task<DashboardSummaryDto> GetHRDashboardSummaryFromOnBoardStatusesAsync();

        Task<List<EmployeeOnBoardDto>> GetEmployeeOnBoardListAsync(Guid? byEmployeeId = null);


        Task<BranchLeaveEncashmentSetting> AddAsync(BranchLeaveEncashmentSetting entity);
        Task<BranchLeaveEncashmentSetting> UpdateAsync(BranchLeaveEncashmentSetting entity);
        Task DeleteAsync(Guid BranchLeaveId);
        Task<List<BranchLeaveEncashmentSetting>> GetAllAsync();
        Task<BranchLeaveEncashmentSetting> GetByIdAsync(Guid BranchLeaveId);
        Task<EmployeeLeaveEncashment> AddleaveEncashmentAsync(EmployeeLeaveEncashment entity);
        Task<EmployeeLeaveEncashment> UpdateleaveencashmentAsync(EmployeeLeaveEncashment entity);
        Task<bool> DeleteleaveencashmentAsync(Guid EmployeeLeaveEncashmentId);
        Task<EmployeeLeaveEncashment?> GetleaveencashmentByIdAsync(Guid EmployeeLeaveEncashmentId);
        Task AddAnnualComponentAsync(AnnualComponents entity);
        Task<List<EmployeeLeaveEncashment>> GetleaveencashmentAllAsync();
        Task<LeaveYear> AddleaveyearAsync(LeaveYear entity);
        Task<List<LeaveYear>> GetleaveenyearAllAsync();

        Task<LeaveYear> UpdateleaveyearAsync(LeaveYear entity);
        Task<bool> DeleteleaveyearAsync(Guid LeaveYearId);

        Task<LeaveYear?> GetleaveyearByIdAsync(Guid LeaveYearId);
        Task<List<LeaveTypeMaster>> GetActiveEncashableLeaveTypesAsync();
        //Task<List<EmployeeLeaveEncashment>> PrepareLeaveEncashment(Guid employeeId, Guid branchId);

        Task<List<EmployeeLeavemaxandminEncashmentDto>> PrepareLeaveEncashment(Guid employeeId, Guid branchId);
        Task<UtilityFinancialYear?> GetFinancialYearByDateAsync(DateTime date);

        Task<List<EmployeeLeaveEncashment>> GetLeaveEncashmentByManagerIdAsync(Guid managerId);

        Task<List<EmployeeLeaveEncashment>> GetAlllleaveencashmentDashboard();

        /// <summary>
        /// Gets approved overtime daily details for the specified employees and date
        /// </summary>
        /// <param name="employeeIds">List of employee IDs</param>
        /// <param name="date">Date to get overtime for</param>
        /// <returns>List of approved OvertimeDailyDetail records</returns>
        Task<List<OvertimeDailyDetail>> GetApprovedOvertimeDailyDetailsAsync(List<Guid> employeeIds, DateTime date);
    }


}
