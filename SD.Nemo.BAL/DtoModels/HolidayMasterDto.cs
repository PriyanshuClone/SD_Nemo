using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class HolidayMasterDto
    {
        public Guid HolidayId { get; set; } 
        public string HolidayName { get; set; } 
        public DateOnly Date { get; set; } 
        public string HolidayType { get; set; }
        public int status { get; set; }
    }
}
