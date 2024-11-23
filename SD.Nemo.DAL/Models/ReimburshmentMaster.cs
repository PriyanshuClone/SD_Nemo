using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class ReimburshmentMaster : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ReimburshmentMasterId")]
        public Guid ReimburshmentMasterId { get; set; }

        public string? ReimburshmentType { get; set; }

        public string? Description { get; set; }

        public int? Status { get; set; }
    }
}
