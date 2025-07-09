using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class AnnualComponentSalaryResponseDto
    {
        public Guid AnnualComponentsId { get; set; }
        public Guid EmployeeId { get; set; }
        public string CompanyBranchName { get; set; }
        public int? Month { get; set; }
        public string PayHeadName { get; set; }
        public Guid PayHeadId { get; set; } 
        public decimal? Amount { get; set; }
        public Guid? UtilityFinancialYearId { get; set; }
    }
}
