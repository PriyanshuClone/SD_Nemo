using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeMovement : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MovementID")]
        public Guid MovementID { get; set; }  
        public Guid EmployeeAttendanceSouceId { get; set; }

        [ForeignKey(nameof(EmployeeAttendanceSouceId))]
        public virtual EmployeeAttendanceSource EmployeeAttendanceSource { get; set; }

        //public Guid ShiftID { get; set; }

        //[ForeignKey(nameof(ShiftID))]
        //public virtual Shift Shift { get; set; }

        [Required]
        [StringLength(30)]
        public string MovementType { get; set; }

        //[Required]
        //public DateTime MovementTime { get; set; }
        [NotMapped]
        public DateTime MovementTime
        {
            get => DateTimeOffset.FromUnixTimeSeconds(MovementTimeUnix).UtcDateTime;
            set => MovementTimeUnix = new DateTimeOffset(value).ToUnixTimeSeconds();
        }

        [Column("MovementTime")]
        public long MovementTimeUnix { get; set; }

        public int? LateIn { get; set; }
        public int? EarlyOut { get; set; }
    }
}
