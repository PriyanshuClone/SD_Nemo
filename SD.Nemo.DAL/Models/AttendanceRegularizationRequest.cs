using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class AttendanceRegularizationRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid RegularizationRequestId { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail EmployeeBasicDetails { get; set; }

        public Guid RegularizationTypeId { get; set; }
        [ForeignKey(nameof(RegularizationTypeId))]
        public virtual RegularizationTypeMaster RegularizationTypeMasters { get; set; }

        public string RegularizationTypeName { get; set; }
        public DateTime DateOfRegularization { get; set; }
        public string CheckType { get; set; }

        public String Time { get; set; }

        public string ReasonForRegularization { get; set; }

        public int Status { get; set; } 


    }
}
