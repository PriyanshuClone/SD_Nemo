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
    public class EmployeeMovement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MovementID")]
        public Guid MovementID { get; set; }

        [Required]
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        [Required]
        public Guid SourceID { get; set; }

        [ForeignKey(nameof(SourceID))]
        public virtual AttendenceSource AttendanceSource { get; set; }

        [Required]
        [StringLength(3)]
        public string MovementType { get; set; }

        [Required]
        public DateTime MovementTime { get; set; }
    }
}
