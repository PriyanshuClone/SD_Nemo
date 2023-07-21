using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblEmployeeFamilyDetail
    {
        public TblEmployeeFamilyDetail()
        {
            TblEmployeeContactDetailsFamilies = new HashSet<TblEmployeeContactDetailsFamily>();
            TblEmployeeNominees = new HashSet<TblEmployeeNominee>();
        }

        [Key]
        public Guid GuidEmployeeFamilyDetailId { get; set; }
        public string TMemberName { get; set; } = null!;
        public string TMemberRelation { get; set; } = null!;
        public DateTime? DtMemberDob { get; set; }
        public bool BNominee { get; set; }
        public Guid? GuidEmployeeId { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        public virtual TblEmployeeBasicDetail? GuidEmployee { get; set; }
        public virtual ICollection<TblEmployeeContactDetailsFamily> TblEmployeeContactDetailsFamilies { get; set; }
        public virtual ICollection<TblEmployeeNominee> TblEmployeeNominees { get; set; }
    }
}
