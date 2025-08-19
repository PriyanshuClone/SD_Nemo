using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeTempBatch
    {
        [Key]
        public Guid TempBatchId { get; set; } = Guid.NewGuid();   

        public Guid? EmployeeId { get; set; }   

        public string? SubmittedDataJson { get; set; } 

        public string? Status { get; set; } = "Pending";   

        public string? SubmittedBy { get; set; } 
        public string? ApprovedBy { get; set; }
        public DateTime? SubmittedDate { get; set; } = DateTime.Now;
        public DateTime? ApprovedDate { get; set; }
    }
}
