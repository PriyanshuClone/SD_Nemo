using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeePerquisiteRequestDto
    {
        public Guid Id { get; set; }
        public Guid PerquisitesHeadId { get; set; }
        public Guid EmployeeId { get; set; }
        public decimal ValueOfPerquisitesAsPerRule { get; set; }
        public decimal AmountRecoveredFromEmployee { get; set; }
        public decimal AmountChargableToTax { get; set; }
        public int Status { get; set; }
        //public string RecordInsertedOn { get; set; }
        //public Guid RecordInsertedBy { get; set; }
        //public string RecordUpdatedOn { get; set; }
        //public Guid RecordUpdatedBy { get; set; }


        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual PerquisitesHead GuidPerquisitesHead { get; set; } = null!;
    }
}
