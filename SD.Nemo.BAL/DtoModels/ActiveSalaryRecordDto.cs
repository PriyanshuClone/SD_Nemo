using System;
using System.Collections.Generic;

namespace SD.Nemo.BAL.DtoModels
{
    public class ActiveSalaryRecordDto
    {
        public Guid SalaryID { get; set; }
        public Guid? EmployeeId { get; set; }
        public Guid? UtilityFinancialYearId { get; set; }
        public string Month { get; set; }
        public string? SalaryYear { get; set; }
        public decimal? MonthlySalaryAmount { get; set; }
        public decimal? MonthlySalaryDeduction { get; set; }
        public decimal? MonthlySalaryNetAmount { get; set; }
        public decimal? TotalSalary { get; set; }
        public Guid BranchId { get; set; }
        public Guid EmployeeAttendanceId { get; set; }
        public Guid? EmployeeBankDetailId { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }
        public List<ActiveSalaryDetailDto> SalaryDetails { get; set; }
        public List<ActiveSalaryLoanRecoveryDto> SalaryLoanRecoveries { get; set; }
    }

    public class ActiveSalaryDetailDto
    {
        public Guid SalaryDetailId { get; set; }
        public Guid SalaryID { get; set; }
        public Guid PayHeadId { get; set; }
        public decimal Amount { get; set; }
        public Guid? EmployeeCtcDetailId { get; set; }
        public string PayHeadName { get; set; }
        public string PayHeadDisplayName { get; set; }
        public string PayHeadType { get; set; }
    }

    public class ActiveSalaryLoanRecoveryDto
    {
        public Guid SalaryLoanRecoveryId { get; set; }
        public Guid EmployeeLoanRecoveryId { get; set; }
        public Guid SalaryID { get; set; }
    }
}

