using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeAttendanceSetupDto
    {
        public Guid EmployeeAttendanceSetupID { get; set; }

        public Guid EmployeeID { get; set; }

        [ForeignKey(nameof(EmployeeID))]
        public virtual EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public string ManagmentCategory { get; set; }
        public bool OvertimeAllowed { get; set; }
    }
}
