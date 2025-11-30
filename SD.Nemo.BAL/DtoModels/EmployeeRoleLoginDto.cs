using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeRoleLoginDto
    {
        public Guid MenuID { get; set; }

        public int? SrNo { get; set; }

        public string MenuName { get; set; }
        public string MenuDisplayName { get; set; }
        public string MenuPath { get; set; }
        public Guid? MenuParentId { get; set; }

        //public EmployeeRoleLoginDto MenuParent { get; set; }
        public string RoleName { get; set; } // From Role master
        public string RoleDisplayName { get; set; } // From Role master
        public int Status { get; set; }
    }
}
