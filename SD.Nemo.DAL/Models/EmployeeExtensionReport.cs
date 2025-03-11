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
        public string EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string CompanyName { get; set; }
        public string CompanyBranchName { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public string? EmployeeDob { get; set; }
        public string GenderId { get; set; }
        public string? MaritalStatus { get; set; }
        public string EmployeeNationality { get; set; } 
        public string? EmployeeBloodGroup { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public string Email { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string? SecondaryMobileNo { get; set; }
        public string? WorkPhoneNo { get; set; }
        public string? FloorNumber { get; set; }
        public string? SeatingType { get; set; }
        public int? ExtensionNo { get; set; }
        public DateTime? DateOfExit { get; set; }
        public string? ManagerCode { get; set; }
        public string? ManagerName { get; set; }
        public string? FatherName { get; set; } 

        public string? FatherMobileNo { get; set; } = null!;

    }
}
