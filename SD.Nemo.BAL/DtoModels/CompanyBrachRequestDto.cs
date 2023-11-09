using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyBrachRequestDto
    {
        public Guid GuidCompanyBranchId { get; set; }

        public Guid guidAddressId { get; set; }
        public Guid? GuidCompanyId { get; set; }
        //public Guid? GuidContactId { get; set; }
        public string? TCompanyBranchName { get; set; }
        public int NStatus { get; set; }

        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

    }
}
