using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class MenuRoleMapping: BaseClass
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
        public Role RoleMaster { get; set; }
    }
}
