using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ReimbursementsHeadRequestDto
    {
        public Guid GuidReimbursementsHeadId { get; set; }
        public string TReimbursementHeadName { get; set; } = null!;
        public string? TReimbursementDisplayName { get; set; }
        public decimal DMaximumReimbursableAmount { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
    }
}
