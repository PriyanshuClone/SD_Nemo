using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeContactDetailsFamily : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeContactDetailsFamilyId")]
        public Guid Id { get; set; }

        [Required]
        public Guid EmployeeFamilyId { get; set; }

        [ForeignKey(nameof(EmployeeFamilyId))]
        public EmployeeFamilyDetail EmployeeFamilyDetail { get; set; }
        public string? WorkEmailId { get; set; }
        public string? PersonalEmailId { get; set; }
        public string PrimaryMobileNo { get; set; } = null!;
        public string? SecondaryMobileNo { get; set; }
        public string? WorkPhoneNo { get; set; }
        public bool? EmergencyContactNumber { get; set; }
        public string? Remark { get; set; }
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }
        //public bool? BIsEmergencyContact { get; set; }

        //public virtual TblEmployeeFamilyDetail GuidEmployeeFamilyDetail { get; set; } = null!;
    }
}
