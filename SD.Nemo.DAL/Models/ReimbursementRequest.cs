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
    public class ReimbursementRequest : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ReimbursementRequestId")]
        public Guid ReimbursementRequestId { get; set; }


        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public DateTime? DateOfExpense { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? RequestAmount { get; set; }

        public string? ReceiptImage { get; set; }

        public string? Description { get; set; }

        public DateTime? DateOfRequest { get; set; }


        public Guid ReimburshmentMasterId { get; set; }

        [ForeignKey(nameof(ReimburshmentMasterId))]
        public ReimburshmentMaster ReimburshmentMaster { get; set; }

        public Guid ReimburshmentLimitsId { get; set; }

        [ForeignKey(nameof(ReimburshmentLimitsId))]
        public ReimburshmentLimits ReimburshmentLimits { get; set; }
        public string? GSTNumber { get; set; }

        public string? Status { get; set; }



        public virtual ICollection<ReimbursementRequestStatus> ReimbursementRequestStatuses { get; set; }


    }
}
