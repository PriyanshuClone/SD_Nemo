using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class AttendencePolicy
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PolicyId")]
            public Guid PolicyId { get; set; }
            public int LateInToHalfDay { get; set; }
            public int EarlyOutToHalfDay { get; set; }
            public int HalfDaysToLeave { get; set; }
            public int UninformedLeaveDeduction { get; set; }
      
        }

    }

