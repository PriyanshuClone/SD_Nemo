using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{

    [Index(nameof(Email), IsUnique = true)]

    public partial class EmployeeContactDetail : BaseClass
    {
        //public TblEmployeeContactDetail()
        //{
        //    TblCompanyBranches = new HashSet<CompanyBranch>();
        //    TblEmployeeBasicDetails = new HashSet<TblEmployeeBasicDetail>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeContactDetailsId")]
        public Guid EmployeeContactDetailsId { get; set; }

        //public Guid? AddressId { get; set; }
        //[ForeignKey(nameof(AddressId))]
        //public AddressDetail AddressDetail { get; set; }

        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        [Required]
        //public string? WorkEmailId { get; set; }

        [Column("Email")]
        public string Email { get; set; }

        [ForeignKey(nameof(Email))]
        public virtual Employee Employee { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string? SecondaryMobileNo { get; set; }
        public string? WorkPhoneNo { get; set; }
        public string? FloorNumber { get; set; }
        public string? SeatingType { get; set; }


        public string? ExtensionNo { get; set; }
        public string? Remark { get; set; }

        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual ICollection<CompanyBranch> TblCompanyBranches { get; set; }
        //public virtual ICollection<TblEmployeeBasicDetail> TblEmployeeBasicDetails { get; set; }
    }
}
