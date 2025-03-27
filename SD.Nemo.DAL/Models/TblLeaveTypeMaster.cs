using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class TblLeaveTypeMaster: BaseClass
    {
        [Key]
        public int LeavetypeId { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail EmployeeBasicDetails { get; set; }

        public string LeavetypeName { get; set; }
        public string Description { get; set; }
        public int PaidLeave { get; set; }

        public int Carryforward { get; set; }

        public int Status { get; set; }
    }
}
