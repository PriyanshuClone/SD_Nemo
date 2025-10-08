using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class BranchWeeklyoffDto
    {
        public Guid BranchWeeklyoffId { get; set; }
        public Guid BranchID { get; set; }
      
        public string WeeklyOffDay { get; set; }
        public bool? isWeeklyOffDayOverridableAtShiftLevel { get; set; }
    }
}
