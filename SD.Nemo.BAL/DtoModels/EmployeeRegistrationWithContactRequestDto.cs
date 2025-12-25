using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeRegistrationWithContactRequestDto
    {
        [Required(ErrorMessage = "FirstName is required.")]
        public string? FirstName { get; set; }
        
        [Required(ErrorMessage = "LastName is required.")]
        public string? LastName { get; set; }
        
        [Required(ErrorMessage = "TenantSchema is required.")]
        public string? TenantSchema { get; set; }


        [Required(ErrorMessage = "Email is required.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }

        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }

        //EmployeeContact Column ----------------------------------------------------------------------

        public Guid EmployeeContactDetailsId { get; set; }
        public Guid EmployeeId { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string SecondaryMobileNo { get; set; } 
        public string? WorkPhoneNo { get; set; }
        public string? FloorNumber { get; set; }
        public string? SeatingType { get; set; }
        public string ExtensionNo { get; set; }
        public string? Remark { get; set; }

        public int Status { get; set; }


    }
}
