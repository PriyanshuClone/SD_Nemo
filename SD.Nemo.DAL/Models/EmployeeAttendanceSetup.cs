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
    public class EmployeeAttendanceSetup : BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeAttendanceSetupID")]
        public Guid EmployeeAttendanceSetupID { get; set; }

        public Guid EmployeeID { get; set; }

        [ForeignKey(nameof(EmployeeID))]
        public virtual EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public string ManagmentCategory { get; set; }
        public bool OvertimeAllowed { get; set; }



    }
}
