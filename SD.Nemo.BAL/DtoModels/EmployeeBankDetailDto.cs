using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeBankDetailDto
    {

        public Guid Id { get; set; }
        public Guid? BankMasterId { get; set; }

       
        public Guid EmployeeId { get; set; }
        public string AccountNumber { get; set; }
        public string Ifsccode { get; set; } = null!;
        public string? MicrCode { get; set; }
        public string AccountHolderName { get; set; } = null!;
        public string BranchName { get; set; } = null!;
        public string? BranchAddress { get; set; }
        public string? Bank { get; set; }
        public string AccountType { get; set; } = null!;

        public string? IBANNumber { get; set; }
        public string Status { get; set; } = null!;
        public string? PaymentType { get; set; }
        public string? CancelledCheque { get; set; }
    }

    public class EmployeeBankBulkDto
    {
        public List<EmployeeBankDetailDto> BankDetails { get; set; } = new();
    }

}
