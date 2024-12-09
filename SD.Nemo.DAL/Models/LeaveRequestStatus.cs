using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{


    public class LeaveRequestStatus: BaseClass
    {
        [Key]
        public  int LeaveRequestid { get; set; }
        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail EmployeeBasicDetails { get; set; }
        public Guid RegularizationTypeId { get; set; }
        [ForeignKey(nameof(RegularizationTypeId))]
        public virtual RegularizationTypeMaster RegularizationTypeMasters { get; set; }
        public int leaveRequestStatus { get; set;  }
    }
}
