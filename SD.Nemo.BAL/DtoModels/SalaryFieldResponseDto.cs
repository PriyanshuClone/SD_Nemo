using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryFieldResponseDto
    {
        public Guid SalaryID { get; set; }
        public string Month { get; set; }

        public decimal Amount { get; set; }

        public Guid? EmployeeId { get; set; }
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }


        public Guid BranchId { get; set; }
        public CompanyBranch CompanyBranch { get; set; }

        public Guid EmployeeAttendanceId { get; set; }
        public EmployeeAttendance EmployeeAttendance { get; set; }

        public Guid PayHeadId { get; set; }
        public PayHead PayHead { get; set; }

        public Guid EmployeeCtcDetailId { get; set; }
        public EmployeeCtcDetail EmployeeCtcDetail { get; set; }

        public Guid EmployeeLoanRecoveryId { get; set; }
        public EmployeeLoanRecovery EmployeeLoanRecovery { get; set; }


    }
}
