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
    public class TblLeaveTypeMaster:BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("LeavetypeId")]
        public Guid LeavetypeId { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual EmployeeBasicDetail EmployeeBasicDetails { get; set; }

        public Guid? CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch? CompanyBranch { get; set; }
        public string LeavetypeName { get; set; }
        public string? Description { get; set; }
        public int PaidLeave { get; set; }

        public int Carryforward { get; set; }

        public int Status { get; set; }

        public bool? Encashable { get; set; }

        public virtual ICollection<EmployeeleaveDetail> EmployeeleaveDetails { get; set; }

    }
}
