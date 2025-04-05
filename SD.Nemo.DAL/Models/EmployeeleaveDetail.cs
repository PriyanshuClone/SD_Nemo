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
    public  class EmployeeleaveDetail:BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeleaveDetailID")]
        public  Guid  EmployeeleaveDetailID { get; set; }

        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid? UtilityFinancialYearId { get; set; }
        [ForeignKey(nameof(UtilityFinancialYearId))]
        public UtilityFinancialYear? UtilityFinancialYear { get; set; }
        public int? LeavetypeId { get; set; }
        [ForeignKey(nameof(LeavetypeId))]
        public  TblLeaveTypeMaster? TblLeaveTypeMaster { get; set; }
        public decimal? TotalEntitlement { get; set; }
        public decimal? TotalEcumulated { get; set; }
        public decimal? Availed { get; set; }
        public decimal? TotalAvailable { get; set; }
        public decimal? TotalApplied { get; set; }

        
    }
}
