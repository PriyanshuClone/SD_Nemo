using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ItHomeLoanRepaymentRequestDto
    {
        public Guid GuidItHomeLoanRepaymentId { get; set; }
        public Guid GuidUtilityFinancialYearId { get; set; }
        public Guid EmployeeId { get; set; }
        public decimal? DDeclaredPrincipalPaid { get; set; }
        public decimal? DActualPrincipalPaid { get; set; }
        public decimal DDeclaredInterestPaid { get; set; }
        public decimal? DActualInterestPaid { get; set; }
        public string TLenderName { get; set; } = null!;
        public string TLenderPan { get; set; } = null!;
        public bool BIsPropertySelfOccupied { get; set; }
    }
}
