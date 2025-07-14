using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class BonusDisbursementDto
    {
        public Guid BonusDisbursementId { get; set; }

        public Guid UtilityFinancialYearId { get; set; }
       

        public Guid BonusFreezingId { get; set; }
      
        public Guid CompanyBranchID { get; set; }

       

        public Guid? DepartmentId { get; set; }
       


        public Guid? DesignationId { get; set; }
       

        public string? DisbursementMonth { get; set; }

        public decimal? DisbursementAmount { get; set; }


        public string? StartMonth { get; set; }

        public string? EndMonth { get; set; }

    }
}
