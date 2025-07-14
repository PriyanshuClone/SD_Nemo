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
    public class EmployeeBonusDisbursmentDetailDto
    {

        public Guid EmployeeBonusDisbursmentDetailID { get; set; }

        public Guid UtilityFinancialYearId { get; set; }
     
        public Guid BonusDisbursementId { get; set; }
     
        public Guid EmployeeId { get; set; }
      
        public Guid EmployeeEligibiltyDetailId { get; set; }
      
        public string? DisbursementMonth { get; set; }

        public decimal? DisbursementAmount { get; set; }
    }
}
