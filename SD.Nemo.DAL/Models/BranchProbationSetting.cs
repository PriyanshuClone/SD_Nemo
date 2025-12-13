using SD_Nemo_API.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class BranchProbationSetting : BaseClass
    {
        [Key]
        public Guid BranchProbationSettingId { get; set; }
        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }
        public int ProbationPeriodDays { get; set; }
        public bool IsProbationMandatory { get; set; }
        
        public int Status { get; set; }
        
        public Guid? DepartmentId { get; set; }
        
        [ForeignKey(nameof(DepartmentId))]
        public Department? Department { get; set; }
        
        public Guid? DesignationId { get; set; }
        
        [ForeignKey(nameof(DesignationId))]
        public Designation? Designation { get; set; }
    }
}