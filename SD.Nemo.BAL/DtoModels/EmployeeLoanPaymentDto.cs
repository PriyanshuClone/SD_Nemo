using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeLoanPaymentDto
    {

        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }

        //[ForeignKey(nameof(EmployeeId))]
        //public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public decimal LoanAmount { get; set; }
        public int LoanTenure { get; set; }
        //[Precision(18, 2)]
        public decimal? InstallmentAmount { get; set; }

        public Guid LoanId { get; set; }
        //[Precision(18, 2)]
        //[ForeignKey(nameof(LoanId))]
        //public Loan Loan { get; set; }

    }
}
