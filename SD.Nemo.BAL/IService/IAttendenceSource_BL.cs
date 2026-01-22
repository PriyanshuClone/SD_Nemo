using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using static SD.Nemo.BAL.DtoModels.HolidayMasterDto;

namespace SD.Nemo.BAL.IService
{
    public interface IAttendenceSource_BL
    {

        Task AddAttendenceAsync(AttendenceSourceDto attendenceDto);
        Task<bool> IsNameDuplicateAsync(string name);//unique name 
        Task<IEnumerable<AttendenceSourceDto>> GetAttendencesAsync();
        Task<AttendenceSourceDto> GetAttendenceByIdAsync(Guid id);
        Task UpdateAttendenceAsync(Guid id, AttendenceSourceDto attendenceDto);
        Task<List<Audit_AttendenceSource>> GetAudit_AttendenceSourcesAsync();

        Task<Audit_AttendenceSource?> GetAudit_AttendenceSourceByIdAsync(Guid SourceID);
        Task DeleteAttendenceAsync(Guid id);

        Task<List<EmployeeAttendanceSourceDto>> GetAllEmployeeAttendanceSourcesAsync();
        Task<List<EmployeeAttendanceSourceDto>> GetEmployeeAttendanceSourcesByEmployeeIdAsync(Guid employeeId);
        Task<BulkUploadBiometricCodeResponseDto> UploadBiometricCodesAsync(BulkUploadBiometricCodeRequestDto request, string modifiedBy);
        ////employee movement Interface-----------
        Task CreateMovementAsync(EmployeeMovementDto movement);

        Task<bool> BulkUploadAsync(List<EmployeeMovementBulkUploadDto> movementDtos);

        Task<List<EmployeeMovementDto>> GetMovementsByEmployeeIdAsync(Guid employeeId);
        Task<List<EmployeeMovementDto>> GetAllMovementsAsync(Guid? companyBranchId = null);

        /// <summary>
        /// Gets the latest check-in and check-out movement times for an employee on a specific date
        /// </summary>
        /// <param name="employeeId">Employee ID</param>
        /// <param name="date">Date to get movements for</param>
        /// <returns>Latest movement times (check-in and check-out) for the specified date, null if no data found</returns>
        Task<TodayMovementDto> GetLatestMovementByDateAsync(Guid employeeId, DateTime date);


        //EmployeeMovement Register
        Task<List<EmployeeMovemenetRegisterDto>> EmployeeMovementRegisterAsync(Guid managerId, DateTime startDate, DateTime endDate);

        Task<EmployeeMovemenetRegisterDto> EmployeeMovementRegisterByEmployeeIdAsync(Guid employeeId, DateTime startDate, DateTime endDate);

        //AttendnacePolicy
        Task<AttendencePolicyDto> AddPolicyAsync(AttendencePolicyDto policy);
        Task<List<AttendencePolicyDto>> GetPoliciesAsync();
        Task<AttendencePolicyDto?> GetPolicyByIdAsync(Guid id);
        Task<AttendencePolicyDto?> UpdatePolicyAsync(AttendencePolicyDto policyDto);

        Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(Guid shiftId,DateTime date);
        Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(Guid shiftId, DateTime fromDate, DateTime toDate);
        Task<List<EmployeeAttendanceDailyDetailResponseDto>> EvaluateAttendanceWithLocalTime(Guid shiftId, DateTime date);
        Task<List<EmployeeAttendanceDailyDetailResponseDto>> EvaluateAttendanceWithLocalTime(Guid shiftId, DateTime fromDate, DateTime toDate);
        //Task<List<EmployeeAttendanceDailyDetail>> EvaluateAttendance(List<Guid> shiftIds, DateTime date);
        Task<EmployeeAttendencepolicy> GetPolicy(Guid employeeId, int month, int year);
        Task<List<AttendanceDtos>> EvaluateMonthlyAttendanceByEmployee(Guid employeeId, int month, int year);
        // Employee Daily Summary
        Task<List<EmployeeDailySummaryDto>> GetEmployeeMovementSummary(Guid? companyBranchId = null);

        //getmanangerbyid
        Task<List<EmployeeDailySummaryDto>> GetEmployeeMovementsByManagerIdAsync(Guid managerId);

        // holiday Master
        Task AddholidayMaster(HolidayMasterDto masterDto);
        Task<List<HolidayMasterDto>> BulkCreateHolidayMaster(List<HolidayMasterDto> masterDtos);
        Task<HolidayMasterResponseDto> GetAllmasterbyid(Guid id);
        Task<IEnumerable<HolidayMasterResponseDto>> GetAlHolidayMAsterAsync(Guid? companyBranchId = null);
        //Task<IEnumerable<HolidayMasterDto>> GetAlHolidayMAsterAsync();
        Task UpdateHolidayMasterAsync(Guid id, HolidayMasterDto holidatmasterdto);
        Task DeleteholidayMaster(Guid id);

