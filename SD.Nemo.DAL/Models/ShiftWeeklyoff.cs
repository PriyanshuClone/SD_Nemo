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
    public class ShiftWeeklyoff :BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ShiftWeeklyoffId")]
        public Guid ShiftWeeklyoffId { get; set; }
        public Guid ShiftID { get; set; }
        [ForeignKey(nameof(ShiftID))]
        public Shift shifts { get; set; }
        public string WeeklyOffDay { get; set; }
    }
}
