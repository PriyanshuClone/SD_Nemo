using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class ResponsiblityMaster : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ResponsiblityMasterID")]
        public Guid ResponsiblityMasterID { get; set; }

        public string ResponsiblityName { get; set; }
        public string ResponsiblityDisplayName { get; set; }
        public string Remark { get; set; }
        public int Status { get; set; }

    }
}
