using System;
using System.Collections.Generic;

namespace SD.Nemo.BAL.DtoModels
{
    /// <summary>
    /// Simplified DTO for EmployeeAttendance to avoid circular references in Swagger
    /// </summary>
    public class EmployeeAttendanceSimpleDto
    {
        public Guid EmployeeAttendanceId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid? LeaveYearId { get; set; }
        public string? AttendanceMonth { get; set; }
        public string? AttendanceYear { get; set; }
        public decimal? WorkingDays { get; set; }
        public decimal? PresentDays { get; set; }
        public decimal? AbsentDays { get; set; }
        public decimal? Holidays { get; set; }
        public decimal? WeekOffDays { get; set; }
        public decimal? CompOffDays { get; set; }
        public decimal? LeavesAvailed { get; set; }
        public decimal? ArrearDays { get; set; }
        public decimal? TotalDaysPayable { get; set; }
        public decimal? NormalDayOvertime { get; set; }
        public decimal? WeekOfDayOvetime { get; set; }
        public int Status { get; set; }
        public string? AttendanceSourceEntry { get; set; }
    }

    /// <summary>
    /// Simplified DTO for LeaveTypeMaster to avoid circular references in Swagger
    /// </summary>
    public class LeaveTypeMasterSimpleDto
    {
        public Guid LeaveTypeMasterId { get; set; }
        public Guid? CompanyBranchId { get; set; }
        public string LeaveTypeName { get; set; }
        public string? Description { get; set; }
        public int Carryforward { get; set; }
        public int PaidLeave { get; set; }
        public decimal RegularLeaveAccrual { get; set; }
        public decimal ProbationLeaveAccrual { get; set; }
        public string AccrualFrequency { get; set; }
        public int AccrualDay { get; set; }
        public byte ProRatedAccrual { get; set; }
        public bool? Encashable { get; set; }
        public int Status { get; set; }
    }

    /// <summary>
    /// Simplified DTO for EmployeeleaveDetail to avoid circular references in Swagger
    /// </summary>
    public class EmployeeleaveDetailSimpleDto
    {
        public Guid EmployeeleaveDetailID { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid? LeaveYearId { get; set; }
        public Guid? LeaveTypeMasterId { get; set; }
        public string? LeaveTypeName { get; set; }
        public decimal? TotalEntitlement { get; set; }
        public decimal? TotalEcumulated { get; set; }
        public decimal? Availed { get; set; }
        public decimal? TotalAvailable { get; set; }
        public decimal? TotalApplied { get; set; }
    }

    /// <summary>
    /// Simplified DTO for EmployeeBasicDetail used in Salary Reports
    /// This version includes only essential fields to avoid circular references
    /// </summary>
    public class EmployeeBasicDetailForSalaryReportDto
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? PayCode { get; set; }
        public string? GroupLeader { get; set; }
        public Guid DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public Guid DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public DateTime? DateOfExit { get; set; }
        public string? PostedInCity { get; set; }
        public Guid CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public Guid CompanyBranchId { get; set; }
        public string? CompanyBranchName { get; set; }
        public Guid? ManagerId { get; set; }
        public string? ManagerName { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }
        public byte IsOnProbation { get; set; }
        public string? EmployeePfno { get; set; }  
        public string? EmployeeEsino { get; set; }  
        public string? EmployeeUanno { get; set; }  
        public string? EmployeePanno { get; set; } 
        public int Status { get; set; }
        
        // Family Details for Father and Husband
        public string? FatherName { get; set; }
        public DateTime? FatherDateOfBirth { get; set; }
        public string? HusbandName { get; set; }
        public DateTime? HusbandDateOfBirth { get; set; }
    }

    /// <summary>
    /// Simplified DTO for PayHead to avoid circular references in Swagger
    /// </summary>
    public class PayHeadSimpleDto
    {
        public Guid PayHeadId { get; set; }
        public int? SerialNumber { get; set; }
        public string PayHeadName { get; set; }
        public string? PayHeadDisplayName { get; set; }
        public string PayHeadFrequency { get; set; }
        public string PayHeadType { get; set; }
        public string? PayHeadGroupName { get; set; }
        public string? IncludeInSalarySlip { get; set; }
    }

    /// <summary>
    /// Simplified DTO for EmployeeCtcDetail to avoid circular references in Swagger
    /// </summary>
    public class EmployeeCtcDetailSimpleDto
    {
        public Guid EmployeeCtcDetailId { get; set; }
        public Guid EmployeeCtcId { get; set; }
        public Guid PayHeadId { get; set; }
        public decimal Value { get; set; }
        public int Status { get; set; }
    }

    /// <summary>
    /// Simplified DTO for EmployeeLoanRecovery to avoid circular references in Swagger
    /// </summary>
    public class EmployeeLoanRecoverySimpleDto
    {
        public Guid EmployeeLoanRecoveryId { get; set; }
        public string? DateOfReceipt { get; set; }
        public string? ModeOfPayment { get; set; }
        public decimal? AmountRecovered { get; set; }
        public string? InstrumentTransactionNo { get; set; }
        public string? TransactionSource { get; set; }
        public string? Remarks { get; set; }
        public Guid EmployeeLoanDueId { get; set; }
    }

    /// <summary>
    /// Simplified DTO for SalaryDetail used in Reports
    /// </summary>
    public class SalaryDetailReportDto
    {
        public Guid SalaryDetailId { get; set; }
        public decimal Amount { get; set; }
        public Guid SalaryID { get; set; }
        public Guid PayHeadId { get; set; }
        public PayHeadSimpleDto PayHead { get; set; }
        public Guid EmployeeCtcDetailId { get; set; }
        public EmployeeCtcDetailSimpleDto EmployeeCtcDetail { get; set; }
    }

    /// <summary>
    /// Simplified DTO for SalaryLoanRecovery used in Reports
    /// </summary>
    public class SalaryLoanRecoveryReportDto
    {
        public Guid SalaryLoanRecoveryId { get; set; }
        public Guid SalaryID { get; set; }
        public Guid EmployeeLoanRecoveryId { get; set; }
        public EmployeeLoanRecoverySimpleDto EmployeeLoanRecovery { get; set; }
    }

    public class SimpleResponseDto
    {
        public string Message { get; set; } = null!;
        public bool IsSuccess { get; set; }
    }
}
