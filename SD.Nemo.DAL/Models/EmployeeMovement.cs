using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeMovement: BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MovementID")]
        public Guid MovementID { get; set; }  
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail EmployeeBasicDetails { get; set; }
        public Guid SourceID { get; set; }

        [ForeignKey(nameof(SourceID))]
        public virtual AttendenceSource AttendanceSources { get; set; }

        [Required]
        [StringLength(3)]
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
    }
}
