using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeCtcDto
    {
        public Guid EmployeeCtcId { get; set; }
        public Guid? companyBranchId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public Guid PayHeadTemplateId { get; set; }
        public string PayHeadTemplateName { get; set; } = null!;
        public DateTime EffectiveDate { get; set; }
        public decimal? CtcAmount { get; set; }
        public int Status { get; set; }
    }
}
