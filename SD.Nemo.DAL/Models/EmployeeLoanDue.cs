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
    public class EmployeeLoanDue : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeLoanDueId")]
        public Guid EmployeeLoanDueId { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? InstallmentAmountDue { get; set; }
        public decimal? InterestAmountDue { get; set; }
        public string? Remarks { get; set; }
        public string? ModeOfPayment { get; set; }


        public Guid EmployeeLoanPayementId { get; set; }

        [ForeignKey(nameof(EmployeeLoanPayementId))]
        public EmployeeLoanPayment EmployeeLoanPayment { get; set; }

        public virtual ICollection<EmployeeLoanRecovery> EmployeeLoanRecoveries { get; set; }



    }
}
