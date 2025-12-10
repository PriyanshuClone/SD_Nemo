using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryFreezingFieldDto
    {
        public Guid SalaryFreezingID { get; set; }

        public DateTime? SalaryMonthAndYear { get; set; }
        public string SalaryYear { get; set; }
        public DateTime? PayRunDate { get; set; }

        public int TotalEmployees { get; set; }
        public decimal? TotalCTC { get; set; }
        public decimal? TotalCalculatedCTC { get; set; }

        public DateTime? FreezeDate { get; set; }

        public Guid CompanyBranchId { get; set; }
        public CompanyBranch companyBranch { get; set; }


        public Guid CompanyId { get; set; }

        public Company Company { get; set; }

        public bool FeozenStatus { get; set; }
    }
}
