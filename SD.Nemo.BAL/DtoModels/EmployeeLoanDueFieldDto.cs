using SD.Nemo.BAL.Utilities;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeLoanDueFieldDto
    {

        public Guid EmployeeLoanDueId { get; set; }

        public DateTime? DueDate { get; set; }
        public decimal? InterestAmountDue { get; set; }

        public decimal? InstallmentAmountDue { get; set; }
        public string? ModeOfPayment { get; set; }

        public string? Remarks { get; set; }

        public Guid EmployeeLoanPayementId { get; set; }

        //public EmployeeLoanPayment EmployeeLoanPayment { get; set; }

        public IEnumerable<EmployeeLoanRecoveryDto> EmployeeLoanRecoveryDtos { get; set; }



    }
}
