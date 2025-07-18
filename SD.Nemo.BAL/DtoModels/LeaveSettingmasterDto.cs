using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LeaveSettingmasterDto
    {
        public Guid  LeaveSettingMasterId { get; set; }
        public int ProbationPeriod { get; set; }
        public decimal RegularLeaveAccrual { get; set; }
        public decimal ProbationLeaveAccrual { get; set; }
        public string AccrualFrequency { get; set; }
        public string? LeaveType { get; set; }
        public int AccrualDay { get; set; }
        public int ProRatedAccrual { get; set; }
        public Guid BranchId { get; set; }
        public int Status { get; set; }
    }

    public class LeaveSettingbranchmasterDto
    {
        public Guid LeaveSettingMasterId { get; set; }
        public int ProbationPeriod { get; set; }
        public decimal RegularLeaveAccrual { get; set; }
        public decimal ProbationLeaveAccrual { get; set; }
        public string AccrualFrequency { get; set; }
        public string? LeaveType { get; set; }
        public int AccrualDay { get; set; }
        public int ProRatedAccrual { get; set; }
        public Guid BranchId { get; set; }
        public string BranchName { get; set; }
        public int Status { get; set; }
    }
}
