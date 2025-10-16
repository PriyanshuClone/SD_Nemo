using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SD.Nemo.DAL.Models
{
    [Index(nameof(CompanyGroupName), IsUnique = true)]
    public class CompanyGroup : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CompanyGroupId")]
        public Guid Id { get; set; }

        [Required]
        //[MaxLength(100, ErrorMessage = "Length must be less then 100 characters")]
        [Column("CompanyGroupName")]
        public string CompanyGroupName { get; set; }

        public string? Email { get; set; }

        [ForeignKey(nameof(Email))]
        public virtual Employee? Employee { get; set; }

        public int Status { get; set; }
    }
}
