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
    public class BankMasterFieldResponseDto
    {
        public Guid BankMasterId { get; set; }
        public string? BankName { get; set; }
        public string? BankCode { get; set; }
        public string? ShortBankName { get; set; }
        public string? SwiftCode { get; set; }

        public Guid? CountryId { get; set; }

        public virtual Location Country { get; set; }

        public Guid? StateId { get; set; }

        public virtual Location State { get; set; }

        public Guid? CityId { get; set; }

        public virtual Location City { get; set; }
        public Guid? CurrencyId { get; set; }

        public virtual Currency Currency { get; set; }
        public string? Address { get; set; }

        public int Status { get; set; }
    }
}
