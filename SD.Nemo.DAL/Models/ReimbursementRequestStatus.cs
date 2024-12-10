using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class ReimbursementRequestStatus : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ReimbursementRequestStatusId")]
        public Guid ReimbursementRequestStatusId { get; set; }


        public Guid ReimburshmentLimitsId { get; set; }

        [ForeignKey(nameof(ReimburshmentLimitsId))]
        public ReimburshmentLimits ReimburshmentLimits { get; set; }

        public Guid ReimbursementRequestId { get; set; }

        [ForeignKey(nameof(ReimbursementRequestId))]
        public ReimbursementRequest ReimbursementRequest { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public DateTime? DateOFRequestStatus { get; set; }
        public decimal? ReimbursedAmount { get; set; }
        public string? RequestStatus { get; set; }
       




    }
}
