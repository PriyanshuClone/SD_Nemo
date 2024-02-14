using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeReimbursementRequestDto
    {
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
    }
}