        //RegularizationTypeMaster
        Task AddRegularizationTypeMaster(RegularizationTypeMasterDto Requestdto);

        Task UpdateRegularizationMasterAsync(Guid id, RegularizationTypeMasterDto Requestdto);

        Task<RegularizationTypeMasterDto> GetARegularizationTypeMasterid(Guid id);
        Task<List<RegularizationTypeMasterDto>> GetRegularizationTypeMaster();


        /////AddRegularizationRequest
        Task AddRegularizationRequest(AttendanceRegularizationRequestsDto Requestdto);
        Task<IEnumerable<AttendanceRegularizationRequestsDto>> GetAllRegularizationRequest();
        Task<IEnumerable<AttendanceRegularizationRequestsDto>> GetRegularizationRequestByEmployeeId(Guid employeeId);
        Task<IEnumerable<AttendanceRegularizationRequestsDto>> GetRegularizationRequestByManagerId(Guid managerId);
        Task<bool> ApproveRegularizationRequestAsync(Guid requestId, string approvedBy);

        //leave type master
        Task AddLeaveMasterAsync(Leavemasterdto dto);
        Task<IEnumerable<Leavemasterdto>> GetAllLeaveMasterAsync();
        Task<Leavemasterdto> GetAllLeaveMasterbyid(Guid id);
        Task UpdateLeaveMasterAsync(Guid id, Leavemasterdto leavemasterdto);

        // Employee Dashboard
        Task<List<ManagerApprovelDto>> GetAllEmployeedashboard();

        //leaveapply
        Task AddleaveApply(LeaveapplyDto dto);

        Task CarryForwardLeavesAsync(Guid previousYearId, Guid newYearId);
        Task<IEnumerable<LeaveapplyDto>> GetAllLeaveApply();
        Task<LeaveapplyDto> GetAllLeaveApply(Guid LeaveApplyId);
        Task<List<LeaveapplyResponseDto>> GetEmployeeLeaveDetails(Guid employeeId, Guid? leaveYearId = null);

        Task<List<Employeeselfmomentdto>> GetAllMovementsAsyncc();

        Task AddLeaveDetailAsync(EmployeeleavedetailDto dto);
        Task<List<EmployeeleavedetailDto>> AddLeaveDetailsBulkAsync(List<EmployeeleavedetailDto> dtos);
        Task<PagedResponseDto<EmployeeleavedetailResponseDto>> GetAllLeaveDetails(int pageNumber = 1, int pageSize = 100);
        Task<List<EmployeeleavedetailResponseDto>> GetAllLeavedetailsbyEmployeeid(Guid Employeeid);
        Task<List<EmployeeleavedetailResponseDto>> GetAllLeavedetailsbyEmployeeLeaveDetailId(Guid EmployeeleaveDetailID);
        Task<bool> UpdateLeaveDetailAsync(EmployeeleavedetailDto dto);
        Task<bool> UpdateLeaveRequestStatusAsync(Guid id, string? status);

        Task<List<LeaveapplyResponseDto>> GetleaveRequestsByManagerIdAsync(Guid managerId);

        Task<List<LeaveapplyResponseDto>> GetAllLeaveAction();

        Task<List<DailyAttendanceDto>> GetEmployeeAttendanceAsync(Guid employeeId, string month, string year);

        Task<Dictionary<Guid, List<DailyAttendanceDto>>> GetTeamAttendanceSummaryAsync(Guid managerId, string month, string year);

        Task<string> SaveEmployeeAttendanceAsync(Guid employeeId, string month, string year, Guid? BranchOTSettingID);

        Task<string> SaveAllEmployeesMonthlyAttendanceParallelAsync(string month, string year);

        Task<List<EmployeeAttendanceFieldDto>> GetEmployeeAttendanceListAsync(Guid employeeId, string month, string year);

        Task<List<EmployeeAttendanceFieldDto>> GetEmployeeAndTeamAttendanceListAsync(Guid managerId, string month, string year);
        Task<List<EmployeeAttendanceFieldDto>> GetAllEmployeeAttendanceListAsync(string month, string year);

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


        //onboardprocess
        Task<HrRegisterEmployeeDto> RegisterByHr(HrRegisterEmployeeDto model);

        Task<List<HrRegisterEmployeeDto>> RegisterByHrBulk(List<HrRegisterEmployeeDto> models);

        Task<List<HrRegisterEmployeeDto>> GetEmployeesAsync();

        Task<Guid> SaveBasicDetailAsync(EmployeeBasicdetaildto basicDetailDto, string submittedBy);

