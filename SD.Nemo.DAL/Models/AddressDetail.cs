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
    public class AddressDetail : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("AddressId")]
        public Guid Id { get; set; }

        [Required]
        public string? CountryName { get; set; }
        public Guid EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? AddressLine { get; set; }
        public string? PinCode { get; set; }

        public int Status { get; set; }


    }
}
