using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryAdviceDto
    {
        public Guid SalaryID { get; set; }
        public Guid? EmployeeId { get; set; }


        public string EmployeeFirstName { get; set; }
        public string EmployeeMiddleName { get; set; }
        public string EmployeeLastName { get; set; }


        public string BranchName { get; set; }


        public string CurrencyName { get; set; }

     
        public string PaymentDuration { get; set; }

        public decimal? MonthlySalaryNetAmount { get; set; }

        public DateTime? DateofPayment { get; set; }
        public decimal? LoanAmount { get; set; }
        public decimal? TotalSalary { get; set; }

     
        public string AccountHolderName { get; set; }
        public string IBANNumber { get; set; }
        public string AccountNumber { get; set; }
        public string Ifsccode { get; set; }


        public string DisplayAccountNumber { get; set; }
        public string DisplayIfscOrBlank { get; set; }

        public List<decimal> SalaryPaySlipList { get; set; }
    }

}
