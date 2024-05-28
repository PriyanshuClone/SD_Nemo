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

        public Guid? EmployeeId { get; set; }

        public string Month { get; set; }

        public Guid BranchId { get; set; }

        public Guid EmployeeAttendanceId { get; set; }

        public Guid PayHeadId { get; set; }

        public Guid EmployeeCtcDetailId { get; set; }

        public Guid EmployeeLoanRecoveryId { get; set; }

        public decimal Amount { get; set; }
    }
}
