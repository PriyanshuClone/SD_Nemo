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
    public class ReimburshmentLimitsDesignation
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ReimburshmentLimitsId { get; set; }

        [ForeignKey(nameof(ReimburshmentLimitsId))]
        public ReimburshmentLimits ReimburshmentLimit { get; set; }

        public Guid DesignationId { get; set; }

        [ForeignKey(nameof(DesignationId))]
        public Designation Designation { get; set; }
    }
}
