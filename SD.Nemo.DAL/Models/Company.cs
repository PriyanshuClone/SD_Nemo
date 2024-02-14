using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public class Company : IBaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CompanyId")]
        public Guid Id { get; set; }

        [Required]
        //[MaxLength(100, ErrorMessage = "Length must be less then 100 characters")]
        public string CompanyName { get; set; }
        public string Industry { get; set; }
        public string DateFormat { get; set; }
        public int Status { get; set; }
        public string DateFieldSeperator { get; set; }
        //public virtual ICollection<CompanyBranch> CompanyBranchs { get; set; }

        public virtual DateTime CreatedDate { get; set; }
        public virtual DateTime ModifiedDate { get; set; }
        public virtual String CreatedBy { get; set; }
        public virtual String ModifiedBy { get; set; }
    }
}
