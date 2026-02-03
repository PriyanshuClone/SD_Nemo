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

        [Required]
        [StringLength(30)]
        public string MovementType { get; set; }

        //[Required]
        //public DateTime MovementTime { get; set; }
        [NotMapped]
        public DateTime MovementTime
        {
            get => DateTimeOffset.FromUnixTimeSeconds(MovementTimeUnix).UtcDateTime;
            set
            {
                // Ensure DateTime is treated as UTC when converting to Unix timestamp
                // If DateTime.Kind is Unspecified or Local, treat it as UTC
                DateTime utcDateTime = value.Kind == DateTimeKind.Utc 
                    ? value 
                    : DateTime.SpecifyKind(value, DateTimeKind.Utc);
                MovementTimeUnix = new DateTimeOffset(utcDateTime, TimeSpan.Zero).ToUnixTimeSeconds();
            }
        }

        [Column("MovementTime")]
        public long MovementTimeUnix { get; set; }

        [Column(TypeName = "decimal(10, 8)")]
        public decimal? Latitude { get; set; }

        [Column(TypeName = "decimal(11, 8)")]
        public decimal? Longitude { get; set; }

        [StringLength(100)]
        public string? DeviceId { get; set; }

        [Column(TypeName = "decimal(5, 4)")]
        public decimal? MatchConfidence { get; set; }
    }
}
