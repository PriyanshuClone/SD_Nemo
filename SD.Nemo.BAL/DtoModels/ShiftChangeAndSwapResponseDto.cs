using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ShiftChangeAndSwapResponseDto
    {
        public Guid ShiftChangeAndSwapId { get; set; }

        public DateTime? ApprovelDate { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? ToDate { get; set; }


        public Guid? RequestEmployeeID { get; set; }
        public EmployeeBasicDetail RequestEmployee { get; set; }


        public Guid? ReplacedEmployeeID { get; set; }
        public EmployeeBasicDetail? ReplacedEmployee { get; set; }

        public Guid? CurrentShiftID { get; set; }
        public Shift CurrentShift { get; set; }

        public Guid? RequestShiftID { get; set; }
        public Shift RequestShift { get; set; }

        public Guid? ApprovedByEmployeeID { get; set; }
      

        public string Requeststatus { get; set; }
    }
}
