using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblCompanyBranch
    {
        //public TblCompanyBranch()
        //{
        //    TblCompanyBranchContactDetails = new HashSet<TblCompanyBranchContactDetail>();
        //    TblCompanyTaxDeductors = new HashSet<TblCompanyTaxDeductor>();
        //    TblEmployeeBasicDetails = new HashSet<TblEmployeeBasicDetail>();
        //    TblEsirules = new HashSet<TblEsirule>();
        //    TblLabourWelfares = new HashSet<TblLabourWelfare>();
        //    TblPfrules = new HashSet<TblPfrule>();
        //    TblProfessionalTaxes = new HashSet<TblProfessionalTax>();
        //}

        [Key]
        public Guid GuidCompanyBranchId { get; set; }
        public Guid? GuidCompanyId { get; set; }

        public Guid guidAddressId { get; set; }
       /* public Guid? GuidContactId { get; set; } */      //do not use

        public string? TCompanyBranchName { get; set; }
        //public Guid? GuidLocationId { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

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
