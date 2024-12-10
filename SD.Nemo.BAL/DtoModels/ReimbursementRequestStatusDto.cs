using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ReimbursementRequestStatusDto
    {

        public Guid ReimbursementRequestStatusId { get; set; }

        public Guid ReimburshmentLimitsId { get; set; }

        public Guid ReimbursementRequestId { get; set; }
        public Guid EmployeeId { get; set; }

        public DateTime? DateOFRequestStatus { get; set; }
        public decimal? ReimbursedAmount { get; set; }
        public string? RequestStatus { get; set; }

    }
}
