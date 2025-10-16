using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class GroupTenantMapping
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("GroupTenantMappingId")]
        public Guid GroupTenantMappingId { get; set; }

        [Column("Email")]
        public string Email { get; set; }

        [ForeignKey(nameof(Email))]
        public virtual Employee Employee { get; set; }

        public string? TenantSchema { get; set; }

        public string? GroupTenant { get; set; }

    }
}
