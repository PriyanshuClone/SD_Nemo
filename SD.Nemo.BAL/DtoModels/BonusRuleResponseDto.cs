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
    public class BonusRuleResponseDto
    {

        public Guid Id { get; set; }

        public decimal BonusRuleLimit { get; set; }
        public DateTime? EffectiveDate { get; set; }


        public Guid CompanyBranchID { get; set; }

        public virtual CompanyBranch CompanyBranch { get; set; }

        public Guid? MinimumWagesCategoryId { get; set; }

        public virtual MinimumWagesCategory MinimumWagesCategory { get; set; }


        public Guid? DepartmentId { get; set; }
        public Department Department { get; set; }


        public Guid? DesignationId { get; set; }
        public Designation Designation { get; set; }

        public Guid? BonusParameterId { get; set; }
        public BonusParameter BonusParameter { get; set; }


        public Guid? PayHeadId { get; set; }
        public PayHead PayHead { get; set; }


        public decimal? EligbiltyMaxSalaryLimit { get; set; }
        public decimal? BonusCalculationCelling { get; set; }

        public decimal? MinimumWorkingDays { get; set; }

        public int Status { get; set; }



    }


}
