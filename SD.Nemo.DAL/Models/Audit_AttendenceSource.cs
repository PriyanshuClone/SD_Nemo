using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class Audit_AttendenceSource
    {
        [Key]
        public Guid  Audit_Attendenceid { get; set; }
        public Guid SourceID { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [MaxLength(50)]
        public string Type { get; set; }
        [Required]
        [MaxLength(100)]
        public string Location { get; set; }

        public int Status { get; set; }

        public Guid CompanyBranchId { get; set; }

        [ForeignKey(nameof(CompanyBranchId))]
        public CompanyBranch CompanyBranch { get; set; }

        public string ActionType { get; set; }

        public string? BeforeData { get; set; }
        public string? AfterData { get; set; }

        public string? ChangedBy { get; set; }

        [Required]
        public DateTime ChangedDate { get; set; }
    }
}
