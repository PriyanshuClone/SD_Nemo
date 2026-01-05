using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class HRReview
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("HrId")]
        public Guid HrId { get; set; }
        public Guid EId { get; set; }   

        public string Status { get; set; }

        public string? Remark { get; set; }     

        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class HRReviewListDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public string? Remark { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
