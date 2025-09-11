using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    
    public class EmployeeExtensionReport
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? FatherName { get; set; }
        public string? GroupLeader { get; set; }

        public Guid CompanyId { get; set; }
        public string? CompanyName { get; set; }

        public Guid CompanyBranchId { get; set; }
        public string? CompanyBranchName { get; set; }


        public DateTime? DateOfJoining { get; set; }
        public string? EmployeeDob { get; set; }
        public string? GenderId { get; set; }
        public string? MaritalStatus { get; set; }
        public string EmployeeNationality { get; set; } 
        public string? EmployeeBloodGroup { get; set; }
        public string? DepartmentName { get; set; }
        public Guid DepartmentId { get; set; }       

        public Guid DesignationId { get; set; }      
        public string? DesignationName { get; set; }
        public string? Email { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string? SecondaryMobileNo { get; set; }
        public string? WorkPhoneNo { get; set; }
        public string? FloorNumber { get; set; }
        public string? SeatingType { get; set; }
        public string? ExtensionNo { get; set; }
        public string? EmployeePfno { get; set; }
        public string? EmployeeUanno { get; set; }
        public string? EmployeeEsino { get; set; }
        public string? EmployeePanno { get; set; }
        public DateTime? DateOfExit { get; set; }
        public string? PostedInCity { get; set; }
        public string? ManagerCode { get; set; }
        public string? ManagerName { get; set; }
        public string? EmergencyContactNumber { get; set; }
        public string? EmployeeQualification { get; set; }

        public string? ProfessionaleQualification { get; set; }

        //public string? PreviousExperience { get; set; }
        //public string? ExperinceWithCurrentCompany { get; set; }

        //public string? TotalExperience { get; set; }

        public decimal? PreviousExperience { get; set; }
        public decimal? ExperinceWithCurrentCompany { get; set; }
        public decimal? TotalExperience { get; set; }

        public int Status { get; set; }




    }
}
