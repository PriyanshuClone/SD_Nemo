using SD_Nemo_API.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class LeaveApply
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid LeaveApplyId { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail EmployeeBasicDetails { get; set; }
        public DateTime Startdate { get; set; } = DateTime.Now;
        public DateTime Enddate { get; set; } = DateTime.UtcNow;
        public string RequestStatus { get; set; } = "Pending";
        public string Description { get; set; }
        public Guid? LeaveTypeMasterId { get; set; }
        [ForeignKey(nameof(LeaveTypeMasterId))]
        public virtual LeaveTypeMaster? LeaveTypeMaster { get; set; }
    }
}
