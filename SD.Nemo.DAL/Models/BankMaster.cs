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
    public class BankMaster : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BankMasterId")]
        public Guid BankMasterId { get; set; }
        public string? BankName { get; set; } 
        public string? BankCode { get; set; }
        public string? ShortBankName { get; set; }
        public string? SwiftCode { get; set; }

        public Guid? CountryId { get; set; }

        [ForeignKey(nameof(CountryId))]
        public virtual Location Country { get; set; }

        public Guid? StateId { get; set; }

        [ForeignKey(nameof(StateId))]
        public virtual Location State { get; set; }

        public Guid? CityId { get; set; }

        [ForeignKey(nameof(CityId))]
        public virtual Location City { get; set; }
        public Guid? CurrencyId { get; set; }

        [ForeignKey(nameof(CurrencyId))]
        public virtual Currency Currency { get; set; }
        public string? Address { get; set; }

        public int Status { get; set; }
    }
}
