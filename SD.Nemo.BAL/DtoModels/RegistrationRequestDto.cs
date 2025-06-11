using System.ComponentModel.DataAnnotations;

namespace SD.Nemo.BAL.DtoModels
{
    public class RegistrationRequestDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? TenantSchema { get; set; }


        [Required(ErrorMessage = "Email is required.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }

        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }
    }
}
