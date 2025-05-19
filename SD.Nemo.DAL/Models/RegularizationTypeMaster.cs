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
    public  class RegularizationTypeMaster : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid RegularizationTypeId { get; set; }
        //public Guid EmployeeId { get; set; }

        //[ForeignKey(nameof(EmployeeId))]
        //public virtual EmployeeBasicDetail EmployeeBasicDetails { get; set; }
        public string RegularizationTypeName { get; set; }

        public string Description { get; set; }

        public string CheckType { get; set; }

        public int Status { get; set; }

        public virtual ICollection<LeaveRequestStatus> LeaveRequestStatuses { get; set; }


    }
}
