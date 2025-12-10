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
    public class SalaryFreezingDto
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
      

        public Guid CompanyId { get; set; }
       

        public bool FeozenStatus { get; set; }
    }
}
