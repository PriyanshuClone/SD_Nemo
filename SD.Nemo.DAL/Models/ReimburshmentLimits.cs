using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class ReimburshmentLimits : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ReimburshmentLimitsId")]
        public Guid ReimburshmentLimitsId { get; set; }

        public int? LimitAmmount { get; set; }

        public Guid DesignationId { get; set; }

        [ForeignKey(nameof(DesignationId))]
        public Designation Designation { get; set; }

       public Guid ReimburshmentMasterId { get; set; }

        [ForeignKey(nameof(ReimburshmentMasterId))]
        public ReimburshmentMaster ReimburshmentMaster { get; set; }

        public int? Status { get; set; }

    }
}
