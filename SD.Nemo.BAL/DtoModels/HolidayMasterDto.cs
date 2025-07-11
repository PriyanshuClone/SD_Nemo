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
        public DateTime Date { get; set; }

        public string HolidayType { get; set; }
        public string HolidayYear { get; set; }
        public Guid BranchId { get; set; }

        public int status { get; set; }

        public class HolidayMasterResponseDto
        {
            public Guid HolidayId { get; set; }
            public string HolidayName { get; set; }
            public DateTime Date { get; set; }
            public string HolidayType { get; set; }
            public string HolidayYear { get; set; }

            public int HolidayTypeCount { get; set; }

            public int TotalHolidayCount { get; set; }
            public Guid BranchId { get; set; }
            public string BranchName { get; set; }
            public int status { get; set; }
        }
    }
}
