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
    public class LeaveYear
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("LeaveYearId")]
        public Guid LeaveYearId { get; set; }
        public string? LeaveYearName { get; set; } 
        public string? LeaveyearStartDate { get; set; }   
        public string? LeaveyearEndDate { get; set; }     
        public int? Status { get; set; }
        public Guid? CompanyId { get; set; }
        [ForeignKey(nameof(CompanyId))]
        public virtual Company? Company { get; set; }

    }
}
