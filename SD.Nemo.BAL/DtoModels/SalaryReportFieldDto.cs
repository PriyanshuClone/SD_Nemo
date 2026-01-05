using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    /// <summary>
    /// Salary Report Field DTO - Uses simplified DTOs to prevent circular references in Swagger
    /// </summary>
    public class SalaryReportFieldDto
    {
        public Guid SalaryID { get; set; }
        public Guid UtilityFinancialYearId { get; set; }

        public string Month { get; set; }
        public string? SalaryYear { get; set; }
        public decimal? MonthlySalaryAmount { get; set; }
        public decimal? MonthlySalaryDeduction { get; set; }
        public decimal? MonthlySalaryNetAmount { get; set; }
        public Guid? EmployeeId { get; set; }

        // Changed from entity to DTO to avoid circular references
        public EmployeeBasicDetailForSalaryReportDto EmployeeBasicDetail { get; set; }

        public Guid BranchId { get; set; }
        //  public CompanyBranch CompanyBranch { get; set; }

        public Guid EmployeeAttendanceId { get; set; }
        
        // Changed from entity to DTO to avoid circular references
        public EmployeeAttendanceSimpleDto EmployeeAttendance { get; set; }
        
        public Guid EmployeeBankDetailId { get; set; }
        
        // Changed from entity to DTO to avoid circular references
        public EmployeeBankDetailSimpleDto EmployeeBankDetail { get; set; }
        
        // Changed from entity to DTO to avoid circular references
        public LeaveTypeMasterSimpleDto LeaveTypeMaster { get; set; }
        
        // Changed from entity collection to DTO collection to avoid circular references
        public ICollection<EmployeeleaveDetailSimpleDto> EmployeeleaveDetails { get; set; }

        public ICollection<SalaryDetailReportDto> SalaryDetailFieldDtos { get; set; }
        public ICollection<SalaryLoanRecoveryReportDto> SalaryLoanRecoveryFieldDtos { get; set; }

    }
}
