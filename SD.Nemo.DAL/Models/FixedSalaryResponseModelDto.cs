using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class FixedSalaryResponseModelDto
    {
        public Guid SalaryID { get; set; }
        public string Month { get; set; }
        public string SalaryYear { get; set; }

        public decimal FixedBasicValue { get; set; }

        public Guid? MinimumWagesCategoryId { get; set; }


        public Guid? EmployeeId { get; set; }
        public EmployeeBasicDetail EmployeeBasicDetails { get; set; }

        public Guid BranchId { get; set; }
        public CompanyBranch CompanyBranchs { get; set; }


    }
}
