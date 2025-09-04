using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace SD.Nemo.DAL.Models
{
    public class OvertimeDailyDetail : BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("OvertimeDailyDetailID")]
        public Guid OvertimeDailyDetailID { get; set; }

        public decimal CalculatedOT { get; set; }
        public decimal RevisedCalculatedOT { get; set; }

        public DateTime? ApprovelDate { get; set; }
        public Guid EmployeeID { get; set; }

        [ForeignKey(nameof(EmployeeID))]
        public virtual EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid BranchOTSettingID { get; set; }

        [ForeignKey(nameof(BranchOTSettingID))]
        public virtual BranchOvertimeSetting BranchOvertimeSetting { get; set; }
      
        public Guid? CheckinMovementID { get; set; }

        [ForeignKey(nameof(CheckinMovementID))]
        public virtual EmployeeMovement? CheckinMovement { get; set; }
        public Guid? CheckOutMovementID { get; set; }

        [ForeignKey(nameof(CheckOutMovementID))]
        public virtual EmployeeMovement? CheckOutMovement { get; set; }

        public Guid? ApprovedByEmployeeID { get; set; }

        [ForeignKey(nameof(ApprovedByEmployeeID))]
        public virtual EmployeeBasicDetail? ApprovedByEmployee { get; set; }

        public DateTime? OverTimeDate { get; set; }
        public string RequestStatus { get; set; }
        public string OverTimeType { get; set; }


    }
}
