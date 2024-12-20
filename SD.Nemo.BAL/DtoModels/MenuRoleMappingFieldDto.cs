using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class MenuRoleMappingFieldDto
    {
        public Guid MenuRoleMappingId { get; set; }
        public Guid MenuID { get; set; }
        public MenuMaster MenuMaster { get; set; }
        public Guid RoleID { get; set; }
        public Role RoleMaster { get; set; }

        public Role Role { get; set; }
    }
}
