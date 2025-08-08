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
    public class ArrearMaster : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ArrearMasterId")]
        public Guid ArrearMasterId { get; set; }

        public string? ArrearMasterName { get; set; }
        public string? Discription { get; set; }
        public int Status { get; set; }


    }
}
