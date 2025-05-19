using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class MinimumWagesCategory : BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("MinimumWagesCategoryId")]
        public Guid Id { get; set; }

        [Required]
        //[MaxLength(100, ErrorMessage = "Length must be less then 100 characters")]
        public string MinimumWagesCategoryName { get; set; }
        public int? SerialNumber { get; set; }

        public string? Description { get; set; }

        public int Status { get; set; }




    }
}
