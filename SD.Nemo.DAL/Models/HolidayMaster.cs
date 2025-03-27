using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class HolidayMaster: BaseClass
    {
        [Key] 
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid HolidayId { get; set; }
        [Required]
        [MaxLength(100)] 
        public string HolidayName { get; set; }
        [Required]
        public DateOnly Date { get; set; }
        [Required]
        [MaxLength(50)]
        public string HolidayType { get; set; }

        public int status { get; set; }

    }
}
