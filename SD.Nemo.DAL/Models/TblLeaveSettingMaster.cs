using System.ComponentModel.DataAnnotations;

namespace SD.Nemo.DAL.Models
{
    public class TblLeaveSettingMaster: BaseClass
    {
        [Key]
        public int LeaveSettingMasterId { get; set; }

        public int ProbationPeriod { get; set; } 

        public decimal RegularLeaveAccrual { get; set; } 

        public decimal ProbationLeaveAccrual { get; set; } 

        public string AccrualFrequency { get; set; } 

        public int AccrualDay { get; set; } 

        public int ProRatedAccrual { get; set; }

        public int Status { get; set; }

    }
}
