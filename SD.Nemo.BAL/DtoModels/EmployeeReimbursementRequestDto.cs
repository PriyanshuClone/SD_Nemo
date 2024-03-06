using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeReimbursementRequestDto
    {

        [Key]
        public Guid Id { get; set; }
        public Guid ReimbursementsHeadId { get; set; }
        public Guid EmployeeId { get; set; }
        public decimal ReimbursementAmount { get; set; }
        public int Status { get; set; }
        //public string RecordInsertedOn { get; set; }
        //public Guid RecordInsertedBy { get; set; }
        //public string RecordUpdatedOn { get; set; }
        //public Guid RecordUpdatedBy { get; set; }
        public string BillNo { get; set; }
        public string ProofImage { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual ICollection<ReimbursementsHead> TblReimbursementsHeads { get; set; }
    }
}
