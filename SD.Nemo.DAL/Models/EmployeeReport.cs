using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeReport
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public int EmployeeStatus { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid DesignationId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid CompanyBranchId { get; set; }

        public string? EmployeeDob { get; set; }
        public string GenderId { get; set; }
        public string? MaritalStatus { get; set; }
        public string EmployeeNationality { get; set; } = null!;
        public string? EmployeeBloodGroup { get; set; }
        public string? EmployeePhoto { get; set; }

        public string AccountNumber { get; set; }
        public string Ifsccode { get; set; } = null!;
        public string? MicrCode { get; set; }
        public string AccountHolderName { get; set; } = null!;
        public string BranchName { get; set; } = null!;
        public string? BranchAddress { get; set; }
        public string Bank { get; set; } = null!;
        public string AccountType { get; set; } = null!;
        public string? PaymentType { get; set; }
        public string? CancelledCheque { get; set; }

        public string? WorkEmailId { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string SecondaryMobileNo { get; set; } = null!;
        public string? WorkPhoneNo { get; set; }
        public int ExtensionNo { get; set; }

        public string? EmployeeQualification { get; set; }
        public int? EmployeeYearOfPassing { get; set; }
        public string? EmployeeBoardOrUniversity { get; set; }
        public decimal? EmployeePercentageSecured { get; set; }
        public decimal? EmployeeCgpasecured { get; set; }
        public string? EmployeeCertificateImage { get; set; }
        public string? EmployeeMarksheetImage { get; set; }

        public string MemberName { get; set; } = null!;
        public string MemberRelation { get; set; } = null!;

        public string EmployeeIdentificationType { get; set; } = null!;
        public string EmployeeIdentificationNo { get; set; } = null!;
        public string? EmployeeIdentificationProofImage { get; set; }

        public Guid EmployeeNomineeId { get; set; }
        public Guid EmployeeNomineeTypeId { get; set; }
        public decimal NomineePercentOfShare { get; set; }
    }
}
