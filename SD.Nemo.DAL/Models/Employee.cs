using Microsoft.AspNetCore.Identity;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class Employee : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public virtual ICollection<EmployeeRole> EmployeeRoles { get; set; }
        public virtual ICollection<EmployeeContactDetail> EmployeeContactDetailes { get; set; }

    }
}
