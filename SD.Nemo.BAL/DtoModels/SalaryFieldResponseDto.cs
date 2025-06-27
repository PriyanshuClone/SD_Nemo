using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryFieldResponseDto
    {
        public Guid SalaryID { get; set; }
        public Guid UtilityFinancialYearId { get; set; }

        public string Month { get; set; }
        public string? SalaryYear { get; set; }
        public decimal? MonthlySalaryAmount { get; set; }
        public decimal? MonthlySalaryDeduction { get; set; }
        public decimal? MonthlySalaryNetAmount { get; set; }
        public Guid? EmployeeId { get; set; }
      
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }


        public Guid BranchId { get; set; }
        public CompanyBranch CompanyBranch { get; set; }

        public Guid EmployeeAttendanceId { get; set; }
        public EmployeeAttendance EmployeeAttendance { get; set; }
        public Guid EmployeeBankDetailId { get; set; }
        public EmployeeBankDetail EmployeeBankDetail { get; set; }


        public ICollection<SalaryDetailFieldDto> SalaryDetailFieldDtos { get; set; }
        public ICollection<SalaryLoanRecoveryFieldDto> SalaryLoanRecoveryFieldDtos { get; set; }

        public Currencydto Currency { get; set; }

    }

    public class Currencydto
    {
        public Guid Id { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySymbol { get; set; }
    }



}
