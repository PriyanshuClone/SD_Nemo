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
    public class Hist_EmployeeContactDetailes:BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeContactDetailsId")]
        public Guid EmployeeContactDetailsId { get; set; }

        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        [Column("Email")]
        public string Email { get; set; }

        //[ForeignKey(nameof(Email))]
        //public virtual Employee Employee { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string? SecondaryMobileNo { get; set; }
        public string? WorkPhoneNo { get; set; }
        public string? FloorNumber { get; set; }
        public string? SeatingType { get; set; }
        public string? ExtensionNo { get; set; }
        public string? Remark { get; set; }
        public int Status { get; set; }

        public DateTime ArchivedOn { get; set; } = DateTime.UtcNow;
    }
}
