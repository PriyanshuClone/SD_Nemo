using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class RoleRequestFieldDto
    {

        public string Email { get; set; }

        public Guid RoleID { get; set; }
        public Role Role { get; set; }
    }
}
