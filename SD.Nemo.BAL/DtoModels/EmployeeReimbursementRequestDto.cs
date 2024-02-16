using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
<<<<<<<< HEAD:SD.Nemo.BAL/DtoModels/EmployeeReimbursementRequestDto.cs
    public class EmployeeReimbursementRequestDto
    {
========
    public partial class EmployeeReimbursement
    {
        public EmployeeReimbursement()
        {
            TblReimbursementsHeads = new HashSet<ReimbursementsHead>();
        }

        [Key]
>>>>>>>> 58688932b2c2dd59d7a5b025392bda72fc0136f5:SD.Nemo.DAL/Models/EmployeeReimbursement.cs
        public Guid GuidEmployeeReimbursementsId { get; set; }
        public Guid GuidReimbursementsHeadId { get; set; }
        public Guid GuidEmployeeId { get; set; }
        public decimal DReimbursementAmount { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
        public string? TBillNo { get; set; }
        public string? TProofImage { get; set; }
<<<<<<<< HEAD:SD.Nemo.BAL/DtoModels/EmployeeReimbursementRequestDto.cs
========

        public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        public virtual ICollection<ReimbursementsHead> TblReimbursementsHeads { get; set; }
>>>>>>>> 58688932b2c2dd59d7a5b025392bda72fc0136f5:SD.Nemo.DAL/Models/EmployeeReimbursement.cs
    }
}
