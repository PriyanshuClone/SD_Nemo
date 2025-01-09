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
    public class BonusRuleRateDto
    {
        public Guid BonusRuleRateId { get; set; }
        public decimal? BonusRuleRatePercentage { get; set; }

        public Guid? CompanyBranchId { get; set; }

       
        public Guid? MinimumWagesCategoryId { get; set; }
      
        public Guid? DepartmentId { get; set; }
        
        public Guid? DesignationId { get; set; }
       

        public int Status { get; set; }
    }
}
