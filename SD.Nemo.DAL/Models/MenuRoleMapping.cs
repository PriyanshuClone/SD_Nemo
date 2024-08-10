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
    public class MenuRoleMapping
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MenuRoleMappingId")]
        public Guid MenuRoleMappingId { get; set; }
        public Guid MenuID { get; set; }

        [ForeignKey(nameof(MenuID))]
        public MenuMaster MenuMaster { get; set; }

        public Guid RoleID { get; set; }

        [ForeignKey(nameof(RoleID))]
        public RoleMaster RoleMaster { get; set; }
    }
}
