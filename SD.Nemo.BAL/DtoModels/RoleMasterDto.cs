using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class RoleMasterDto
    {
        public Guid RoleID { get; set; }

        public string RoleName { get; set; }
        public string RoleDisplayName { get; set; }

        public string Remarks { get; set; }

        public int Status { get; set; }
    }
}
