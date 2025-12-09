using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryDto
    {
        public Guid SalaryID { get; set; }
        public Guid UtilityFinancialYearId { get; set; }

        public Guid? EmployeeId { get; set; }
    
        [Required]
        public string Month { get; set; }
        public string? SalaryYear { get; set; }
        public decimal? MonthlySalaryAmount { get; set; }
        public decimal? MonthlySalaryDeduction { get; set; }
        public decimal? MonthlySalaryNetAmount { get; set; }
        public Guid BranchId { get; set; }
        public Guid EmployeeAttendanceId { get; set; }
        public Guid? EmployeeBankDetailId { get; set; }



        public IEnumerable<SalaryDetailDto> SalaryDetailDtos { get; set; }


        public IEnumerable<SalaryLoanRecoveryDto> SalaryLoanRecoveryDtos { get; set; }


    }
}
