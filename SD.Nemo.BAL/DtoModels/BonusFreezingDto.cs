using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class BonusFreezingDto
    {

        public Guid BonusFreezingId { get; set; }
        public int? TotalEmpoyees { get; set; }
        public decimal? TotalCTC { get; set; }

        public decimal? TotalCalculatedBonus { get; set; }
        public DateTime? BonusPayRunDate { get; set; }
        public DateTime? FreezeDate { get; set; }

        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; }  

        public Guid CompanyBranchId { get; set; }
        public string CompanyBranchName { get; set; }
        public ICollection<CompanyRequestDto> CompanyRequestDtos { get; set; }


        public ICollection<CompanyBrachRequestDto> companyBrachRequestDtos { get; set; }




        public Guid UtilityFinancialYearId { get; set; }
      

        public int Status { get; set; }

    }
}
