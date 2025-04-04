using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeFamilyDetail : BaseClass
    {
        //public TblEmployeeFamilyDetail()
        //{
        //    TblEmployeeContactDetailsFamilies = new HashSet<TblEmployeeContactDetailsFamily>();
        //    TblEmployeeNominees = new HashSet<TblEmployeeNominee>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[Column("EmployeeFamilyId")]
        public Guid EmployeeFamilyId { get; set; }

        [Required]
        public string MemberName { get; set; } = null!;
        public string MemberRelation { get; set; } = null!;
        public DateTime? MemberDob { get; set; }
        //public bool Nominee { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual TblEmployeeBasicDetail? GuidEmployee { get; set; }
        //public virtual ICollection<TblEmployeeContactDetailsFamily> TblEmployeeContactDetailsFamilies { get; set; }
        public virtual ICollection<EmployeeContactDetailsFamily> EmployeeContactDetailsFamilies { get; set; }
        public virtual ICollection<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationProofs { get; set; }


        //public virtual ICollection<TblEmployeeNominee> TblEmployeeNominees { get; set; }
    }
}
