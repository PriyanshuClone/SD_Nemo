using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SD.Nemo.BAL.DtoModels.HolidayMasterDto;
using static SD.Nemo.BAL.Service.AttendenceSource_BL;
using static SD.Nemo.DAL.Repositories.AttendenceSource_DL;

namespace SD.Nemo.BAL.IService
{
    public interface IAttendenceSource_BL
    {

        Task AddAttendenceAsync(AttendenceSourceDto attendenceDto);
        Task<bool> IsNameDuplicateAsync(string name);//unique name 
        Task<IEnumerable<AttendenceSourcesDto>> GetAttendencesAsync();
        Task<AttendenceSourcesDto> GetAttendenceByIdAsync(Guid id);
        Task UpdateAttendenceAsync(Guid id, AttendenceSourceDto attendenceDto);
        Task DeleteAttendenceAsync(Guid id);

        Task<List<EmployeeAttendanceSourceDto>> GetAllEmployeeAttendanceSourcesAsync();
        Task<List<EmployeeAttendanceSourceDto>> GetEmployeeAttendanceSourcesByEmployeeIdAsync(Guid employeeId);
        ////employee movement Interface-----------
        Task CreateMovementAsync(EmployeeMovementDto movement);
        Task<List<EmployeeMovementDto>> GetMovementsByEmployeeIdAsync(Guid employeeId);
        Task<List<EmployeeMovementDto>> GetAllMovementsAsync(Guid? companyBranchId = null);


        //EmployeeMovement Register
        Task<List<EmployeeMovemenetRegisterDto>> EmployeeMovementRegister(DateTime startDate, DateTime endDate);
        Task<AttendencePolicy> AddPolicyAsync(AttendencePolicy policy);
        Task<List<AttendencePolicy>> GetPoliciesAsync();
        Task<List<AttendanceDtos>> EvaluateAttendance(DateTime date);

        Task<EmployeeAttendencepolicy> GetPolicy(Guid employeeId, int month, int year);
        Task<List<AttendanceDtos>> EvaluateMonthlyAttendanceByEmployee(Guid employeeId, int month, int year);
        // Employee Daily Summary
        Task<List<EmployeeDailySummaryDto>> GetEmployeeMovementSummary(Guid? companyBranchId = null);

        //getmanangerbyid
        Task<List<EmployeeDailySummaryDto>> GetEmployeeMovementsByManagerIdAsync(Guid managerId);

        // holiday Master
        Task AddholidayMaster(HolidayMasterDto masterDto);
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

        //AttendenceModuleSetup
        Task AddAttendanceSetupAsync(AttendanceSetupDto dto);
        Task<List<AttendancebranchSetupDto>> GetAllAttendanceSetupsAsync();
        Task UpdateAttendenceSetup(Guid id, AttendanceSetupDto attendanceSetup);
        Task<AttendancebranchSetupDto> GetAttendanceSetupByIdAsync(Guid id);
        Task DeleteAttendanceSetupAsync(Guid id);
        //Task<List<AttendanceSetupDto>> GetAllAttendanceSetupsAsync();

        //leave type master
        Task AddLeaveMasterAsync(Leavemasterdto dto);
        Task<IEnumerable<Leavemastersdto>> GetAllLeaveMasterAsync();
        Task<Leavemastersdto> GetAllLeaveMasterbyid(Guid id);
        Task UpdateLeaveMasterAsync(Guid id, Leavemasterdto leavemasterdto);

        //leaveSettingMaster
        Task AddLeaveSettingMasterAsync(LeaveSettingmasterDto dto);
        Task<IEnumerable<LeaveSettingmasterDto>> GetAllLeaveSettingMasterAsync();
        Task<LeaveSettingmasterDto> GetAllLeaveSettingMasterbyid(Guid id);
        Task<LeaveSettingbranchmasterDto> GetLeaveSettingMasterByIdAsync(Guid id);
        Task UpdateLeaveSettingMasterAsync(Guid id, LeaveSettingmasterDto dto);
        Task DeleteLeaveSettingMastersync(Guid id);

        //managerApprovelScreen

        Task<List<ManagerApprovelDto>> GetManagerApprovel();

        // Employee Dashboard
        Task<List<ManagerApprovelDto>> GetAllEmployeedashboard();

        //leave request status
        Task AddLeaveRequestAsync(LeaveStatusRequestDto dto);

        //leaveapply
        Task AddleaveApply(LeaveapplyDto dto);

        Task AccrueMonthlyLeavesAsync(Guid financialYearId);


        //Task AddLeaveApplyAsync(LeaveapplyDto dto, Guid financialYearId);

        Task<string> AddLeaveApplyAsync(LeaveapplyDto dto, Guid financialYearId);
        Task CarryForwardLeavesAsync(Guid previousYearId, Guid newYearId);
        Task<IEnumerable<LeaveapplyDto>> GetAllLeaveApply();
        Task<LeaveapplyDto> GetAllLeaveApply(Guid LeaveApplyId);
        Task<List<LeaveapplyResponseDto>> GetEmployeeLeaveDetails(Guid employeeId);

        Task<List<Employeeselfmomentdto>> GetAllMovementsAsyncc();

        Task AddLeaveDetail(EmployeeleavedetailDto dto);
        Task<List<EmployeeleavedetailResponseDto>> GetAllLeaveDetails();
        Task<List<EmployeeleavedetailResponseDto>> GetAllLeavedetailsbyEmployeeid(Guid Employeeid);

        Task<bool> UpdateLoanRequestStatusAsync(Guid id, string? status);

        Task<List<LeaveapplyResponseDto>> GetleaveRequestsByManagerIdAsync(Guid managerId);

        Task<List<LeaveapplyResponseDto>> GetAllLeaveAction();

        Task<List<LeaveSettingbranchmasterDto>> GetAllLeaveSettingsWithBranchesAsync();

        Task<List<DailyAttendanceDto>> GetEmployeeAttendanceAsync(Guid employeeId, string month, string year);

        Task<Dictionary<Guid, List<DailyAttendanceDto>>> GetTeamAttendanceSummaryAsync(Guid managerId, string month, string year);

        Task<string> SaveEmployeeAttendanceAsync(Guid employeeId, string month, string year, Guid BranchOTSettingID);

        Task<string> SaveAllEmployeesMonthlyAttendanceParallelAsync(string month, string year);

        Task<List<EmployeeAttendanceFieldDto>> GetEmployeeAttendanceListAsync(Guid employeeId, string month, string year);

        Task<List<EmployeeAttendanceFieldDto>> GetEmployeeAndTeamAttendanceListAsync(Guid managerId, string month, string year);
        Task<List<EmployeeAttendanceFieldDto>> GetAllEmployeeAttendanceListAsync(string month, string year);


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

        Task<List<HRReview>> GetHRReview(string status);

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
       }
}
