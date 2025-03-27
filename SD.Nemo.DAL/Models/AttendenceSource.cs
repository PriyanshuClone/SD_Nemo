using System.ComponentModel.DataAnnotations;

namespace SD.Nemo.DAL.Models
{
    public class AttendenceSource : BaseClass
    {
        [Key]
        public Guid SourceID { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [MaxLength(50)]
        public string Type { get; set; }
        [Required]
        [MaxLength(100)]
        public string Location { get; set; }

        public int Status { get; set; }

        public virtual ICollection<EmployeeMovement> EmployeeMovements { get; set; }
    }
}
