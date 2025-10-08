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
    public class EmployeeLeaveEncashmentDto
    {
        public Guid? EmployeeLeaveEncashmentId { get; set; }

        public Guid? EmployeeId { get; set; }
        public Guid? LeaveYearId { get; set; }
        public Guid? LeavetypeId { get; set; }
        public string? ApplicationDate { get; set; }

        public int? NoOfDaysToEncash { get; set; }

        public string? Reason { get; set; }

        public decimal? Basic { get; set; }
        public decimal? DA { get; set; }
        public decimal? NetAmount { get; set; }

        public string? Status { get; set; }
    }
}
