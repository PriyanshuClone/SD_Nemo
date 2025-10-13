using SD_Nemo_API.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class AttendanceRegularizationRequest : BaseClass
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
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CheckType { get; set; }
        public DateTime Time { get; set; }
        public string ReasonForRegularization { get; set; }
        public int TotalDays { get; set; }
        public string RequestStatus { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? ApprovedBy { get; set; }
    }
}
