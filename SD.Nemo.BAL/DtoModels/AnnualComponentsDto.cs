using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class AnnualComponentsDto
    {

        public Guid AnnualComponentsId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid? UtilityFinancialYearId { get; set; }


        public int? Month { get; set; }
        public decimal? Amount { get; set; }


        public Guid PayHeadId { get; set; }

        public Guid CompanyBranchId { get; set; }

        public string? Statust { get; set; }
    }
}
