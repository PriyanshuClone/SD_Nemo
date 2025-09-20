using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SD.Nemo.DAL.Models.EmployeedataDto;

namespace SD.Nemo.DAL.Models
{
    public class EmployeedataDto
    {
        public Guid EmployeeId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid CompanyBranchId { get; set; }
        public string Branchname { get; set; }   
        public string? EmployeeCode { get; set; }
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public DateTime? DateOfJoining { get; set; }

        public DateTime? DateOfExit { get; set; }
        public Guid DesignationId { get; set; }
        public string? DepartmentName { get; set; }
        public Guid DepartmentId { get; set; }
        public string? DesignationName { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }

        public string MinimumWagesCategoryName { get; set; }

        public int Status { get; set; }

        public List<Employepersonaldetailsdto> employepersonaldetailsdtos { get; set; }
        public List<EmployeecontactReportsDto>? Employees { get; set; }
        public List<EmployeeAddresssdto> employeeAddresssdtos { get; set; }
        public List<EmployeeBankDetaillsdto>? EmployeeBankDetails { get; set; }
        public List<EmployeeFamilyDetaielDto> FamilyDetails { get; set; }
        public List<EmployeeEducationreport> employeeEducationreports { get; set; }
        public List<Employeestuatory>? EmployeeStatutoryIdentityNos { get; set; }
        public List<ItPreviousEmploymentsDto> itPreviousEmploymentDtos { get; set; }
        public List<EmployeePfDetailsDto>? Employeepfdetail { get; set; }

        public List<EmployeeVpfDetailsDto>? employeeVpfDetailDtos { get; set; }

        public List<EmployeeEsiDetailRequestsDto>? employeeEsiDetailRequestDtos { get; set; }

        public List<PfPreviousEmployeeDetaillDto> pfPreviousEmployeeDetaillDtos { get; set; }

       

    }

        public class Employepersonaldetailsdto
        {

            public Guid EmployeePersonalDetailsId { get; set; }
            public string? EmployeeDob { get; set; }
            public string GenderId { get; set; }
            public string? MaritalStatus { get; set; }
            public string EmployeeNationality { get; set; } = null!;
            public string? EmployeeBloodGroup { get; set; }
            public string? EmployeePhoto { get; set; }
        }
        public class EmployeecontactReportsDto
        {

            public string WorkEmail { get; set; }
            public string PersonalEmail { get; set; }
            public string PrimaryMobileNo { get; set; }
            public string SecondaryMobileNo { get; set; }
            public string WorkPhoneNo { get; set; }
            public string ExtensionNo { get; set; }
        }

        public class EmployeeAddresssdto
        {
            public string AddressType { get; set; }
            public string Country { get; set; }
            public string State { get; set; }
            public string City { get; set; }
            public string Address { get; set; }
            public string Pincode { get; set; }
        }

        public class EmployeeBankDetaillsdto
        {
            public string AccountNumber { get; set; }
            public string Bank { get; set; }
            public string IfscCode { get; set; }
            public string AccountType { get; set; }
            public string AccountHolderName { get; set; }
            public string BranchName { get; set; }
            public string BranchAddress { get; set; }
            public string MicrCode { get; set; }
            public string PaymentType { get; set; }
        }

        public class EmployeeFamilyDetaielDto
        {
            public Guid EmployeeFamilyId { get; set; }

            public string MemberName { get; set; } = null!;
            public string MemberRelation { get; set; } = null!;
            public DateTime? MemberDob { get; set; }


        }

        public class EmployeeEducationreport
        {
            public string? Qualification { get; set; }
            public int? YearOfPassing { get; set; }
            public string? BoardOrUniversity { get; set; }
            public decimal? Percentage { get; set; }
            public decimal? Cgpa { get; set; }
        }

        public class Employeestuatory
        {
            public string PanNo { get; set; }
            public string PfNo { get; set; }
            public string UanNo { get; set; }
            public string EsiNo { get; set; }

        }

        public class ItPreviousEmploymentsDto
        {

            public Guid UtilityFinancialYearId { get; set; }
            public Guid EmployeeId { get; set; }
            public decimal IncomeAfterExemptions { get; set; }
            public decimal IncomeTaxAmount { get; set; }
            public decimal ProfessionalTaxAmount { get; set; }
            public decimal EmployeePfamount { get; set; }
            public decimal LeaveEncashmentAmountExemptions { get; set; }
        }

        public class EmployeePfDetailsDto
        {

            public bool EmployeePfApplicable { get; set; }
            public string? EmployeePfEffectiveDate { get; set; }
            public bool? IncludeEdliInCtcOverruleCompanyValue { get; set; }
            public bool? IncludePfAdminChargesInCtcOverruleCompanyValue { get; set; }
            public bool? IncludePfEmployerContributionInCtcOverruleCompanyValue { get; set; }
            public string? PfCalculationOn { get; set; }
            public string? PfOverridableEmployee { get; set; }
            public string? EmployerContributionCalculate { get; set; }
            public string? EmployeeContributionCalculate { get; set; }


        }


        public class EmployeeVpfDetailsDto
        {
            public string EmployeeVpfEffectiveDate { get; set; }
            public string EmployeeVpfFixedOrPercent { get; set; } = null!;
            public decimal? EmployeeVpfAmount { get; set; }
            public decimal? EmployeeVpfPercent { get; set; }

        }


        public class EmployeeEsiDetailRequestsDto
        {
            public string EmployeeEsiEffectiveDate { get; set; }
            public bool IncludeEsiEmployerContributionInCtcOverruleCompanyValue { get; set; }
        }

        public class PfPreviousEmployeeDetaillDto
        {
            public Guid PfPreviousEmployeeDetailId { get; set; }

            public Guid EmployeeId { get; set; }

            public string? CompanyName { get; set; } = null!;
            public string? UANnumber { get; set; }
            public DateTime? DateOfJoining { get; set; }

            public DateTime? DateOfExit { get; set; }
            public bool? IsEPFapplicable { get; set; }

            public decimal? TotalWorkingExperience { get; set; }


            public int? Status { get; set; }
        }
}


    



