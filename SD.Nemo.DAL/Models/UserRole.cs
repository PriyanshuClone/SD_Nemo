using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class UserRole 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("UserRoleId")]
        public Guid UserRoleId { get; set; }
        public Guid RoleId { get; set; }

        [ForeignKey(nameof(RoleId))]
        public virtual RoleMaster RoleMaster { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual TblEmployee Employee { get; set; }
    }
}
