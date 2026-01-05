using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryDetailFieldDto
    {
        public Guid SalaryDetailId { get; set; }
        public decimal Amount { get; set; }

        public Guid SalaryID { get; set; }

        public Guid PayHeadId { get; set; }
        
        // Use simplified DTO instead of entity
        public PayHeadSimpleDto PayHead { get; set; } = null!;
        
        public Guid EmployeeCtcDetailId { get; set; }
      
        // Use simplified DTO instead of entity
        public EmployeeCtcDetailSimpleDto EmployeeCtcDetail { get; set; } = null!;

        // Added flat properties for business logic/grouping to avoid navigating entities
        public string? PayHeadName { get; set; }
        public string? PayHeadGroupName { get; set; }
        public int? SerialNumber { get; set; }
    }
}
