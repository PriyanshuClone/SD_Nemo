using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class BulkRegistrationRequestDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? TenantSchema { get; set; }
        public string? PhoneNumber { get; set; }



        [Required(ErrorMessage = "Email is required.")]
        public string? Email { get; set; }

        public DateTime? InvitationDate { get; set; }

      

    }
}
