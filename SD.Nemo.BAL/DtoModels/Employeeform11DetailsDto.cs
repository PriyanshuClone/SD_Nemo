using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class Employeeform11DetailsDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }

        public DateTime? DateOfJoining { get; set; }

        // Family Details
        public List<FamilyMemberDTO> FamilyDetails { get; set; }

        // Personal Details
        public string DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string MaritalStatus { get; set; }

        // Contact Details
        public string Email { get; set; }
        public string MobileNumber { get; set; }

        // Statutory Details//
        public string PanNumber { get; set; }
        public string PFNumber { get; set; }
        public string UANNumber { get; set; }

        // Bank Details
        public string BankAccountNumber { get; set; }
        public string IFSCCode { get; set; }


        public Guid BranchId { get; set; }
        public string BranchName { get; set; }
        public string Month { get; set; }




        ///previous employee detail
        public Guid PfPreviousEmployeeDetailId { get; set; }

        public string? CompanyName { get; set; } = null!;
        public string? PreviousEmployerUAN { get; set; }
        public DateTime? PreviousEmployerJoiningDate { get; set; }
        public DateTime? PreviousEmployerExitDate { get; set; }
        public bool? EPFApplicable { get; set; }


        //employee educational details
        public Guid EmployeeEducationDetailsId { get; set; }
        public string? EmployeeQualification { get; set; }
        public int? EmployeeYearOfPassing { get; set; }
        public string? EmployeeBoardOrUniversity { get; set; }
        public decimal? EmployeePercentageSecured { get; set; }
        public decimal? EmployeeCgpasecured { get; set; }
        public string? EmployeeCertificateImage { get; set; }
        public string? EmployeeMarksheetImage { get; set; }

    }
    public class FamilyMemberDTO
    {
        public string MemberName { get; set; }
        public string Relation { get; set; }
    }
}

