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
    public class ReimbursementRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ReimbursementRequestId")]
        public Guid ReimbursementRequestId { get; set; }

        //[Required]
        ////[MaxLength(100, ErrorMessage = "Length must be less then 100 characters")]
        //public string CompanyName { get; set; }
        //public string Description { get; set; }
        //public string Date of Submit { get; set; }

        //public string ReceiptImage { get; set; }


        //public string Request Amount { get; set; }

        //public string Total Amount { get; set; }

        //public DateTime DateOfExpense { get; set; }



        //public Guid EmployeeId { get; set; }

        //[ForeignKey(nameof(EmployeeId))]
        //public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        //public Guid ReimburshmentMasterId { get; set; }

        //[ForeignKey(nameof(ReimburshmentMasterId))]
        //public ReimburshmentMaster ReimburshmentMaster { get; set; }
         
        //public int Status { get; set; }

    }
}
