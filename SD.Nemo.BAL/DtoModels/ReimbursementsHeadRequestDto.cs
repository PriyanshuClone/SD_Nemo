using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ReimbursementsHeadRequestDto
    {
        public Guid Id { get; set; }
        public string ReimbursementHeadName { get; set; } = null!;
        public string ReimbursementDisplayName { get; set; }
        public decimal MaximumReimbursableAmount { get; set; }
        public int Status { get; set; }
        //public string RecordInsertedOn { get; set; }
        //public Guid RecordInsertedBy { get; set; }
        //public string RecordUpdatedOn { get; set; }
        //public Guid RecordUpdatedBy { get; set; }
    }
}
