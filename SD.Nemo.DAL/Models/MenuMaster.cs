//


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class MenuMaster: BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MenuID")]
        public Guid MenuID { get; set; }

        public string MenuName { get; set; }
        public string MenuDisplayName { get; set; }
        public string MenuPath { get; set; }

        public Guid? MenuParentId { get; set; }

        [ForeignKey(nameof(MenuParentId))]
        public virtual MenuMaster MenuParent { get; set; }

        public string Remarks { get; set; }

        public int Status { get; set; }


        //public string MenuHeader { get; set; } 
        //public string MenuSubheader { get; set; }

    }
}
