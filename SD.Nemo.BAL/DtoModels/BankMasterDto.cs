using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.BAL.DtoModels
{
    public class BankMasterDto
    {
        [Required]
        public Guid BankMasterId { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Bank Name must be between 1 and 100 characters")]
        public string? BankName { get; set; }

        [Required]
        [StringLength(10, ErrorMessage = "Bank Code must be between 1 and 10 characters")]
        public string? BankCode { get; set; }

        [StringLength(10, ErrorMessage = "Short Bank Name must be between 0 and 10 characters")]
        public string? ShortBankName { get; set; }

        [StringLength(11, ErrorMessage = "Swift Code must be between 0 and 11 characters")]
        public string? SwiftCode { get; set; }

        [Required]
        public Guid? CountryId { get; set; }

        public Guid? StateId { get; set; }

        [Required]
        public Guid? CityId { get; set; }

        [Required]
        public Guid? CurrencyId { get; set; }

        [StringLength(200, ErrorMessage = "Address must be between 0 and 200 characters")]
        public string? Address { get; set; }

        [Range(0, 1, ErrorMessage = "Status must be either 0 or 1")]
        public int Status { get; set; }
    }

}
