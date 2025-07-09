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
    public class BonusRuleDto
    {
        public Guid Id { get; set; }

        public decimal BonusRuleLimit { get; set; }
        public DateTime? EffectiveDate { get; set; }

        public Guid CompanyBranchID { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }

        public Guid? DepartmentId { get; set; }
       
        public Guid? DesignationId { get; set; }
        public Guid? BonusParameterId { get; set; }
        public Guid? PayHeadId { get; set; }


        public decimal? EligbiltyMaxSalaryLimit { get; set; }
        public decimal? BonusCalculationCelling { get; set; }

        public decimal? MinimumWorkingDays { get; set; }

        public int Status { get; set; }
    }
}
