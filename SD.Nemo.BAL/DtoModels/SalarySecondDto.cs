using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using SD.Nemo.BAL.Utilities;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalarySecondDto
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
        [JsonConverter(typeof(NullableGuidConverter))]
        public Guid? EmployeeBankDetailId { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }



        public IEnumerable<SalaryDetailDto> SalaryDetailDtos { get; set; }
        public IEnumerable<SalaryLoanRecoveryDto> SalaryLoanRecoveryDtos { get; set; }

    }
}
