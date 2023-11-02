using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class TblEmployee : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        //public Guid guidEmployeeId { get; set; }
    }
}
