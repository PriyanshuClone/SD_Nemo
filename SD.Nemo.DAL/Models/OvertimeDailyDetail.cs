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
    public class OvertimeDailyDetail : BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("OvertimeDailyDetailID")]
        public Guid OvertimeDailyDetailID { get; set; }

        public decimal CalculatedOT { get; set; }
        public string ApprovelDate { get; set; }
        public Guid EmployeeID { get; set; }

        [ForeignKey(nameof(EmployeeID))]
        public virtual EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid BranchOTSettingID { get; set; }

        [ForeignKey(nameof(BranchOTSettingID))]
        public virtual BranchOvertimeSetting BranchOvertimeSetting { get; set; }
      
        public Guid MovementID { get; set; }

        [ForeignKey(nameof(MovementID))]
        public virtual EmployeeMovement EmployeeMovement { get; set; }

        public Guid ApprovedByEmployeeID { get; set; }

        [ForeignKey(nameof(ApprovedByEmployeeID))]
        public virtual EmployeeBasicDetail ApprovedByEmployee { get; set; }
        public string RequestStatus { get; set; }


    }
}