        Task<List<EmployeeBasicdetaildto>> GetEmployeeBasicDetailsByIdAsync(Guid employeeId);

        Task<Guid> SaveEmployeeDetailsTempAsync(EmployeeCombinedDetailDto basicDetailDto, string submittedBy);

        Task<bool> UpdateBasicDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBasicdetaildto basicDetailDto, string modifiedBy);
        Task<bool> UpdatepersonalDetailTempByEmployeeIdAsync(Guid employeeId, EmployeePersonalDetailsDto personalDetailDto, string modifiedBy);
        Task<bool> UpdatecontactDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeContactDetailsDto contactDetailDto, string modifiedBy);
        Task<bool> UpdateAddressDetailTempByEmployeeIdAsync(Guid employeeId, AddressDetailRequestsDto addressDetailDto, string modifiedBy);

        Task<string> UpdateFamilyDetailTempByEmployeeIdAsync(Guid employeeId, List<EmployeeFamilyDetailsDto> familyDetailDto, string modifiedBy);
        Task<string> UpdateFamilycontactDetailTempByEmployeeIdAsync(Guid employeeId, List<EmployeeContactDetaalFamilyDto> contactfamilydto, string modifiedBy);
        Task<string> UpdateEmployeeIdentificationProofsDtoTempByEmployeeIdAsync(Guid employeeId, List<EmployeeIdentificationProofsDto> IdentificationProofs, string modifiedBy);
        Task UpdateOnboardingFromBatchAsync( string email);
        Task<OnboardingStatusSummary> UpdateAllOnboardingStatusesFromTempBatchesAsync();

        Task<OnboardingStatusSummary> UpdateOnboardingStatusFromTempBatchesAsync(Guid employeeId);
        Task<Guid> SaveBankDetailAsync(EmployeeBankDetaelDto bankDetailDto, string submittedBy);

        Task<List<EmployeeCombinedDetailDto>> GetEmployeeTempDetailsByIdAsync(Guid employeeId);

        Task<List<EmployeeBankDetaelDto>> GetEmployeebankDetailsByIdAsync(Guid employeeId);

        Task<bool> UpdateBankDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeBankDetaelDto bankDetailDto, string modifiedBy);

        Task<Guid> SaveeducationDetailTempAsync(EmployeeEducationDetailsDto educationDetailDto, string submittedBy);

        Task<bool> UpdateEducationDetailTempByEmployeeIdAsync(Guid employeeId, EmployeeEducationDetailsDto educationDetailDto, string modifiedBy);
            Task<List<EmployeeEducationDetailsDto>> GetEmployeeeducationDetailsByIdAsync(Guid employeeId);
        Task<Guid> SaveStatutoriesTempAsync(EmployeeStatutoriesIdentityNoDto StatutoriesDto, string submittedBy);

        Task<bool> UpdateStatutoriesTempByEmployeeIdAsync(Guid employeeId, EmployeeStatutoriesIdentityNoDto statutoriesDetailDto, string modifiedBy);
        Task<List<EmployeeStatutoriesIdentityNoDto>> GetEmployeeStatutoriesByIdAsync(Guid employeeId);
        Task<Guid> SaveemployeefamilydetailsTempAsync(EmployeeFamilyDetailsDto familyDto, string submittedBy);

        Task<bool> UpdatefamilyTempByEmployeeIdAsync(Guid employeeId, EmployeeFamilyDetailsDto familyDetailDto, string modifiedBy);
        Task<Guid> SaveemployeenomineedetailsTempAsync(EmployeeNomineesDto nomineeDto, string submittedBy);

        Task<List<EmployeeNomineesDto>> GetEmployeeNomineesByIdAsync(Guid employeeId);
        Task<List<EmployeeFamilyDetailsDto>> GetEmployeeFamilyDetailsByIdAsync(Guid employeeId);
        Task<Guid> SavePfPreviousEmployeeDetailsTempAsync(PfPreviousEmployeeDetailsDto previousDto, string submittedBy);

        Task<bool> UpdatepfpreviousTempByEmployeeIdAsync(Guid employeeId, PfPreviousEmployeeDetailsDto previousDto, string modifiedBy);
        Task<List<PfPreviousEmployeeDetailsDto>> GetPfPreviousEmployeeDetailsByIdAsync(Guid employeeId);
        Task<Guid> SaveEmployeeMedicalDetailsTempAsync(EmployeeMedicalDetailDto previousDto, string submittedBy);
        Task<List<EmployeeMedicalDetailDto>> GetEmployeeMedicalDetailsByIdAsync(Guid employeeId);

        Task<bool> UpdateEmployeeMedicalDetailsByEmployeeIdAsync(Guid employeeId, EmployeeMedicalDetailDto medicaldto, string modifiedby);
        Task<Guid> SaveEmployeeDecelarationTempAsync(DeclarationAndAgreementDto Dto, string submittedBy);
        Task<bool> UpdateEmployeeDecelarationByEmployeeIdAsync(Guid employeeId, DeclarationAndAgreementDto declarationDto, string modifiedBy);
        Task<List<DeclarationAndAgreementDto>> GetDeclarationAndAgreementByIdAsync(Guid employeeId);
        Task ApproveEmployeeDataAsync(Guid employeeId, string approvedBy);


        Task ApproveEmployeeFamilyContacts(Guid employeeFamilyId, string approvedBy);
        Task ApproveEmployeeDataAsync(ApproveEmployeeRequestDto request, string approvedBy);

        Task ApproveEmployeepersonalDataAsync(ApproveEmployeeRequestDto request, string approvedBy);

        Task<DashboardSummaryDto> GetDashboardSummaryDistinctAsync();


        Task<DashboardSummaryDto> GetDashboardSummaryFromOnBoardStatusesAsync();

        Task<DashboardSummaryDto> GetHRDashboardSummaryFromOnBoardStatusesAsync();
        Task<List<object>> GetEmployeesByStatusAsync(string status);

        Task<object> GetEmployeeRecordsAsync(string status, Guid employeeId);

        Task<List<HrRegisterEmployeeDto>> RegisterByHrBulkAsync(List<HrRegisterEmployeeDto> models);

        Task<List<EmployeeFormStatus>> GetEmployeeFormStatusesAsync(Guid employeeId);

        Task<HRReview> SaveHRReviewAsync(Guid employeeId, string status, string remark = null);
        Task<HRReview> GetHRReviewAsync(Guid employeeId);

        Task<List<SD.Nemo.DAL.Models.HRReviewListDto>> GetHRReview(string status);

        Task<List<EmployeeOnBoardDto>> GetEmployeeOnBoardListAsync(Guid? byEmployeeId = null);

        Task<BranchLeaveEncashmentSettingsDto> AddAsync(BranchLeaveEncashmentSettingsDto dto);
        Task<BranchLeaveEncashmentSettingDto> UpdateAsync(BranchLeaveEncashmentSettingDto dto);
        Task DeleteAsync(Guid BranchLeaveId);
        Task<List<BranchLeaveEncashmentSettingDto>> GetAllAsync();

        Task<BranchLeaveEncashmentSettingDto> GetByIdAsync(Guid BranchLeaveId);
        Task<AddLeaveYearDto> AddLeaveYearAsync(AddLeaveYearDto dto);
        Task<LeaveYearDto> UpdateleaveyearAsync(LeaveYearDto dto);
        Task<bool> DeleteleaveyearAsync(Guid LeaveYearId);

        Task<LeaveYearDto?> GetleaveyearByIdAsync(Guid leaveYearId);
        Task<List<LeaveYearDto>> GetLeaveYearAllAsync();
        Task<EmployeeLeaveEncashmentDto> AddleaveEncashmentAsync(EmployeeLeaveEncashmentDto dto);

        Task<EmployeeLeaveEncashmentDto> UpdateleaveencashmentAsync(EmployeeLeaveEncashmentDto dto);

        Task<bool> DeleteleaveencashmentAsync(Guid EmployeeLeaveEncashmentId);
        Task<EmployeeLeaveEncashmentDto?> GetleaveencashmentByIdAsync(Guid EmployeeLeaveEncashmentId);
        Task<List<EmployeeLeaveEncashmentDto>> GetleaveencashmentAllAsync();

        Task<List<Leavemasterdto>> GetActiveEncashableLeaveTypesAsync();
        Task<List<LeavemasterWithBalanceDto>> GetActiveEncashableLeaveTypesWithBalanceAsync(Guid employeeId);

        //Task<List<EmployeeLeaveEncashment>> PrepareLeaveEncashment(Guid employeeId, Guid branchId);

        Task<List<EmployeeLeavemaxandminEncashmentDto>> PrepareLeaveEncashment(Guid employeeId, Guid branchId);


        //Task<EmployeeLeaveEncashmentDtos> ApproveLeaveEncashmentAsync( Guid encashmentId, Guid managerId, Guid utilityFinancialYearId,Guid payHeadId);

        Task<EmployeeLeaveEncashmentDtos> ApproveLeaveEncashmentAsync(Guid encashmentId, Guid managerId, Guid utilityFinancialYearId, Guid payHeadId, string actionType);


        Task<List<EmployeeLeaveEncashmentDtos>> GetLeaveEncashmentByManagerIdAsync(Guid managerId);

        Task<List<ManagerleaveEncashment>> GetAllLeaveEncashmentDashboardAsync();
        Task ArchiveOldMovementAsync();

    }
}
