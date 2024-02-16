using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeePerquisiteRequestDto
    {
        public Guid GuidPerquisitesCalculationId { get; set; }
        public Guid GuidPerquisitesHeadId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public decimal? DValueOfPerquisitesAsPerRule { get; set; }
        public decimal? DAmountRecoveredFromEmployee { get; set; }
        public decimal? DAmountChargableToTax { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }


        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual PerquisitesHead GuidPerquisitesHead { get; set; } = null!;
    }
}
