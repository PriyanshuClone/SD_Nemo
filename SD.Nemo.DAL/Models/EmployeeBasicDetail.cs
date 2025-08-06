using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeBasicDetail : BaseClass
    {
        //public TblEmployeeBasicDetail()
        //{
        //    TblCompanyTaxDeductors = new HashSet<TblCompanyTaxDeductor>();
        //    TblEmployeeAllowedLeaves = new HashSet<TblEmployeeAllowedLeaf>();
        //    TblEmployeeBankDetails = new HashSet<TblEmployeeBankDetail>();
        //    TblEmployeeCtcs = new HashSet<TblEmployeeCtc>();
        //    TblEmployeeEducationDetails = new HashSet<TblEmployeeEducationDetail>();
        //    TblEmployeeEsiDetails = new HashSet<TblEmployeeEsiDetail>();
        //    TblEmployeeFamilyDetails = new HashSet<TblEmployeeFamilyDetail>();
        //    TblEmployeeIdentificationProofs = new HashSet<TblEmployeeIdentificationProof>();
        //    TblEmployeeLoanPayments = new HashSet<TblEmployeeLoanPayment>();
        //    TblEmployeeNominees = new HashSet<TblEmployeeNominee>();
        //    TblEmployeePerquisites = new HashSet<TblEmployeePerquisite>();
        //    TblEmployeePfDetails = new HashSet<TblEmployeePfDetail>();
        //    TblEmployeeReimbursements = new HashSet<TblEmployeeReimbursement>();
        //    TblEmployeeStatutoryIdentityNos = new HashSet<TblEmployeeStatutoryIdentityNo>();
        //    TblEmployeeVpfDetails = new HashSet<TblEmployeeVpfDetail>();
        //    TblItHomeLoanRepayments = new HashSet<TblItHomeLoanRepayment>();
        //    TblItHouseRents = new HashSet<TblItHouseRent>();
        //    TblItInvestmentAmounts = new HashSet<TblItInvestmentAmount>();
        //    TblItOtherSourcesOfIncomeAmounts = new HashSet<TblItOtherSourcesOfIncomeAmount>();
        //    TblItPreviousEmployments = new HashSet<TblItPreviousEmployment>();
        //    TblItRentalIncomes = new HashSet<TblItRentalIncome>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeId")]
        public Guid EmployeeId { get; set; }
        [Required]
        public string? EmployeeCode { get; set; }

        public string? PayCode { get; set; }
        public string? GroupLeader { get; set; }


        //public Guid? GuidUserId { get; set; }
        public Guid DesignationId { get; set; }
        [ForeignKey(nameof(DesignationId))]
        public Designation Designation { get; set; }
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public DateTime? DateOfJoining { get; set; }

        public DateTime? DateOfExit { get; set; }

        public string? PostedInCity { get; set; }

        public Guid DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; }

        public Guid CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; }
        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        public Guid? ManagerId { get; set; }

        [ForeignKey(nameof(ManagerId))]
        public virtual EmployeeBasicDetail Manager { get; set; }

        public Guid? MinimumWagesCategoryId { get; set; }

        [ForeignKey(nameof(MinimumWagesCategoryId))]
        public MinimumWagesCategory? MinimumWagesCategory { get; set; }

        public int Status { get; set; }


        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public Guid? GuidContactId { get; set; }


        //public virtual Company GuidCompany { get; set; } = null!;
        //public virtual TblCompanyBranch? GuidCompanyBranch { get; set; }
        //public virtual TblEmployeeContactDetail? GuidContact { get; set; }
        //public virtual TblDepartment NDepartment { get; set; } = null!;
        //public virtual ICollection<TblCompanyTaxDeductor> TblCompanyTaxDeductors { get; set; }
        //public virtual ICollection<TblEmployeeAllowedLeaf> TblEmployeeAllowedLeaves { get; set; }
        public virtual ICollection<EmployeeBankDetail> EmployeeBankDetails { get; set; }
        public virtual ICollection<AddressDetail> AddressDetailes { get; set; }

        public virtual ICollection<EmployeeAttendance> EmployeeAttendances { get; set; }
        public virtual ICollection<EmployeeCtc> EmployeeCtcs { get; set; }
        public virtual ICollection<EmployeeEducationDetail> EmployeeEducationDetails { get; set; }
        //public virtual ICollection<TblEmployeeEsiDetail> TblEmployeeEsiDetails { get; set; }
        public virtual ICollection<EmployeeFamilyDetail> EmployeeFamilyDetails { get; set; }
        public virtual ICollection<EmployeeIdentificationProof> EmployeeIdentificationProofs { get; set; }
        public virtual ICollection<EmployeeLoanPayment> EmployeeLoanPayments { get; set; }
        public virtual ICollection<EmployeeContactDetail> EmployeeContactDetails { get; set; }
        public virtual ICollection<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityNo { get; set; }

        public virtual ICollection<EmployeeMovement> EmployeeMovements { get; set; }
        public virtual ICollection<TblLeaveTypeMaster> LeaveTypeMasters { get; set; }
        public virtual ICollection<EmployeePersonalDetail> EmployeePersonalDetails { get; set; }

        public virtual ICollection<Salary> Salaries { get; set; }
        public virtual ICollection<PfPreviousEmployeeDetail> PfPreviousEmployeeDetails { get; set; }
        public virtual ICollection<LeaveRequestStatus> LeaveRequestStatuses { get; set; }

        public virtual ICollection<EmployeeleaveDetail> EmployeeleaveDetails { get; set; }

        public virtual ICollection<EmployeePfDetail> EmployeePfDetails { get; set; }

        public virtual ICollection<ItPreviousEmployment> ItPreviousEmployments { get; set; }

        public virtual ICollection<EmployeeVpfDetail> EmployeeVpfDetails { get; set; }
        public virtual ICollection<EmployeeEsiDetail> EmployeeEsiDetails { get; set; }

        public virtual ICollection<EmployeeNominee> EmployeeNomineeDetails { get;  set; }




        //public virtual ICollection<TblEmployeeNominee> TblEmployeeNominees { get; set; }
        //public virtual ICollection<TblEmployeePerquisite> TblEmployeePerquisites { get; set; }

        //public virtual ICollection<TblEmployeeReimbursement> TblEmployeeReimbursements { get; set; }
        //public virtual ICollection<TblEmployeeStatutoryIdentityNo> TblEmployeeStatutoryIdentityNos { get; set; }
        //public virtual ICollection<TblEmployeeVpfDetail> TblEmployeeVpfDetails { get; set; }
        //public virtual ICollection<TblItHomeLoanRepayment> TblItHomeLoanRepayments { get; set; }
        //public virtual ICollection<TblItHouseRent> TblItHouseRents { get; set; }
        //public virtual ICollection<TblItInvestmentAmount> TblItInvestmentAmounts { get; set; }
        //public virtual ICollection<TblItOtherSourcesOfIncomeAmount> TblItOtherSourcesOfIncomeAmounts { get; set; }
        //public virtual ICollection<TblItPreviousEmployment> TblItPreviousEmployments { get; set; }
        //public virtual ICollection<TblItRentalIncome> TblItRentalIncomes { get; set; }
    }
}
