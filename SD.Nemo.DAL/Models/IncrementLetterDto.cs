using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class IncrementLetterDto
    {
        public string EmployeeName { get; set; }

        public string EmployeeCode { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string PayheadGroup { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string FinancialYear { get; set; }
        public string CompanyName { get; set; }
        public string BranchName { get; set; }
        public decimal? CtcAmount { get; set; }
        public List<PayheadValueDto> Payheads { get; set; }
    }

    public class PayheadValueDto
    {
        public string PayheadName { get; set; }
        public string PayHeadGroupName { get; set; }

        public decimal Value { get; set; }
    }

}
