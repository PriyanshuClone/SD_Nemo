using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeBasicDetailReportDto
    {
       
     

        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public Guid DesignationId { get; set; }
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
      
        public Guid CompanyId { get; set; }
        public Guid CompanyBranchId { get; set; }



        //EmployeeContactDetails

        public Guid EmployeeContactDetailsId { get; set; }

        public Guid? AddressId { get; set; }
        public string? WorkEmailId { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string SecondaryMobileNo { get; set; } = null!;
        public string? WorkPhoneNo { get; set; }
        public int ExtensionNo { get; set; }


        // EmployeeEducationDetails

        public Guid EmployeeEducationDetailsId { get; set; }
        public string? EmployeeQualification { get; set; }
        public int? EmployeeYearOfPassing { get; set; }
        public string? EmployeeBoardOrUniversity { get; set; }
        public decimal? EmployeePercentageSecured { get; set; }
        public decimal? EmployeeCgpasecured { get; set; }
        public string? EmployeeCertificateImage { get; set; }
        public string? EmployeeMarksheetImage { get; set; }



        // EmployeeIdentificationProofId

        public Guid EmployeeIdentificationProofId { get; set; }

        public string EmployeeIdentificationType { get; set; } = null!;
        public string EmployeeIdentificationNo { get; set; } = null!;
        public string? EmployeeIdentificationProofImage { get; set; }
      


        // Employee Bank Details

        public Guid EmployeeBankDetailId { get; set; }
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

        //EmployeeFamilyId

        public Guid EmployeeFamilyId { get; set; }

        [Required]
        public string MemberName { get; set; } = null!;
        public string MemberRelation { get; set; } = null!;
       
      
        public int Status { get; set; }

    }
}

