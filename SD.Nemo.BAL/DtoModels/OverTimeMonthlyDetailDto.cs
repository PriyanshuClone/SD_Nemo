using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class OverTimeMonthlyDetailDto
    {
        public Guid OverTimeMonthlyDetailID { get; set; }

        public string TotalOTHoursINnonth { get; set; }

        public Guid BranchOTSettingID { get; set; }
        public decimal TotalOTHoursInMonth { get; set; }
    }
}
