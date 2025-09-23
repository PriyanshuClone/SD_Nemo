using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeBasicdetaildto
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? Group { get; set; }
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public DateTime? DateOfExit { get; set; }
        public int Status { get; set; }
        public Guid DesignationId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid CompanyBranchId { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }

    }

    public class EmployeePersonalDetailsDto
    {
        public Guid EmployeePersonalDetailsId { get; set; }
        public Guid EmployeeId { get; set; }
        public String? EmployeeDob { get; set; }
        public string GenderId { get; set; }
        public string? MaritalStatus { get; set; }
        public int Status { get; set; }
        public string EmployeeNationality { get; set; } = null!;
        public string? EmployeeBloodGroup { get; set; }
        public string? EmployeePhoto { get; set; }
    }

    public class EmployeeIdentificationProofsDto
    {
        public Guid EmployeeIdentificationProofId { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeIdentificationType { get; set; } = null!;
        public int Status { get; set; }

        public List<IdentificationProofFileDto> ProofFiles { get; set; } = new();
    }

    public class IdentificationProofFileDto
    {
        public string EmployeeIdentificationNo { get; set; } = null!;
        public string EmployeeIdentificationProofImages { get; set; } = null!;
    }

    public class AddressDetailRequestsDto
    {
        public Guid Id { get; set; }

        [Required]
        public Guid EmployeeId { get; set; }
        public string? AddressType { get; set; }

        public string? AddressLine { get; set; }
        public string? PinCode { get; set; }

        public Guid? CountryId { get; set; }

        public Guid? StateId { get; set; }

        public Guid? CityId { get; set; }

        public int Status { get; set; }
    }


    public class EmployeeContactDetailsDto
    {
        public Guid EmployeeContactDetailsId { get; set; }
        public Guid EmployeeId { get; set; }
        public string Email { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string? SecondaryMobileNo { get; set; } 
        public string? WorkPhoneNo { get; set; }
        public string? FloorNumber { get; set; }
        public string? SeatingType { get; set; }
        public string? ExtensionNo { get; set; }
        public string? Remark { get; set; }

        public int Status { get; set; }

    }


    public class EmployeeBankDetaelDto
    {

        public Guid Id { get; set; }
        public Guid? BankMasterId { get; set; }


        public Guid EmployeeId { get; set; }
        public string AccountNumber { get; set; }
        public string Ifsccode { get; set; } = null!;
        public string? MicrCode { get; set; }
        public string AccountHolderName { get; set; } = null!;
        public string BranchName { get; set; } = null!;
        public string? BranchAddress { get; set; }
        public string? Bank { get; set; }
        public string AccountType { get; set; } = null!;

        public string? IBANNumber { get; set; }
        public string Status { get; set; } = null!;
        public string? PaymentType { get; set; }
        public string? CancelledCheque { get; set; }
    }


    public class EmployeeEducationDetailsDto
    {
        public Guid EmployeeEducationDetailsId { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeQualification { get; set; }
        public int? EmployeeYearOfPassing { get; set; }
        public string? EmployeeBoardOrUniversity { get; set; }
        public decimal? EmployeePercentageSecured { get; set; }
        public decimal? EmployeeCgpasecured { get; set; }
        public string? EmployeeCertificateImage { get; set; }
        public string? EmployeeMarksheetImage { get; set; }
        public int Status { get; set; }
    }


    public class EmployeeStatutoriesIdentityNoDto
    {

        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }
        public string? EmployeePanno { get; set; }
        public string? TDSRegime { get; set; }

        public string? EmployeePfno { get; set; }
        public string? EmployeeUanno { get; set; }
        public string? EmployeeEsino { get; set; }
        public int Status { get; set; }
    }

    public class EmployeeFamilyDetailsDto
    {
        public Guid EmployeeFamilyId { get; set; }

        [Required]
        public string MemberName { get; set; } = null!;
        public string MemberRelation { get; set; } = null!;
        public DateTime? MemberDob { get; set; }

        public Guid EmployeeId { get; set; }
        public int Status { get; set; }

    }

    public class EmployeeContactDetaalFamilyDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeFamilyId { get; set; }

        public string? WorkEmailId { get; set; }
        public string? PersonalEmailId { get; set; }
        public string PrimaryMobileNo { get; set; } = null!;
        public string? SecondaryMobileNo { get; set; }
        public string? WorkPhoneNo { get; set; }
        public bool? EmergencyContactNumber { get; set; }
        public string? Remark { get; set; }
        public int Status { get; set; }
    }

    public class PfPreviousEmployeeDetailsDto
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

    public class EmployeeMedicalDetailDto
    {
        public Guid MedicalId { get; set; }

        public Guid EmployeeId { get; set; }

        public bool IsMedicallyFit { get; set; }

        public string? PhysicalDisabilities { get; set; }
        public string? KnownAllergies { get; set; }
        public string? CurrentMedications { get; set; }

        public string? MedicalInsuranceProvider { get; set; }
        public string? PolicyNumber { get; set; }

        public string? MedicalFitnessCertificate { get; set; }   
        public string? InsuranceCard { get; set; }              
    }


    public class DeclarationAndAgreementDto
    {
        public Guid AggrementId { get; set; }
        public Guid EmployeeId { get; set; }

        public bool? AcceptTermsAndConditions { get; set; }
        public bool? ConsentBackgroundVerification { get; set; }
        public bool? MaintainConfidentiality { get; set; }
        public bool? AbideByCompanyCodeOfConduct { get; set; }
        public bool? AuthorizeSalaryDisclosure { get; set; }

        public string? SignedOfferLetter { get; set; }   
        public string? SignedNdaOrConfidentialityAgreement { get; set; } 
        public string? BackgroundVerificationForm { get; set; } 
    }

    public class EmployeeNomineesDto
    {

        public Guid EmployeeNomineeId { get; set; }
        public Guid EmployeeFamilyId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid EmployeeNomineeTypeId { get; set; }
        public decimal NomineePercentOfShare { get; set; }

    }

    public class EmployeeCombinedDetailDto
    {
        public EmployeeBasicdetaildto BasicDetail { get; set; }
        public EmployeePersonalDetailsDto PersonalDetail { get; set; }
        public EmployeeContactDetailsDto contactDetails { get; set; }

        public List<AddressDetailRequestsDto> addressDetailRequests { get; set; } 

        public List<EmployeeFamilyDetailsDto> employeeFamilyDetailsDto { get; set; } 
        public  List<EmployeeContactDetaalFamilyDto>  contactfamilydto { get; set; } 

        public List<EmployeeIdentificationProofsDto> IdentificationProofs { get; set; } 


    }

    public class combine
    {
        public EmployeeEducationDetailsDto Educationdetail { get; set; }

    }


    public class combinebank
    {

        public EmployeeBankDetaelDto Bankdetail { get;set; }
    }

    public class Statuatoriesdto
    {
        public  EmployeeStatutoriesIdentityNoDto Statutorydetail { get; set;}
    }

    public class DeclarationAndAgreement
    {
        public DeclarationAndAgreementDto EmployeAggrementDetails { get; set; }
    }




    public class Familydto
    {
        public EmployeeFamilyDetailsDto familydetail { get; set;} 
    }


    public class PfPreviousEmployeeDetails
    {
        public PfPreviousEmployeeDetailsDto PreviousEmployeeDetails {  get; set; }  
    }


    public class EmployeeMedicalDetail
    {
        public EmployeeMedicalDetailDto EmployeeMedicalDetails { get; set; }
    }


    public class DashboardSummaryDto
    {
        public int TotalInvitations { get; set; }
        public int Completed { get; set; }
        public int InProgress { get; set; }
        public int Pending { get; set; }
        public int Hold { get; set; }   
    }
    public class ApproveEmployeeRequestDto
    {
        public Guid EmployeeId { get; set; }
        public Guid DesignationId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid CompanyBranchId { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }

    }

}
