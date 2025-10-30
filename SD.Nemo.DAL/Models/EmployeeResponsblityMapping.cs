using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeResponsblityMapping : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeResponsblityMappingID")]
        public Guid EmployeeResponsblityMappingID { get; set; }

        public Guid? ResponsiblityArchMappingId { get; set; }
        [ForeignKey(nameof(ResponsiblityArchMappingId))]
        public ResponsiblityArchMapping ResponsiblityArchMapping { get; set; }

        public string? Email { get; set; }
        [ForeignKey(nameof(Email))]
        public Employee Employee { get; set; }

    }
}
