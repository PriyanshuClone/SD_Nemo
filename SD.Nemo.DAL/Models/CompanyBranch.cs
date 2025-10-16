using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{

    [Index(nameof(CompanyBranchName), IsUnique = true)]
    public class CompanyBranch : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CompanyBranchId")]
        public Guid Id { get; set; }
        //public Guid? AddressId { get; set; }
        //[ForeignKey(nameof(AddressId))]
        //public AddressDetail AddressDetail { get; set; }

        [Required]
        [Column("CompanyBranchName")]
        public string CompanyBranchName { get; set; }
        public Guid CurrencyId { get; set; }

        [ForeignKey(nameof(CurrencyId))]
        public Currency Currency { get; set; }

        public int Status { get; set; }
        public Guid CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; }
        public virtual ICollection<CompanyBranchContactDetail> CompanyBranchContactDetails { get; set; }
        public virtual ICollection<CompanyStatutoryIdentity> CompanyStatutoryIdentities { get; set; }
        public virtual ICollection<BranchAddressDetail> BranchAddressDetails { get; set; }

        public virtual ICollection<BonusFreezing> BonusFreezings { get; set; }

        public virtual ICollection<Shift> Shifts { get; set; }




        //public DateTime RecordInsertedOn { get; set; }
        //public Guid RecordInsertedBy { get; set; }
        //public DateTime? RecordUpdatedOn { get; set; }
        //public Guid? RecordUpdatedBy { get; set; }

        //public virtual TblEmployeeContactDetail? GuidContact { get; set; }
        //public virtual ICollection<TblCompanyBranchContactDetail> TblCompanyBranchContactDetails { get; set; }
        //public virtual ICollection<TblCompanyTaxDeductor> TblCompanyTaxDeductors { get; set; }
        //public virtual ICollection<TblEmployeeBasicDetail> TblEmployeeBasicDetails { get; set; }
        //public virtual ICollection<TblEsirule> TblEsirules { get; set; }
        //public virtual ICollection<TblLabourWelfare> TblLabourWelfares { get; set; }
        //public virtual ICollection<TblPfrule> TblPfrules { get; set; }
        //public virtual ICollection<TblProfessionalTax> TblProfessionalTaxes { get; set; }
    }
}
