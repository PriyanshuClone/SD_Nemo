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
    public class PfPreviousEmployeeDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PfPreviousEmployeeDetailId")]
        public Guid PfPreviousEmployeeDetailId { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string? CompanyName { get; set; } = null!;
        public string? UANnumber { get; set; }
        public DateTime? DateOfJoining { get; set; }

        public DateTime? DateOfExit { get; set; }
        public bool? IsEPFapplicable { get; set; }

        public decimal? TotalWorkingExperience { get; set; }

        public int? Status { get; set; }
    }
}
