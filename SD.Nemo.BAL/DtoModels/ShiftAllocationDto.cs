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
    public class ShiftAllocationDto
    {
        public Guid ShiftAllocationID { get; set; }

        public DateTime EffectiveDate { get; set; }

        public Guid? EmployeeId { get; set; }


        public Guid? ShiftID { get; set; }
        public int Status { get; set; }


    }
}
