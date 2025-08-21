using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public  class HrRegisterEmployeeDto
    {

        public string? FirstName { get; set; }

        [Required]
        [EmailAddress] 
        public string Email { get; set; }
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }
        public string? Password { get; set; } 
    }
}
