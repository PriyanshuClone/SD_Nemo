using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryLoanRecoveryFieldDto
    {
        public Guid SalaryLoanRecoveryId { get; set; }

        public Guid SalaryID { get; set; }
       

        public Guid EmployeeLoanRecoveryId { get; set; }
        public EmployeeLoanRecovery EmployeeLoanRecovery { get; set; }
    }
}
