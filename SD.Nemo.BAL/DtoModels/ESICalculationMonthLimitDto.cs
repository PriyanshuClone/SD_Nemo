using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ESICalculationMonthLimitDto
    {
        public Guid ESICalculationMonthLimitID { get; set; }
        public Guid BranchID { get; set; }
        public string FirstMonth { get; set; }
        public string SecondMonth { get; set; }
        public int Status { get; set; }
    }
}
