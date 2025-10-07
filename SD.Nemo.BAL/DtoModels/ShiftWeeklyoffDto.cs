using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ShiftWeeklyoffDto
    {
        public Guid ShiftWeeklyoffId { get; set; }
        public Guid ShiftID { get; set; }
       
        public string WeeklyOffDay { get; set; }
    }
}
