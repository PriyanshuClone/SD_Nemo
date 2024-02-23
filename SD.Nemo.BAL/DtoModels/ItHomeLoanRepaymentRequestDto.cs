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
        public Guid Id { get; set; }
        public Guid UtilityFinancialYearId { get; set; }
        public Guid EmployeeId { get; set; }
        public decimal DeclaredPrincipalPaid { get; set; }
        public decimal ActualPrincipalPaid { get; set; }
        public decimal DeclaredInterestPaid { get; set; }
        public decimal ActualInterestPaid { get; set; }
        public string LenderName { get; set; } = null!;
        public string LenderPan { get; set; } = null!;
        public bool IsPropertySelfOccupied { get; set; }
    }
}
