using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class Role
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("RoleID")]
        public Guid RoleID { get; set; }

        public string RoleName { get; set; }
        public string RoleDisplayName { get; set; }

        public string Remarks { get; set; }

        public int Status { get; set; }

        public virtual ICollection<EmployeeRole> EmployeeRoles { get; set; }

        public virtual ICollection<MenuRoleMapping> MenuRoleMappings { get; set; }


    }
}
