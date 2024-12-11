using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ReimbursementRequestFieldDto
    { 
        public Guid ReimbursementRequestId { get; set; }

        public Guid EmployeeId { get; set; }
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public DateTime? DateOfExpense { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? RequestAmount { get; set; }

        public string? ReceiptImage { get; set; }

        public string? Description { get; set; }

        public DateTime? DateOfRequest { get; set; }

        public Guid ReimburshmentMasterId { get; set; }
        public ReimburshmentMaster reimburshmentMaster { get; set; }


        public Guid ReimburshmentLimitsId { get; set; }
        public ReimburshmentLimits ReimburshmentLimits { get; set; }

        public string? GSTNumber { get; set; }


        public string? Status { get; set; }
    }
}
